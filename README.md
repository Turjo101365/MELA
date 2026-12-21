<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/brand/banner-dark.svg?v=2">
    <img alt="MELA: Digital fair &amp; event management — no double bookings." src="docs/brand/banner-light.svg?v=2" width="100%">
  </picture>
</p>

<h1 align="center">MELA (MelaFair)</h1>

<p align="center"><b lang="bn">মেলা — ডিজিটাল মেলা ও ইভেন্ট ব্যবস্থাপনা</b><br>Digital fair and event management with no double bookings: stalls, tickets and temporary jobs, locked at the database row</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white" alt=".NET 8">
  <img src="https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet&logoColor=white" alt="ASP.NET Core MVC">
  <img src="https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoftsqlserver&logoColor=white" alt="SQL Server 2022">
  <img src="https://img.shields.io/badge/Dapper-%2B%20EF%20Core%208-1F6FEB" alt="Dapper and EF Core 8">
  <img src="https://img.shields.io/badge/Tailwind-CSS-06B6D4?logo=tailwindcss&logoColor=white" alt="Tailwind CSS">
  <img src="https://img.shields.io/badge/tests-xUnit-512BD4" alt="xUnit tests">
  <img src="https://img.shields.io/badge/CI-GitHub%20Actions-2088FF?logo=githubactions&logoColor=white" alt="GitHub Actions">
  <img src="https://img.shields.io/badge/site-live%20on%20MonsterASP.NET-0F766E" alt="Live on MonsterASP.NET">
</p>

<p align="center">Capstone project for <b>CSE 3224</b> (Information System Design &amp; Software Engineering Lab) at AUST, September 2026.</p>

| | |
|---|---|
| **Live site** | <https://mela.runasp.net> |
| **Repository** | <https://github.com/Turjo101365/MELA> |

<p align="center">
  <img src="docs/screens/overview.webp" width="1200" alt="MELA home page">
</p>

## Contents

