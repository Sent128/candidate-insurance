# PolicyHub — Insurance Policy Management System

ระบบจัดการลูกค้าและกรมธรรม์ประกัน (Full-Stack Take-Home Assignment)

## Tech Stack

- Frontend: Next.js 14+ (App Router), TypeScript
- Backend: .NET 8 Web API, EF Core
- Database: SQL Server / PostgreSQL
- Testing: xUnit, FluentAssertions, Moq, Jest/Vitest + React Testing Library
- DevOps: Docker, docker-compose, GitLab CI/CD

## Quick Start (Docker Compose)

### Prerequisites

- Docker Desktop / Docker Engine + Compose

### Run

```bash
cp .env.example .env
# แก้ค่าใน .env ตามต้องการ (อย่าใช้ secret จริงใน repo)
docker compose up --build
```

### URLs

- Frontend: http://localhost:3000
- API/Swagger: http://localhost:8080/swagger
- Health: http://localhost:8080/health

### Data flow

```
[Next.js UI] -> [API Controller] -> [Application Service] -> [Domain Rules/Entities]
                                              |
                                              v
                                      [Infrastructure / EF Core / DB]
```
