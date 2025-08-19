# Technical Skill Test – Full-Stack .NET + Angular

โปรเจกต์ตัวอย่างสำหรับส่งแบบทดสอบ **Full-Stack .Net Angular**

## โครงสร้าง
```
.
├─ backend/           # .NET 8 Web API + EF Core SQLite + Swagger
│  ├─ FullStackTest.sln
│  └─ Api/
│     ├─ Api.csproj
│     └─ Program.cs
└─ frontend/          # Angular 17 (standalone) + Bootstrap
   ├─ angular.json
   ├─ package.json
   └─ src/...
```

## วิธีรัน
### 1) Backend
```bash
cd backend
dotnet restore
dotnet run --project Api/Api.csproj
```
- เปิด Swagger: ดู URL และพอร์ตจากคอนโซล (เช่น http://localhost:5146/swagger)
- SQLite จะถูกสร้างเป็นไฟล์ `app.db` อัตโนมัติ

### 2) Frontend
```bash
cd frontend
npm install
npm start
```
- เปิดที่ http://localhost:4200
- หาก CORS/port ไม่ตรง ให้แก้ตัวแปร `apiBase` ใน `src/app/app.component.ts`

## ฟังก์ชันที่ครอบคลุมสเปค
- ปุ่ม **Add** (IT 01-2) เปิดโมดอล กรอก **ชื่อ-สกุล, วันเกิด, ที่อยู่** และคำนวณ **อายุ = ปีปัจจุบัน − ปีเกิด**
- ปุ่ม **View** (IT 01-3) เปิดโมดอลอ่านอย่างเดียว
- บันทึกข้อมูลใหม่จะปรากฏ **ต่อท้ายตาราง**
- API: `GET /api/people`, `GET /api/people/{id}`, `POST /api/people`
- CORS อนุญาต `http://localhost:4200`

> หมายเหตุ: หากต้องการแยกไฟล์ environment หรือเพิ่ม unit test สามารถต่อยอดได้ทันที