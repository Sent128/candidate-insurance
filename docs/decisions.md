# Design Decisions (ADR-lite)

## 1) Database Provider

- **Status:** Accepted
- **Context:** โจทย์อนุญาตให้เลือก PostgreSQL หรือ SQL Server
- **Decision:** เลือก SQL Server (หรือ PostgreSQL) เพราะ [เหตุผลจริงของคุณ เช่น ทีมคุ้นเคย, เครื่องมือ, ภาพรวม deployment]
- **Consequences:** ต้องมี EF Core provider/config/migration ที่สอดคล้อง; ถ้าจะรองรับ 2 DB ในอนาคตต้องแยก migrations/provider strategy

## 2) Layered Architecture (Clean Architecture แบบเบา)

- **Status:** Accepted
- **Context:** ต้องแยก business rules ออกจาก controller/infrastructure และทดสอบ domain ได้ง่าย
- **Decision:** ใช้โครง `Api / Application / Domain / Infrastructure` โดย Domain ไม่มี dependency ภายนอก และใช้ DTO แยกจาก entity
- **Consequences:** โค้ดเพิ่มขึ้นเล็กน้อยแต่ทดสอบและบังคับกฎธุรกิจง่ายขึ้น

## 3) Time Abstraction

- **Status:** Accepted
- **Context:** กฎอายุ/วันหมดอายุ/policy number ต่อวัน ต้องทดสอบแบบ deterministic
- **Decision:** ใช้ `TimeProvider` (.NET 8) inject เข้า service/repository ที่เกี่ยวข้อง แทน `DateTime.Now`
- **Consequences:** เทสควบคุมเวลาได้; ต้องระวังไม่หลุดไปใช้ `DateTime.Now` ในจุดอื่น

## 4) Policy Number Generation

- **Status:** Accepted / Partial
- **Context:** รูปแบบ `POL-YYYYMMDD-XXXX` ต้อง unique และ running ต่อวัน มีความเสี่ยง race condition เมื่อหลาย instance
- **Decision:** ใช้ [counter table + transaction/lock + unique index + retry] หรือวิธีที่คุณทำจริง
- **Consequences:** ลดโอกาสซ้ำ แต่ยังต้องทดสอบภายใต้ concurrency/load จริงถ้าใช้งาน production

## 5) Error Contract (RFC 7807 ProblemDetails)

- **Status:** Accepted
- **Context:** API ต้องตอบ error ให้ client เข้าใจและสอดคล้องกับสเปก
- **Decision:** ใช้ GlobalExceptionMiddleware + ProblemDetailsFactoryHelper ให้คืน `type,title,status,errors,traceId` และ map 400/404/409 ตามประเภทปัญหา
- **Consequences:** รูปแบบ error สม่ำเสมอ; ต้องคุมไม่ให้ controller คืน error รูปแบบอื่นปน

## 6) SSR vs CSR (Frontend)

- **Status:** Accepted
- **Context:** สเปกบังคับให้มีอย่างน้อย 1 หน้า SSR และต้องอธิบายเหตุผล
- **Decision:** ใช้ SSR กับ [ชื่อหน้า เช่น Customer List/Detail] เพราะ [อ่านข้อมูลพร้อมตอนโหลดแรก/read-heavy] และใช้ CSR กับ [Form/Dialog/Filter] เพราะ [interactive สูง]
- **Consequences:** ต้องจัดการ freshness/cache/revalidation ของข้อมูลให้เหมาะสม

## 7) สิ่งที่ยังไม่ได้ทำ / Trade-offs

- ยังไม่มี [JWT เต็มรูปแบบ / integration tests / outbox / audit log] เพราะ [เหตุผลเวลา/ขอบเขต]
- ถ้ามีเวลาเพิ่มจะทำ [รายการถัดไป]
