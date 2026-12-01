# Design Decisions (ADR-lite)

## 1) Database Provider
- **Status:** Accepted
- **Decision:** Use SQL Server with EF Core.
- **Why:** Matches the current backend implementation and docker-compose setup; easy local run with SQL Server container.
- **Consequence:** Migrations/provider are SQL Server specific. Switching DB requires provider/migration adjustments.

## 2) Backend Architecture
- **Status:** Accepted
- **Decision:** Clean Architecture-lite in one .NET project (`Api`, `Application`, `Domain`, `Infrastructure` folders).
- **Why:** Keeps business rules testable and separated from controllers/EF concerns without over-engineering.
- **Consequence:** Slightly more files/mapping, but clearer boundaries and easier unit testing.

## 3) Validation and Error Contract
- **Status:** Accepted
- **Decision:** FluentValidation/DataAnnotations for input validation; domain/service rules for business invariants; global middleware returns RFC 7807 ProblemDetails (`type,title,status,errors,traceId`).
- **Why:** Consistent error handling for frontend and automated tests.
- **Consequence:** All new endpoints should reuse the same ProblemDetails pattern.

## 4) Time Abstraction
- **Status:** Accepted
- **Decision:** Use `TimeProvider` in business logic/time-sensitive paths.
- **Why:** Deterministic tests for age calculation, expiration, and policy number date boundaries.
- **Consequence:** Avoid `DateTime.Now/UtcNow` in domain/application logic.

## 5) Policy Number Generation
- **Status:** Accepted
- **Decision:** Format `POL-YYYYMMDD-XXXX` with date key from `TimeProvider` (`CultureInfo.InvariantCulture`). SQL Server path uses transaction + `UPDLOCK, HOLDLOCK, ROWLOCK` query; non-SQL Server path falls back to EF query for tests.
- **Why:** Prevents duplicate running numbers per day and keeps testability in Sqlite.
- **Consequence:** For true multi-instance production scaling, consider a dedicated sequence/counter table strategy and concurrency stress tests.

## 6) Frontend Rendering Strategy
- **Status:** Accepted
- **Decision:**
  - SSR: `/customers`, `/customers/[id]` using server fetch with `dynamic = 'force-dynamic'`.
  - CSR: `/customers/new`, `/customers/[id]/edit`, `/policies`, `/policies/new`, `/policies/[id]/edit`.
- **Why:** List/detail pages are read-heavy and benefit from fresh server-rendered data; forms and policy actions are interaction-heavy and benefit from client state, validation, and mutations.
- **Consequence:** SSR pages depend on `API_INTERNAL_URL` in Docker; CSR uses `NEXT_PUBLIC_API_URL`.

## 7) Frontend Data/Error Handling
- **Status:** Accepted
- **Decision:** Central `apiFetch` wrapper throws `ApiError` with ProblemDetails; forms map `errors` to fields and show root error messages.
- **Why:** Consistent UX for validation/conflict/not-found errors.
- **Consequence:** Backend error contract changes must be reflected in frontend types/handling.

## 8) Trade-offs / Not Implemented
- **Status:** Open
- **Items:** JWT auth/RBAC (Level 2), integration tests with WebApplicationFactory/Testcontainers (Level 2), audit log/rate limiting, full frontend E2E.
- **Reason:** Prioritized required Level 1 functionality, tests, and delivery artifacts.
