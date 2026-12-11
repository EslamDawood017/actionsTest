# CI/CD Mentorship Learning Plan — Eslam Dawood

**Goal:** Master CI/CD hands-on (GitHub Actions → Azure DevOps & IIS → Docker & Cloud) using real .NET Core, xUnit, Frontend, and SQL Server workflows so you are ready to apply it directly at work.

**Practice Repository:** `https://github.com/EslamDawood017/actionsTest.git`  
**Local Solution:** `CicdLab.sln` (`TaskApi` + `TaskApi.Tests`)

---

## Progress Tracker

### Phase 1: CI/CD Core Concepts & First GitHub Actions Pipeline ✅ (Completed — Dec 9, 2026)
- [x] **Project Setup:** Created `CicdLab.sln` with ASP.NET Core Web API (`TaskApi` using Controllers → Services: `TasksController`, `HealthController`, `TaskService`) and `TaskApi.Tests` (4 passing xUnit tests).
- [x] **Core Concepts Learned:**
  - Triggers (`on: push`, `on: pull_request`)
  - Runners (`runs-on: ubuntu-latest`)
  - Jobs & Steps (`uses:` reusable actions vs `run:` shell commands)
  - Clean step separation (`dotnet restore` → `dotnet build --no-restore --configuration Release` → `dotnet test --no-build --configuration Release`)
- [x] **Hands-on:** Wrote `.github/workflows/ci.yml` from scratch, reviewed & fixed YAML indentation/syntax, merged remote history, and pushed to `main` on GitHub.

---

### Phase 2: Real-World CI, Branch Protection & Artifacts 🔜 (Next Session)
- [ ] **Cleanup:** Remove the old `.github/workflows/main.yml` from `actionsTest.git` via a Pull Request.
- [ ] **Branch Protection & PR Gate:**
  - Configure GitHub Branch Protection rules on `main` (require PR + require `.NET CI` status check to pass before merging).
  - *Lab:* Create a feature branch, intentionally break an xUnit test, open a PR, watch CI block the merge, fix the test, and merge cleanly.
- [ ] **Pipeline Speed & Outputs:**
  - Add NuGet package caching (`actions/cache` or `setup-dotnet` built-in `cache: true`).
  - Publish test results & build artifacts (`dotnet publish` + `actions/upload-artifact@v4`).
- [ ] **Frontend CI (React / Angular):** Add `npm ci`, lint, build, and frontend test steps to a full-stack workflow.

---

### Phase 3: Full-Stack Configs, Secrets & Database Migrations
- [ ] **Secrets & Environments:** Manage connection strings, JWT keys, and `appsettings.Production.json` using GitHub/Azure Secrets & Environments (never commit secrets).
- [ ] **SQL Server & EF Core in CI/CD:** Generate idempotent SQL migration scripts (`dotnet ef migrations script --idempotent`) or EF Core migration bundles safely inside a pipeline.

---

### Phase 4: Enterprise CD — Automating IIS Deployments (For Work at IT-Blocks)
- [ ] **Azure DevOps Pipelines (YAML):** Translate GitHub Actions concepts to `azure-pipelines.yml`.
- [ ] **Self-Hosted Windows Agent:** Understand how Azure DevOps connects to internal Windows Servers behind a firewall.
- [ ] **Multi-Stage CD Pipeline:**
  - `Build` Stage (compile + xUnit + publish artifact)
  - `Deploy to Staging/QA` Stage
  - **Manual Approval Gate** (QA sign-off before Production)
  - `Deploy to Production IIS` Stage (stop App Pool → Web Deploy/copy files → swap config → start App Pool → smoke test & rollback strategy).

---

### Phase 5: Containerized CI/CD with Docker & Azure
- [ ] **Multi-Stage `Dockerfile`:** Build and package `TaskApi` (and frontend) into a lightweight production container image.
- [ ] **Container Registry:** Push tagged images automatically in CI to GitHub Container Registry (`ghcr.io`) or Azure Container Registry (`ACR`).
- [ ] **Cloud Deployment:** Auto-deploy containers to Azure App Service / Azure Container Apps.

---

### Phase 6: Production-Ready DevSecOps & Quality Gates
- [ ] **Security Scanning:** Automated dependency vulnerability checks (`dotnet list package --vulnerable`, `npm audit`) and secret scanning.
- [ ] **Code Coverage Gates:** Collect xUnit coverage (`coverlet`) and surface coverage summaries on PRs.
- [ ] **Post-Deploy Health Checks:** Automated smoke test hitting `/api/health` after every deployment.

---

## Session Log

| Date | Session | What We Accomplished | Next Up |
| :--- | :--- | :--- | :--- |
| **Dec 9, 2026** | Session 1 | Scaffolded `CicdLab.sln` (`TaskApi` Controllers/Services + `TaskApi.Tests`), learned GitHub Actions basics, wrote `.github/workflows/ci.yml`, pushed `main` to `actionsTest.git`. | Remove `main.yml`, set up Branch Protection on `main`, and run the broken-PR test lab. |
