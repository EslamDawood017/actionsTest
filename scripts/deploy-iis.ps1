param(
    [Parameter(Mandatory)] [string]$SiteName,
    [Parameter(Mandatory)] [int]$Port,
    [Parameter(Mandatory)] [string]$ZipPath,
    [Parameter(Mandatory)] [string]$AspNetCoreEnv
)

$ErrorActionPreference = 'Stop'
Import-Module WebAdministration

$physicalPath = "C:\inetpub\wwwroot\$SiteName"

# 1. Ensure App Pool exists with No Managed Code (required for ASP.NET Core)
if (-not (Test-Path "IIS:\AppPools\$SiteName")) {
    New-WebAppPool -Name $SiteName | Out-Null
}
Set-ItemProperty "IIS:\AppPools\$SiteName" -Name managedRuntimeVersion -Value ""

# 2. Stop App Pool if running so IIS releases DLL file locks
if ((Get-WebAppPoolState -Name $SiteName).Value -eq 'Started') {
    Stop-WebAppPool -Name $SiteName
    Start-Sleep -Seconds 2
}

# 3. Extract published API zip into IIS folder
if (-not (Test-Path $physicalPath)) {
    New-Item -ItemType Directory -Path $physicalPath -Force | Out-Null
}
Expand-Archive -Path $ZipPath -DestinationPath $physicalPath -Force

# 4. Ensure IIS Website exists on the target port
if (-not (Test-Path "IIS:\Sites\$SiteName")) {
    New-Website -Name $SiteName -Port $Port -PhysicalPath $physicalPath -ApplicationPool $SiteName | Out-Null
} else {
    Set-ItemProperty "IIS:\Sites\$SiteName" -Name physicalPath -Value $physicalPath
    Set-ItemProperty "IIS:\Sites\$SiteName" -Name applicationPool -Value $SiteName
}

# 5. Set ASPNETCORE_ENVIRONMENT on the IIS App Pool
Clear-WebConfiguration -PSPath 'MACHINE/WEBROOT/APPHOST' `
    -Filter "system.applicationHost/applicationPools/add[@name='$SiteName']/environmentVariables" `
    -ErrorAction SilentlyContinue
Add-WebConfigurationProperty -PSPath 'MACHINE/WEBROOT/APPHOST' `
    -Filter "system.applicationHost/applicationPools/add[@name='$SiteName']/environmentVariables" `
    -Name "." -Value @{ name = 'ASPNETCORE_ENVIRONMENT'; value = $AspNetCoreEnv }

# 6. Start App Pool & Website
Start-WebAppPool -Name $SiteName
Start-Website -Name $SiteName

# 7. Post-deploy smoke test
Start-Sleep -Seconds 3
$health = Invoke-RestMethod -Uri "http://localhost:$Port/api/health" -Method Get
Write-Host "Health check passed for $SiteName (http://localhost:$Port/api/health): $($health | ConvertTo-Json -Compress)"
