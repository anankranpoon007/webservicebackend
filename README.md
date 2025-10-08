# WebServiceBackend

โปรเจกต์ Backend ด้วย .NET 8 รันด้วย Docker และเชื่อมต่อกับฐานข้อมูล PostgreSQL

---

## โครงสร้างโปรเจกต์

- `WebServiceBackend.Api` — API โปรเจกต์หลัก
- `WebServiceBackend.Application` — ชั้น Application logic
- `WebServiceBackend.Core` — ชั้น Domain / Entities
- `WebServiceBackend.Infrastructure` — ชั้น Infrastructure เช่น Database, Helpers

---

## สิ่งที่ต้องติดตั้ง

- [Docker](https://docs.docker.com/get-docker/)
- [Docker Compose](https://docs.docker.com/compose/install/)
- .NET 8 SDK (ถ้าจะรัน local โดยไม่ใช้ Docker)

---

### การสร้าง Migration ด้วย Entity Framework Core

ใช้คำสั่งนี้ใน **Package Manager Console** (Visual Studio):

```powershell
Add-Migration InitialCreate -Context AppDbContext -OutputDir Migrations/Postgres
```

### อัปเดตฐานข้อมูลด้วยคำสั่ง:
```
Update-Database -Context AppDbContext
```

## วิธีรันโปรเจกต์ด้วย Docker Compose

1. Clone โปรเจกต์นี้
    ```bash
    git clone <repository-url>
    cd WebServiceBackend
    ```

2. Build และรัน Docker containers ด้วยคำสั่ง
    ```bash
    docker-compose up --build
    ```

3. รอจน container รันเสร็จ (จะเห็น log ว่า Application started)

4. เปิดเว็บเบราเซอร์เข้า URL:
    ```
    http://localhost:8080
    ```

---

## คำสั่ง Docker ที่สำคัญ

- สร้างและรัน container พร้อม build ใหม่
    ```bash
    docker-compose up --build
    ```

- รัน container โดยไม่ build ใหม่
    ```bash
    docker-compose up
    ```

- หยุด container
    ```bash
    docker-compose down
    ```

---

## ตั้งค่าการเชื่อมต่อฐานข้อมูล

ฐานข้อมูลใช้ PostgreSQL ที่รันใน container `db`

- Host: `db`
- Port: `5432`
- Username: `postgres`
- Password: `your_password`
- Database: `your_database`

ถ้าต้องการเปลี่ยนค่าต่าง ๆ ให้แก้ไขใน `docker-compose.yml`

---

## วิธีแก้ไขและ Build ใหม่

ถ้าต้องการแก้ไขโค้ด:

1. แก้ไขในโฟลเดอร์โปรเจกต์ตามต้องการ
2. รันคำสั่ง
    ```bash
    docker-compose up --build
    ```

---

## ปัญหาที่พบบ่อย

- หากไม่สามารถเข้าถึง API ที่ `localhost:8080` ให้ตรวจสอบว่า container รันอยู่หรือไม่
- ดู log container ด้วยคำสั่ง
    ```bash
    docker logs <container_name>
    ```

---

## License

โปรเจกต์นี้ใช้ MIT License

---

## ติดต่อ

- ติดต่อผู้พัฒนา: your.email@example.com

