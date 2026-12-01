# PolicyHub — Insurance Policy Management System

ระบบจัดการลูกค้าและกรมธรรม์ประกัน (Full-Stack Take-Home Assignment)

## Tech Stack

- **Frontend**: Next.js 14 (App Router), TypeScript, Tailwind CSS, TanStack Query, React Hook Form, Zod
- **Backend**: .NET 8 Web API, EF Core, FluentValidation
- **Database**: SQL Server (docker-compose)
- **Testing**: xUnit, FluentAssertions, Moq, coverlet (backend); Jest, React Testing Library (frontend)
- **DevOps**: Docker, docker-compose, GitLab CI

## Quick Start (Docker Compose)

### Prerequisites

- Docker Desktop / Docker Engine + Compose

### Run

```bash
cp .env.example .env
# แก้ค่า MSSQL_SA_PASSWORD ใน .env ให้เป็นรหัสผ่านที่แข็งแรง
docker compose up --build
```

### URLs

- Frontend: http://localhost:3000
- API/Swagger: http://localhost:8080/swagger
- Health: http://localhost:8080/health

## Environment Variables

Root `.env.example`:

| Variable | Description |
|---|---|
| `MSSQL_SA_PASSWORD` | SQL Server SA password used by DB and API connection string |
| `NEXT_PUBLIC_API_URL` | Browser-facing API base URL (default `http://localhost:8080`) |
| `API_INTERNAL_URL` | Server-side API base URL inside Docker network (default `http://api:8080`) |

Frontend also supports `front-end/.env.example` for local development.

## Frontend (Next.js)

### Run locally

```bash
cd front-end
cp .env.example .env.local   # set NEXT_PUBLIC_API_URL=http://localhost:8080
npm install
npm run dev
```

### Frontend tests

```bash
cd front-end
npm run test:ci
```

Required tests covered:
- Customer form: validation errors and submit payload
- Policy action buttons: visible actions by policy status
- Utility functions: `formatBaht`, `maskNationalId`

### SSR / CSR Rationale

| Page | Rendering | Rationale |
|---|---|---|
| `/customers` | **SSR** (`dynamic = 'force-dynamic'`) | Customer list should be fresh on each request and is suitable for server-side data fetching. Search/pagination use URL params so the rendered result is shareable and consistent. |
| `/customers/[id]` | **SSR** | Customer detail and related policies are read-heavy and benefit from server-side fetch on request for up-to-date data. |
| `/customers/new`, `/customers/[id]/edit` | **CSR** | Form-heavy pages need interactive client-side validation, immediate field errors, and mutation handling. |
| `/policies` | **CSR** | Policy list has interactive filters, status actions (activate/cancel/delete), dialog state, and React Query cache invalidation. CSR gives responsive UX for these interactions. |
| `/policies/new`, `/policies/[id]/edit` | **CSR** | Form pages with client-side validation, async submit, and API error mapping to fields. |

## Backend (.NET)

### Run locally

```bash
cd back-end
dotnet restore
dotnet run
```

### Backend tests

```bash
cd back-end
dotnet test tests/PolicyHub.UnitTests --collect:"XPlat Code Coverage"
```

## CI/CD

GitLab CI pipeline (`.gitlab-ci.yml`) includes lint, test, build, and package stages. Jobs run on merge requests and default branch pushes, with path-based rules for backend/frontend changes.

## Project Structure

```text
.
├── back-end/                  # .NET 8 API, Application, Domain, Infrastructure, tests
├── front-end/                 # Next.js 14 App Router frontend
├── docs/                      # Decisions / notes
├── docker-compose.yml
├── .gitlab-ci.yml
├── .env.example
├── SECURITY.md
└── README.md
```
