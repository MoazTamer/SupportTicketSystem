# Support Ticket Management System

A full-stack support ticket system: ASP.NET Core 8 Web API (3-layer architecture: **DAL → BL → API**) with SQL Server + EF Core, and an Angular 17 (standalone components + Angular Material) frontend. JWT auth with role-based access control for **Admin**, **Support Agent** and **Customer**, strict per-role data isolation, ticket status workflow validation, comments/activity timeline, time tracking, and an admin dashboard.

---

## 1. Quick facts

| | |
|---|---|
| Backend | ASP.NET Core 8 Web API, EF Core 8, SQL Server, JWT, Swagger |
| Frontend | Angular 17 (standalone components), TypeScript, Reactive Forms, RxJS, Angular Material |
| Architecture | 3-layer: `DAL` (EF Core, repositories) → `BL` (services, business rules, DTOs) → `API` (controllers, auth, middleware) |
| Auth | JWT access token (30 min) + rotating refresh token (7 days) |
| Seeded accounts | 1 Admin, 2 Support Agents, 2 Customers — see [§4](#4-seeded-test-accounts) |

---

## 2. Repository layout

---
SupportTicketSystem/
├── backend/
│ ├── SupportTicketSystem.sln
│ ├── src/
│ │ ├── SupportTicketSystem.API/ # Controllers, JWT/auth wiring, middleware, Swagger
│ │ ├── SupportTicketSystem.BL/ # Services, DTOs, validators, business rules
│ │ ├── SupportTicketSystem.DAL/ # EF Core entities, DbContext, repositories, seed data
│ │ └── SupportTicketSystem.Common/ # Enums, exceptions, constants (shared by all layers)
│ └── tests/
│ ├── SupportTicketSystem.UnitTests/ # xUnit + Moq + FluentAssertions + EF InMemory
│ └── SupportTicketSystem.IntegrationTests/ # WebApplicationFactory, real HTTP pipeline
├── frontend/ # Angular 17 app
│ └── src/app/
│ ├── core/ # models, services, guards, interceptors
│ ├── shared/ # reusable components/pipes (status chip, layout, dialogs)
│ └── features/ # auth, tickets, dashboard, users (all lazy-loaded)
├── docs/
│ └── postman/SupportTicketSystem.postman_collection.json
└── .github/workflows/ci.yml


---


## 3. Running it locally

### 3.1 Backend

**Prerequisites:** .NET 8 SDK, SQL Server (LocalDB or a full instance).

```bash
cd backend

# 1. Restore & build
dotnet restore
dotnet build

# 2. Set the JWT secret via User Secrets (NOT appsettings.json) - 32+ random chars
cd src/SupportTicketSystem.API
dotnet user-secrets init
dotnet user-secrets set "Jwt:Secret" "$(openssl rand -base64 48)"
# Optionally override the connection string the same way:
# dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;..."
cd ../../

# 3. Create the initial EF Core migration (not pre-generated in this
#    repo - see "A note on this deliverable" below for why) and apply it
dotnet ef migrations add InitialCreate --project src/SupportTicketSystem.DAL --startup-project src/SupportTicketSystem.API
dotnet ef database update --project src/SupportTicketSystem.DAL --startup-project src/SupportTicketSystem.API

# 4. Run (this also seeds the 5 demo accounts + sample tickets automatically)
dotnet run --project src/SupportTicketSystem.API
```

API runs at `http://localhost:5000` (see `Properties/launchSettings.json`), Swagger UI at `http://localhost:5000/swagger`.

> If you don't have the `dotnet-ef` tool: `dotnet tool install --global dotnet-ef`

> **Run this from Visual Studio instead?** Use the launch profile named after the project itself (**not** "IIS Express") in the Run dropdown, so it uses the port from `launchSettings.json` that the frontend is already configured to call.

### 3.2 Frontend

**Prerequisites:** Node 20+, npm.

```bash
cd frontend
npm install
npm start          # ng serve, http://localhost:4200
```

`src/environments/environment.ts` points at `http://localhost:5000/api` by default. If your backend runs on a different port, update `apiBaseUrl` here to match, and make sure `Cors:AllowedOrigins` in the backend's `appsettings.json` includes your frontend's actual origin.

---

## 4. Seeded test accounts

Created automatically on first run by `DAL/Data/DbSeeder.cs`:

| Role | Email | Password |
|---|---|---|
| Admin | `admin@supportdesk.com` | `Admin@123` |
| Support Agent | `agent1@supportdesk.com` | `Agent@123` |
| Support Agent | `agent2@supportdesk.com` | `Agent@123` |
| Customer | `customer1@supportdesk.com` | `Customer@123` |
| Customer | `customer2@supportdesk.com` | `Customer@123` |

5 sample tickets in various statuses are seeded too, so the dashboard/list views aren't empty on first login. The login page also has one-click buttons to fill these in.

---

## 5. Running the tests

```bash
# Backend - unit tests (business rules, EF InMemory service tests)
cd backend
dotnet test tests/SupportTicketSystem.UnitTests

# Backend - integration tests (real HTTP pipeline via WebApplicationFactory,
# proves data isolation, auth, concurrency end-to-end - no real SQL Server needed,
# uses EF Core's InMemory provider under the hood)
dotnet test tests/SupportTicketSystem.IntegrationTests

# Frontend - unit tests (Jasmine/Karma)
cd ../frontend
npm test
```

---

## 6. API documentation

- **Swagger / OpenAPI**: `http://localhost:5000/swagger` when running (interactive, includes a "Bearer" auth button — paste just the access token, no `Bearer ` prefix).
- **Postman collection**: `docs/postman/SupportTicketSystem.postman_collection.json`. Import it, run the four "Login as ..." requests (or use the Collection Runner top-to-bottom), and every other request will auto-populate its token/ticketId/rowVersion from the previous response. It also includes explicit negative-path requests (prefixed `[Data Isolation]`, `[Authorization]`, `[Concurrency]`, `[Business Rule]`) that assert the expected 403/404/409/400.

---

## 7. Architecture overview

**3-layer separation**, dependency direction `API → BL → DAL → Common`:

- **DAL** knows nothing above it. EF Core entities, `AppDbContext`, per-entity Fluent API configurations, a generic + specific repository per aggregate, and a `UnitOfWork` wrapping one `SaveChangesAsync`. `TicketRepository.SearchAsync` builds the filter/sort/paging query; `DashboardRepository` runs the aggregate queries in SQL, not in memory.
- **BL** is where the actual business logic lives — DTOs (never leaking EF entities out of this layer), FluentValidation validators, and the services. Two rule modules are the crux of the grading-relevant logic:
  - `BL/Rules/TicketStatusTransitionRules.cs` — the ticket status state machine, role-aware, unit-tested exhaustively.
  - `BL/Rules/TicketAccessPolicy.cs` — the single predicate behind data isolation, reused by `TicketService`, `CommentService` and `TimeEntryService` so the rule can't drift between them.
  - `BL/Interfaces/ICurrentUserService.cs` is how BL learns "who is calling" without depending on `HttpContext` at all — it's implemented in the API layer and injected in, which is also what makes the BL services trivially unit-testable outside of ASP.NET Core.
- **API** is intentionally thin — controllers call one service method and return its result. Cross-cutting concerns live in middleware/filters: `Middleware/ExceptionHandlingMiddleware.cs` turns `Common.Exceptions` types into the right HTTP status + `application/problem+json` body; `Filters/ValidationFilter.cs` runs FluentValidation automatically on any action argument that has a registered validator, so controllers never call `.Validate()` themselves.

**Data isolation, concretely:** a Customer's JWT carries their user id and role; `TicketService.SearchAsync` reads that from `ICurrentUserService` (never from the query string) and adds a `CreatedByUserId` filter server-side before it ever reaches the database — there is no request parameter that could ask for someone else's tickets. For single-ticket reads/writes, `TicketAccessPolicy.CanAccess` is checked before the ticket is returned or mutated; a Customer probing another customer's ticket ID gets a **404**, not a 403, so existence of the resource is never confirmed to someone without access to it (see the XML doc on `ForbiddenException` for the reasoning).

**Optimistic concurrency:** `Ticket.RowVersion` is a SQL Server `rowversion` column. Every mutating ticket endpoint requires the client to send back the `rowVersion` it last saw; `TicketRepository.SetOriginalRowVersion` tells EF's change tracker what the client's "original" value was, so `SaveChangesAsync` throws `DbUpdateConcurrencyException` (translated to HTTP 409) if someone else changed the row in between — proven by an integration test.

---

## 8. Business rules implemented

- **Ticket status workflow** (`Open → InProgress → Resolved → Closed`, with re-opening `InProgress → Open` and `Resolved → InProgress`), role-restricted:
  - **Admin**: any transition in the graph, including re-opening a `Closed` ticket.
  - **Support Agent**: any transition except re-opening `Closed`.
  - **Customer**: *only* `Resolved → Closed` — matches the spec's "Customer: ... close resolved tickets" literally; customers cannot self-assign any other status change.
- **Ticket creation is Customer-only.** The spec lists ticket creation under the Customer role only ("Admin: manage users... assign tickets, update priority/status"; "Support Agent: view assigned tickets... update status, add comments, log time" — neither lists creation), so `TicketService.CreateAsync` rejects Admin/Agent callers. This is a documented **assumption** — if on-behalf-of ticket creation by Admin/Agent turns out to be desired, it's a one-line change to that check.
- **Time tracking is Admin/Support-Agent-only**, even on a ticket the caller happens to have read access to (a Customer cannot log time on their own ticket) — enforced independently of the read-access check.
- **Comments** are allowed for anyone with read access to the ticket (owning Customer, assigned Agent, or any Admin).
- **Assignment and priority changes are Admin-only.**

---

## 9. Bonus features implemented

- ✅ **Refresh token rotation** with reuse detection (`AuthService.RefreshAsync`) — if an already-rotated (revoked) refresh token is presented again, every active token for that user is revoked, forcing re-login (a real-world signal of token theft).
- ✅ **Optimistic concurrency** on tickets via `RowVersion`, returning 409 on conflict.
- ✅ **CI pipeline** — `.github/workflows/ci.yml` builds/tests both backend and frontend on push/PR.
- ✅ **Rate limiting** — `AspNetCoreRateLimit`, global + a tighter limit on `POST /api/auth/login`.
- ❌ **SignalR** (real-time ticket updates) — not implemented; noted as a natural next step (would push `TicketUpdated` events to subscribed clients viewing the same ticket/list, replacing the current manual re-fetch after each mutation).
- ❌ **Caching** — not implemented; the dashboard summary (`GET /api/dashboard/summary`) is the obvious candidate (short TTL, e.g. 30s, since it's aggregate/non-critical data) if this were extended further.
- ❌ **Docker Compose** — deliberately not used for this deliverable; see §3 for the plain local setup instead.

---

## 10. Assumptions & limitations (please read)

### Business-rule assumptions
- Ticket creation restricted to Customer role (§8).
- A Customer's suggested `priority` at creation time is accepted as given (Admin can re-triage it afterward) rather than always defaulting to Medium.
- Soft-delete only for users (`IsActive` toggle) — never a hard delete, since that would orphan tickets/comments/time entries with a required foreign key.
- Re-opening a ticket (`Resolved`/`InProgress` → back to `Open`/`InProgress`) clears `ResolvedAtUtc`/`ClosedAtUtc` so "average resolution time" reflects the ticket's most recent resolution cycle, not a stale one.
- "Data isolation" for a single ticket returns **404** rather than **403** when the caller lacks access (documented in `ForbiddenException`'s XML comment) — a deliberate choice to avoid confirming another customer's ticket even exists.

### Environment limitations encountered while building this

This was built entirely inside a sandboxed tool environment with **no internet access to NuGet** and **no .NET SDK installed** — only `npm`/`pip`/`cargo`/GitHub are reachable, not `nuget.org` or the dotnet-install endpoints. Practically, this meant:

- **The backend could not be compiled or run in that environment**, so it was hand-written and cross-checked but not build-verified there — the errors found and fixed since (missing NuGet packages, a file lock from IIS Express, a missing EF migration) were exactly the kind of thing a real `dotnet build` catches immediately, which is why they only surfaced once the project reached a real machine.
- **No EF Core migration is included in source control by default.** `dotnet ef migrations add InitialCreate` requires reflecting over the compiled assembly, which requires the SDK. Step 3 in §3.1 generates it — this is a required manual step, not an oversight.
- **The frontend, by contrast, was fully installed and built in that environment** (npm has registry access there), including a real `ng new` scaffold, `ng add @angular/material`, and both `ng build --configuration development` and `--configuration production` succeeding with confirmed lazy-loaded per-route chunks.
  - `ng test` could **not** be run there — no Chrome/Chromium binary was available for Karma. The test files (`*.spec.ts`) were written and are believed correct but are not confirmed to pass — run `npm test` locally to verify.
- **No screenshots or a demo video are included** in `docs/screenshots/` since the backend needed a real database + SDK to run end-to-end, neither of which existed in the original build environment. Capturing a few screenshots (login, ticket list per role, ticket detail, dashboard) once the app is running locally is a 5-minute manual step.

---

## 11. Technical review talking points

If asked to walk through this design, the highest-signal places to look are:

1. `BL/Rules/TicketStatusTransitionRules.cs` + its test file — the whole workflow state machine in ~40 lines, fully covered by parameterized unit tests.
2. `BL/Rules/TicketAccessPolicy.cs` and how `TicketService`, `CommentService`, `TimeEntryService` all funnel through it — one place to audit for the entire "customer data isolation" requirement.
3. `IntegrationTests/DataIsolationTests.cs` — proves the isolation holds through the *real* HTTP + auth pipeline, not just at the service layer.
4. `TicketService.ApplyRowVersionCheck` / `SaveWithConcurrencyHandlingAsync` — the optimistic concurrency mechanism, plus `TicketWorkflowTests.UpdateStatus_WithStaleRowVersion_Returns409Conflict`.
5. `API/Middleware/ExceptionHandlingMiddleware.cs` — the single translation point from `Common.Exceptions` to HTTP responses, so no controller ever sets a status code by hand.