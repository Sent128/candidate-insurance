# Security Notes (PolicyHub)

## OWASP / Security Checklist

| Topic | Status | What was done | Code reference | Limitations / next steps |
|---|---|---|---|---|
| A01 Broken Access Control | Partial | Business rules are enforced in Application/Domain (state transitions, Draft-only update/delete, cannot delete customer with active policies). | `back-end/src/PolicyHub.Application/Services/*`, `back-end/src/PolicyHub.Domain/*` | JWT/RBAC (Admin/Viewer) is not implemented yet (Level 2). |
| A02 Cryptographic Failures | Partial | Secrets are not committed; config via env/appsettings; `.env.example` has placeholders only. | `.env.example`, `docker-compose.yml`, `back-end/appsettings*.json` | Use secret manager/KeyVault in production; rotate DB credentials. |
| A03 Injection | Done | EF Core/LINQ used for data access; no SQL string concatenation from user input. Policy number SQL path uses parameterized/interpolated EF SQL for date key. | `back-end/src/PolicyHub.Infrastructure/Repositories/*` | Review any future raw SQL for parameterization. |
| A04 Insecure Design | Done | Core rules enforced server-side: NationalId checksum, age at startDate, premium/sumInsured, date range, product coverage period, policy state machine. | `back-end/src/PolicyHub.Domain/Services/PolicyRules.cs`, validators, services | Add more domain invariants as requirements grow. |
| A05 Security Misconfiguration | Partial | CORS policy configured with explicit allowed origins (`Cors:AllowedOrigins`, default `http://localhost:3000`). Swagger enabled in Development. Health check at `/health`. | `back-end/Program.cs` | Add security headers/HSTS/TLS termination policy for production; disable Swagger outside dev. |
| A07 Auth Failures | Not implemented | No authentication/authorization implemented in current scope. | - | Add JWT with expiry, issuer/audience/signing key validation, and role checks (Level 2). |
| A09 Logging Failures | Partial | Global exception middleware returns ProblemDetails with `traceId`; structured logging via ASP.NET logging. | `back-end/src/PolicyHub.Api/Middleware/GlobalExceptionMiddleware.cs` | Add PII masking (e.g. NationalId `1-2345-xxxxx-xx-1`) and avoid logging sensitive payloads. |
| XSS | Partial | API returns JSON; frontend renders text via React; no `dangerouslySetInnerHTML` used with user input. | `front-end/src/**` | Keep sanitization in mind if rendering rich HTML in future. |
| Mass Assignment | Done | Controllers accept DTOs (`CustomerReqDto`, `PoliciesReqDto`), not EF entities. System fields (id, status, policyNumber) are not client-settable on create/update DTOs. | `back-end/src/PolicyHub.Application/Dtos/*`, controllers/services | Continue reviewing DTO boundaries when adding fields. |

## Input Validation

- DTO validation with FluentValidation + DataAnnotations.
- Domain/service validation enforces business rules again on server side.
- Frontend uses Zod + React Hook Form for fast feedback, but backend remains source of truth.

## PII / Data Protection

- Sensitive fields: `nationalId`, `email`, `phone`, `dateOfBirth`.
- No real secrets committed. Use `.env`/environment variables locally.
- Recommended: mask NationalId in logs and limit PII in error details.

## Known Limitations

- No JWT authentication/role-based authorization (Level 2).
- No rate limiting/audit log.
- CORS origins should be explicitly set per environment in production.
