# Security Notes (PolicyHub)

เอกสารนี้สรุปมาตรการความปลอดภัยที่นำมาใช้ในโปรเจกต์ และข้อจำกัดที่ยังเหลืออยู่

## OWASP / Security Checklist

| หัวข้อ                        | สถานะ              | สิ่งที่ทำ                                                                                                                         | จุดอ้างอิงในโค้ด                                                           | ข้อจำกัด/แผนต่อไป                                        |
| ----------------------------- | ------------------ | --------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------- | -------------------------------------------------------- |
| A01 Broken Access Control     | Partial / Done     | ตรวจสิทธิ์และ business rule ที่ backend (เช่น state transition, ห้ามลบ customer ที่มี Active policy) ไม่พึ่งการซ่อนปุ่มอย่างเดียว | `PoliciesService`, `CustomersService`, controllers, middleware/auth config | ถ้ายังไม่ทำ JWT/RBAC ให้ระบุว่ารอ Level 2                |
| A02 Cryptographic Failures    | Partial / Done     | ไม่ commit secret จริง, ใช้ env/.env.example, connection string ผ่าน config/env                                                   | `.env.example`, `appsettings*.json`, `docker-compose.yml`                  | ระบุ secret manager ที่จะใช้ใน prod                      |
| A03 Injection                 | Done / Partial     | ใช้ EF Core/LINQ parameterized query; ไม่ต่อ string SQL จาก input ผู้ใช้                                                          | Repositories, DbContext                                                    | ถ้ามี raw SQL ให้ระบุว่ามี parameterization              |
| A04 Insecure Design           | Done / Partial     | บังคับ business rules ใน Domain/Application (อายุ ณ startDate, premium/sumInsured, state machine, PUT/DELETE เฉพาะ Draft)         | `PolicyRules`, `PoliciesService`, validators                               | ระบุ rule ที่ยังไม่ครอบคลุม                              |
| A05 Security Misconfiguration | Partial            | ตั้ง CORS ตาม origin ที่กำหนด, Swagger เปิดเฉพาะ dev, มี health check                                                             | `Program.cs`                                                               | เพิ่ม security headers/HSTS ใน prod                      |
| A07 Auth Failures             | Not done / Partial | (ถ้ามี) JWT มี expiry, validate issuer/audience/signing key                                                                       | auth config                                                                | ถ้ายังไม่ทำ ให้เขียนตรง ๆ                                |
| A09 Logging Failures          | Partial            | มี structured logging/trace id; ไม่ควร log PII/secret                                                                             | `GlobalExceptionMiddleware`, logging config                                | เพิ่มการ mask NationalId ใน log เช่น `1-2345-xxxxx-xx-1` |
| XSS                           | Partial            | API คืน JSON; frontend ไม่ใช้ `dangerouslySetInnerHTML` กับ input ผู้ใช้                                                          | frontend components                                                        | ระบุจุดที่ตรวจแล้ว                                       |
| Mass Assignment               | Done / Partial     | รับ request เป็น DTO แยกจาก entity ไม่ bind entity ตรง                                                                            | `*ReqDto`, services mapping                                                | ตรวจว่าไม่รับ field ระบบ เช่น status/policyNumber/id     |

## Input Validation

- Validate ที่ DTO (FluentValidation/DataAnnotations) และบังคับซ้ำที่ Domain/Application
- ตัวอย่างกฎ: NationalId 13 หลัก+checksum, email format, premium > 0 และ <= sumInsured, endDate > startDate

## Data Protection / PII

- ข้อมูลอ่อนไหวที่ต้องระวัง: `nationalId`, `email`, `phone`, `dateOfBirth`
- ไม่ log ค่า PII เต็มรูปแบบ; ถ้าจำเป็นต้อง log ให้ mask
- ไม่ commit `.env` จริง, password, connection string จริง, JWT key

## Known Limitations

- [ระบุสิ่งที่ยังไม่ได้ทำจริง เช่น ยังไม่มี JWT auth, ยังไม่มี rate limiting, ยังไม่มี audit log]
