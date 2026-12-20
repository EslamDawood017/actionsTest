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

### Phase 2: Real-World CI, Branch Protection & Artifacts ✅ (Completed — Dec 11, 2026)
- [x] **Cleanup:** Removed the old `.github/workflows/main.yml` from `actionsTest.git` via a Pull Request (`chore/cleanup-workflows`).
- [x] **Branch Protection & PR Gate:**
  - Configured GitHub Branch Protection rules on `main` (require PR + require `build-and-test` status check to pass before merging).
  - *Lab:* Created `feat/test-branch-protection`, intentionally broke an xUnit assertion, watched CI block the merge, fixed the test, and merged cleanly.
- [x] **Pipeline Speed & Outputs:**
  - Added NuGet package caching (`actions/cache@v4`).
  - Published `.trx` test results (`if: always()`) and API build artifacts (`dotnet publish` + `actions/upload-artifact@v4`).
- [x] **Frontend CI (Angular 21):** Added Angular 21 app in `frontend/` and parallel `frontend-ci` job (`npm install`, `ng test --watch=false`, `ng build`, `frontend-dist` artifact).

---

### Phase 3: Full-Stack Configs, Secrets & Database Migrations ✅ (Completed — Dec 12, 2026)
- [x] **Secrets & Environments:** Created GitHub `staging` environment with `DB_CONNECTION_STRING`, `JWT_SECRET` secrets and `ASPNETCORE_ENVIRONMENT` variable; added `deploy-staging` job (`needs: [build-and-test, frontend-ci]`, `if: github.ref == 'refs/heads/main' && github.event_name == 'push'`, `actions/download-artifact@v4`, and verified `***` secret masking).
- [x] **SQL Server & EF Core in CI/CD:** Added `AppDbContext` (`EF Core SQL Server`), `InitialCreate` migration, `.config/dotnet-tools.json` (`dotnet-ef`), and CI steps generating both idempotent `migrations.sql` and `efbundle` into the `db-migrations` artifact.

---

### Phase 4: Enterprise CD — Automating IIS Deployments (For Work at IT-Blocks) ✅ (Completed — Dec 19, 2026)
- [x] **Azure DevOps Pipelines (YAML):** Created `azure-pipelines.yml` (`trigger`, `pr`, `stages`, `DotNetCoreCLI@2`, `PublishPipelineArtifact@1`).
- [x] **Self-Hosted Windows Agent:** Configured and ran `C:\azdo-agent` in the `Default` agent pool connected to Azure DevOps Cloud (`dev.azure.com/EslamDawood`).
- [x] **Multi-Stage CD Pipeline + Local IIS:**
  - `Build` Stage (compile + xUnit + publish `TaskApi.zip` artifact)
  - `Deploy_QA` Stage (auto-deployed via `scripts/deploy-iis.ps1` to IIS `TaskApi-QA` on `:8081` + `/api/health` smoke test)
  - **Manual Approval Gate** (`Prod-IIS` Environment approval check before Production)
  - `Deploy_Prod` Stage (deployed to IIS `TaskApi-Prod` on `:8082` + `/api/health` smoke test)

---

### Phase 5: Containerized CI/CD with Docker & Azure 🔜 (Next Up)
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
| **Dec 11, 2026** | Session 2 | Completed Phase 2 (PR cleanup, Branch Protection + Broken PR lab, NuGet caching, `.trx` + `task-api-publish` artifacts, Angular 21 `frontend-ci` parallel job) & Lesson 5 (`staging` environment, secrets masking, `deploy-staging` job). | Lesson 6: EF Core SQL Server migrations in CI (`migrations.sql` & `efbundle`). |
| **Dec 12, 2026** | Session 3 | Completed Lesson 6 (`AppDbContext`, `InitialCreate` migration, `dotnet-ef` tool manifest, `db-migrations` artifact with idempotent SQL + `efbundle`). Phase 3 complete! | Phase 4: Azure DevOps Pipelines (`azure-pipelines.yml`) & automating IIS deployments. |
| **Dec 19, 2026** | Session 4 | Completed Phase 4! Connected `azdo` remote, set up Self-Hosted Windows Agent (`C:\azdo-agent`), enabled local IIS + .NET 9 Hosting Bundle, and ran 3-stage `azure-pipelines.yml` (`Build` → `Deploy_QA :8081` → Manual Approval → `Deploy_Prod :8082`). | Phase 5: Containerized CI/CD with Docker & GHCR/Azure. |