- [Overview](#overview)
- [Screenshots](#screenshots)
- [Architecture](#architecture)
- [Request lifecycle](#request-lifecycle)
- [Concurrency and locking](#concurrency-and-locking)
- [Roles](#roles)
- [Quick start](#quick-start)
- [Deploy](#deploy)
- [Configuration](#configuration)
- [Reliability](#reliability)
- [Limitations](#limitations)
- [Security and privacy](#security-and-privacy)
- [Credits](#credits)
- [Team](#team)

## Overview

When a popular fair opens booking, many vendors click the same stall at once and many visitors buy the last day-passes at once. MELA runs multi-day fairs end to end — stalls, tickets and temporary staff — and guarantees that no stall is sold twice and no day is oversold.

Two rules hold everywhere: **the database is the final judge** (stored procedures take row locks inside transactions, triggers are the safety net), and **every query is parameterised** (no dynamic SQL).

### Key features

- **Fair scheduling:** multi-day fairs with venues, daily visitor capacity, stall tariffs and banners.
- **Stall marketplace:** a visual fairground layout; vendors book by category and size, atomically.
- **Day passes:** single or group tickets with per-day capacity checks and unique codes (`TKT-XXXXXXXX-ID`).
- **Temporary jobs:** vendors post staffing vacancies with wages; job seekers apply and track status.
- **Analytics:** revenue and occupancy from keyless views (`vw_FairSummary`, `vw_DailyVisitorCount`).
- **Four roles:** administrator, vendor, visitor and job seeker, each with its own dashboard.

### Pages

| Path | Access | Purpose |
|---|---|---|
| `/`, `/Fair` | Public | Landing page; active and upcoming fairs |
| `/Vendor/Marketplace`, `/Vendor/Dashboard`, `/Vendor/PostJob` | Vendor | Stall floorplan and booking, business overview, job posts |
| `/Visitor/BrowseFairs`, `/Visitor/MyTickets` | Visitor | Buy passes with a live daily quota; passes with verification codes |
| `/Employee/JobListings`, `/Employee/MyApplications` | Job seeker | Vacancies and application status |
| `/Admin/Dashboard`, `/Admin/CreateFair` | Admin | Metrics and occupancy; create a fair with dates, stalls and quotas |
| `/Account/Login`, `/Account/ForgotPassword` | Public | Sign-in and rate-limited password reset |

## Screenshots

Every public page, one picture each. Captured from the live site.

<table>
<tr><td width="50%" valign="top"><img src="docs/screens/pages/home.webp" alt="Home"><br><sub><b>Home</b></sub></td><td width="50%" valign="top"><img src="docs/screens/pages/fairs.webp" alt="Fairs"><br><sub><b>Fairs</b></sub></td></tr>
<tr><td width="50%" valign="top"><img src="docs/screens/pages/fair-details.webp" alt="Fair details"><br><sub><b>Fair details</b></sub></td><td width="50%" valign="top"><img src="docs/screens/pages/browse.webp" alt="Browse fairs (visitors)"><br><sub><b>Browse fairs (visitors)</b></sub></td></tr>
<tr><td width="50%" valign="top"><img src="docs/screens/pages/jobs.webp" alt="Job listings"><br><sub><b>Job listings</b></sub></td><td width="50%" valign="top"><img src="docs/screens/pages/about.webp" alt="About"><br><sub><b>About</b></sub></td></tr>
<tr><td width="50%" valign="top"><img src="docs/screens/pages/login.webp" alt="Login"><br><sub><b>Login</b></sub></td><td width="50%" valign="top"><img src="docs/screens/pages/stalls.webp" alt="Fair details &amp; stalls"><br><sub><b>Fair details &amp; stalls</b></sub></td></tr>
</table>

## Architecture

```mermaid
flowchart LR
    U["Visitors, vendors, staff, admins"] --> W["ASP.NET Core 8 MVC<br/>Identity · roles · anti-forgery · rate limits"]
    W --> S["Services<br/>fairs · stalls · tickets · recruitment · password reset"]
    S --> D["Dapper<br/>stored procedures and views"]
    S --> E["EF Core 8<br/>identity, domain, migrations"]
    D --> DB[("SQL Server 2022<br/>procedures · triggers · views")]
    E --> DB
```

| File | Responsibility |
|---|---|
| `MelaFair.Web/Controllers/` | Account, Admin, Vendor, Visitor, Employee, Fair and Home controllers |
| `MelaFair.Web/Services/` | Fair, stall booking, ticket, recruitment and password-reset services |
| `MelaFair.Web/Repositories/` | Dapper calls to procedures and views, EF Core fallbacks |
| `MelaFair.Web/Database/StoredProcedures/` | `usp_BuyStall`, `usp_BuyFairTicket`, `usp_CreateFair`, `usp_RecruitEmployee` |
| `MelaFair.Web/Database/Triggers/` | `trg_PreventEventOversell`, `trg_PreventDuplicateApplication`, `trg_StallSoldCountUpdate` |
| `MelaFair.Web/Database/Views/` | `vw_FairSummary`, `vw_DailyVisitorCount`, `vw_VisitorTickets` |
| `MelaFair.Web/Views/`, `wwwroot/` | Razor views and static assets |
| `MelaFair.Web/Migrations/` | EF Core migrations |
| `MelaFair.Core/` | Roles, SQL error codes, enums |
| `MelaFair.Tests/` | xUnit tests |
| `.github/workflows/` | CI (`ci.yml`) and deploy (`deploy.yml`) |

## Request lifecycle

Booking a stall:

```mermaid
sequenceDiagram
    participant V as Vendor
    participant W as Web app
    participant R as Stall repository
    participant Q as usp_BuyStall
    V->>W: POST /Vendor/BookStall
    W->>R: book (fair, stall, vendor)
    R->>Q: EXEC with parameters
    Q->>Q: BEGIN TRANSACTION
    Q->>Q: SELECT … WITH (UPDLOCK, ROWLOCK)
    alt already booked
        Q-->>R: THROW 50001
        R-->>W: "Stall unavailable"
    else free
        Q->>Q: mark booked, insert booking, decrement available stalls
        Q->>Q: trigger reconciles the fair's count
        Q->>Q: COMMIT
        Q-->>R: booking ID
        R-->>W: redirect to confirmation
    end
```

## Concurrency and locking

| Code | Name | Raised by | Response |
|---|---|---|---|
| `50001` | Stall already booked | `usp_BuyStall` | Vendor is asked to pick another stall |
| `50002` | Daily capacity exceeded | `usp_BuyFairTicket` | Shows the remaining passes for the day |
| `50003` | Duplicate job application | `usp_RecruitEmployee` | Blocks a second application |
| `50004` | Fair inactive or not found | all procedures | The fair, day or post was closed |
| `50005` | Job positions filled | `usp_RecruitEmployee` | No more hires once the quota is met |

Tickets lock the fair day row (`UPDLOCK, ROWLOCK`) before checking `DailyCapacity` against `TicketsSold`. Triggers stop overselling and duplicate applications even if a procedure is bypassed.

## Roles

| Capability | Admin | Vendor | Visitor | Job seeker |
|---|---|---|---|---|
| Fair setup | Full | View | View | View |
| Stall leasing | Manage / cancel | Lease / pay | — | — |
| Job vacancies | View all | Create / close | — | — |
| Job applications | — | Review | — | Submit / track |
| Day passes | — | — | Buy / e-ticket | — |
| Revenue and occupancy | Full | Own financials | — | — |

## Quick start

```bash
docker compose up -d --build
# app http://localhost:5243 · SQL Server localhost:1433 · Adminer http://localhost:8082
```

The same image is built by GitHub Actions (`.github/workflows/docker-publish.yml`) on every push and pushed to Docker Hub as `<dockerhub-user>/mela` from `main` and from `v*` tags. It runs as a non-root user in Production mode and needs a SQL Server connection string:

```bash
docker run -p 8080:8080 -e "ConnectionStrings__DefaultConnection=Server=...;Database=MelaFairDb;User Id=...;Password=...;TrustServerCertificate=True" <dockerhub-user>/mela
```

Without Docker (needs the .NET 8 SDK and SQL Server 2022):

```bash
dotnet run --project MelaFair.Web     # http://localhost:5243
dotnet test                           # xUnit tests
```

On first start the app creates the database and deploys the procedures, triggers and views. Seed accounts for local testing (vendor, visitor, job seeker; admin from `Seed:AdminEmail`) are listed in [docs/DOCUMENTATION.md](docs/DOCUMENTATION.md).

## Deploy

| Part | Service | Notes |
|---|---|---|
| Site | MonsterASP.NET (IIS) | Deployed with MSDeploy from GitHub Actions (`deploy.yml`) |
| Database | SQL Server | Procedures, triggers and views deployed at start-up |
| CI | GitHub Actions (`ci.yml`) | Build, tests, icon-font check and a guard against committed binaries |
| Local | Docker Compose | `mela-web`, `mela-db` (SQL Server 2022 Express), `mela-admin` (Adminer) |

## Configuration

ASP.NET Core reads environment variables (double underscores map to sections); see `.env.example`.

| Var | Meaning |
|---|---|
| `ConnectionStrings__DefaultConnection` | SQL Server connection (or `appsettings.json`) |
| `MSSQL_SA_PASSWORD` | SQL Server password for Docker Compose |
| `Email__Host`, `Email__Port`, `Email__UseSsl`, `Email__UserName`, `Email__Password` | SMTP for password reset |
| `Email__FromAddress`, `Email__FromName`, `Email__PublicBaseUrl` | Sender and the public address used in reset links |
| `Seed__AdminEmail`, `Seed__AdminPassword` | Seeded administrator |

## Reliability

| Layer | What it does |
|---|---|
| Locks | Pessimistic row locks inside transactions in every booking procedure |
| Triggers | Oversell, duplicate-application and sold-count triggers as a database-level safety net |
| Fallback | If a procedure or view is unavailable, repositories run an isolated EF Core transaction instead |
| Errors | Custom SQL error codes 50001–50005 map to clear messages |
| Tests | xUnit tests for roles, quota maths and financial aggregation; run in CI on every push |

## Limitations

- Payments are recorded, not processed through a real gateway.
- Seed accounts exist for local testing; change them anywhere public.
- Logged-in dashboards are not in the screenshots.

## Security and privacy

- ASP.NET Core Identity with role-based access for the four roles.
- Anti-forgery tokens on every state-changing form.
- Password reset is rate-limited (3 requests per 15 minutes per IP); reset tokens are stored as SHA-256 hashes and expire after 15 minutes.
- No dynamic SQL: Dapper parameters and EF Core LINQ only.
- SMTP and database secrets live in environment variables, never in the repository.

## Credits

- Capstone for CSE 3224 at Ahsanullah University of Science and Technology, supervised by Dr. Taslim Taher and Nabila Rahman.
- Open-source packages: ASP.NET Core MVC, Entity Framework Core, Dapper, Tailwind CSS, xUnit; Font Awesome Free icons bundled locally.
- Original full write-up: [docs/DOCUMENTATION.md](docs/DOCUMENTATION.md).
- License: the original write-up names MIT, but no LICENSE file has been added yet.

## Team

Lab Section C1, Group 01

| Name | Role | GitHub |
|---|---|---|
| Tanmoy Chowdhury Turjo | Database design, stored procedures, CI/CD, core architecture | [@Turjo101365](https://github.com/Turjo101365) |
| Partha Protim Biswas | Ticketing, capacity engine, Dapper, testing | — |
| Naima Sultana | Stall marketplace, recruitment, entity modelling | — |
| Nazmus Jahan Roxy | Admin analytics, reporting, UI/UX | — |

---

<p align="center"><sub>Part of <a href="https://github.com/Turjo101365">Tanmoy Chowdhury Turjo</a>’s portfolio · <a href="https://turjo-portfolio.onrender.com">turjo-portfolio.onrender.com</a></sub></p>
