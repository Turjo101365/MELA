<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/brand/banner-dark.svg">
  <img alt="MELA: Digital fair &amp; event management — no double bookings." src="docs/brand/banner-light.svg" width="100%">
</picture>

<p align="center"><b lang="bn">মেলা — ডিজিটাল মেলা ও ইভেন্ট ব্যবস্থাপনা</b><br><sub>"MELA — digital fair and event management"</sub></p>

**A concurrency-safe platform for cultural fairs, expos and festivals.** Vendors lease stalls, visitors buy capacity-checked passes, organizers hire temporary staff and see finances — and SQL Server row locks guarantee no two vendors ever claim the same stall.

![.NET: 8](https://img.shields.io/badge/.NET-8-1F1214?logo=dotnet) ![SQL Server: 2022](https://img.shields.io/badge/SQL%20Server-2022-1F1214?logo=microsoftsqlserver) ![Dapper: + EF Core](https://img.shields.io/badge/Dapper-%2B%20EF%20Core-1F1214) ![CI: xUnit](https://img.shields.io/badge/CI-xUnit-1F1214?logo=githubactions)

|  |  |
| --- | --- |
| **Live app** | <https://mela.runasp.net> |
| **Repository** | https://github.com/Turjo101365/mela |

<p align="center">
  <img src="docs/screens/overview.webp" width="1200" alt="MELA home page: &quot;Celebrating Culture with Enterprise Event Concurrency&quot;">
</p>

**Contents:** [In 30 seconds](#in-30-seconds) · [How it works](#how-it-works) · [What's inside](#whats-inside) · [Screenshots](#screenshots) · [Tech stack](#tech-stack) · [Quick start](#quick-start) · [Project structure](#project-structure) · [Limitations](#limitations) · [Team](#team) · [Full documentation](docs/DOCUMENTATION.md)

## In 30 seconds

- **The problem.** Prime stalls are double-booked in the rush, gates oversell, and fair finances are hard to audit.
- **What we built.** An ASP.NET Core MVC platform with workspaces for admins, vendors, visitors and temporary employees.
- **How it stays correct.** `UPDLOCK, ROWLOCK` on stall reservations, capacity triggers in the database, Dapper stored procedures for hot paths and EF Core for the domain.
- **Where it stands.** Live on MonsterASP.NET (IIS, deployed by GitHub Actions) with an automated xUnit suite.

## How it works

```mermaid
flowchart LR
  V["Vendors · visitors · staff · admins"] --> W["ASP.NET Core MVC<br/>Identity · RBAC"]
  W --> D["Dapper<br/>stored procedures"]
  W --> E["EF Core<br/>domain model"]
  D --> DB[("SQL Server 2022<br/>UPDLOCK · triggers")]
  E --> DB
```

## What's inside

| For | What they get |
| --- | --- |
| Visitors | Browse fairs, buy tickets for a specific day (daily capacity is enforced) and redeem passes |
| Vendors | Book stalls by category and size; double-booking is blocked by row-level locks |
| Admins and staff | Fair and stall setup, recruitment (job posts and applicants), analytics views and reports |

## Screenshots

Every page, one picture each. Captured from the live site.

<table>
<tr><td width="50%" valign="top"><img src="docs/screens/pages/home.webp" alt="Home"><br><sub><b>Home</b></sub></td><td width="50%" valign="top"><img src="docs/screens/pages/fairs.webp" alt="Fairs"><br><sub><b>Fairs</b></sub></td></tr>
<tr><td width="50%" valign="top"><img src="docs/screens/pages/fair-details.webp" alt="Fair details"><br><sub><b>Fair details</b></sub></td><td width="50%" valign="top"><img src="docs/screens/pages/browse.webp" alt="Browse fairs (visitors)"><br><sub><b>Browse fairs (visitors)</b></sub></td></tr>
<tr><td width="50%" valign="top"><img src="docs/screens/pages/jobs.webp" alt="Job listings"><br><sub><b>Job listings</b></sub></td><td width="50%" valign="top"><img src="docs/screens/pages/about.webp" alt="About"><br><sub><b>About</b></sub></td></tr>
<tr><td width="50%" valign="top"><img src="docs/screens/pages/login.webp" alt="Login"><br><sub><b>Login</b></sub></td><td width="50%" valign="top"><img src="docs/screens/pages/stalls.webp" alt="Fair details &amp; stalls"><br><sub><b>Fair details &amp; stalls</b></sub></td></tr>
</table>

## Tech stack

| Layer | Technology |
| --- | --- |
| Web | ASP.NET Core 8 MVC, Razor views, Tailwind CSS, ASP.NET Core Identity with roles |
| Data access | Dapper for stored procedures and views, Entity Framework Core 8 for identity and migrations |
| Database | SQL Server 2022: stored procedures with `UPDLOCK, ROWLOCK`, triggers, views |
| Quality | xUnit tests, GitHub Actions CI |
| Hosting | MonsterASP.NET (IIS) via MSDeploy; Docker Compose for local |

## Quick start

```bash
docker compose up -d --build
# app http://localhost:5243 · SQL Server localhost:1433 · Adminer http://localhost:8082
```

Without Docker (needs .NET 8 SDK and SQL Server 2022): `dotnet run --project MelaFair.Web`. The database, stored procedures, triggers and views are created on first start. Tests: `dotnet test`.

## Project structure

```text
MelaFair.Core/           roles, SQL error codes, enums
MelaFair.Web/
├── Controllers/         Admin, Vendor, Visitor, Employee, Account, Fair
├── Services/            fairs, stall booking, tickets, recruitment, password reset
├── Repositories/        Dapper + EF Core data access
├── Database/            StoredProcedures/, Triggers/, Views/
├── Views/ wwwroot/      Razor views and static assets
└── Migrations/          EF Core migrations
MelaFair.Tests/          xUnit tests
.github/workflows/       CI and deploy
```

## Limitations

- Payments are recorded, not processed through a real gateway.

## Team

| Name | Role | GitHub |
| --- | --- | --- |
| Tanmoy Chowdhury Turjo | Database design, stored procedures, CI/CD, core architecture | [@Turjo101365](https://github.com/Turjo101365) |
| Partha Protim Biswas | Ticketing, capacity engine, Dapper, testing | — |
| Naima Sultana | Stall marketplace, recruitment, entity modelling | — |
| Nazmus Jahan Roxy | Admin analytics, reporting, UI/UX | — |

## Licence

No licence file has been added yet; all rights reserved by the authors until one is.

## Acknowledgements

Font Awesome Free icons are bundled locally. Built on ASP.NET Core MVC, Entity Framework Core, Dapper, Tailwind CSS and xUnit.

---

<p align="center"><sub>Part of <a href="https://github.com/Turjo101365">Tanmoy Chowdhury Turjo</a>’s portfolio · <a href="https://turjo-portfolio.onrender.com">turjo-portfolio.onrender.com</a></sub></p>
