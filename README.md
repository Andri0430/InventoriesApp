# 📦 Inventory Management API

Aplikasi **REST API** untuk manajemen inventaris berbasis **ASP.NET Core** dengan arsitektur **Clean Architecture**. Mendukung manajemen produk, kategori, supplier, stok masuk/keluar, autentikasi JWT, dan caching Redis.

---

## 🏗️ Arsitektur

Proyek ini menggunakan **Clean Architecture** yang terbagi menjadi 4 layer:

```
MicroserviceApp/
├── MicroserviceApp.API/              # Controllers, Middleware
├── MicroserviceApp.Application/      # Services, DTOs, Validators, Mappings
├── MicroserviceApp.Domain/           # Entities, Interfaces, Exceptions, Enums
└── MicroserviceApp.Infrastructure/   # Repositories, DbContext, UnitOfWork
```

---

## ✨ Fitur

- 🔐 **Autentikasi** — JWT Access Token + Refresh Token (HttpOnly Cookie)
- 👤 **Manajemen Role & User** — Register, Login, Logout
- 📁 **Kategori** — CRUD dengan paginasi, search, dan sort
- 📦 **Produk** — CRUD, filter status aktif/nonaktif, stok rendah, stok habis
- 🚚 **Supplier** — CRUD dengan paginasi
- 📥 **Stok Masuk (Stock In)** — Draft → Approved / Canceled
- 📤 **Stok Keluar (Stock Out)** — Draft → Approved / Canceled
- ⚡ **Caching** — Redis distributed cache
- 📋 **Logging** — Serilog (Console + File rolling harian)
- ✅ **Validasi** — FluentValidation
- 🗄️ **Database** — SQL Server + Entity Framework Core

---

## 🛠️ Teknologi

| Teknologi | Versi |
|---|---|
| ASP.NET Core | 8.0 |
| Entity Framework Core | 8.x |
| SQL Server | 2019+ |
| Redis | 7.x |
| AutoMapper | 13.x |
| FluentValidation | 11.x |
| Serilog | 4.x |
| BCrypt.Net | 4.x |
| Swagger / Swashbuckle | 6.x |

---

## 🚀 Cara Menjalankan

### Prasyarat

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/en-us/sql-server)
- [Redis](https://redis.io/download)

### 1. Clone Repository

```bash
git clone https://github.com/username/inventory-management-api.git
cd inventory-management-api
```

### 2. Konfigurasi appsettings.json

Sesuaikan koneksi database dan Redis di `MicroserviceApp.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MicroserviceAppDb;Trusted_Connection=True;TrustServerCertificate=True;",
    "Redis": "localhost:6379"
  },
  "Jwt": {
    "Key": "ISI_DENGAN_SECRET_KEY_MINIMAL_64_KARAKTER",
    "Issuer": "InventoriApp",
    "Audience": "InventoriApp",
    "ExpireHours": 1,
    "RefreshTokenExpireDays": 7
  }
}
```

> ⚠️ **Penting:** Jangan simpan JWT Key di `appsettings.json` untuk production. Gunakan environment variable atau .NET User Secrets.

### 3. Jalankan Migrasi Database

```bash
cd MicroserviceApp.API
dotnet ef database update --project ../MicroserviceApp.Infrastructure
```

### 4. Jalankan Aplikasi

```bash
dotnet run --project MicroserviceApp.API
```

Aplikasi akan berjalan di `https://localhost:7xxx` dan Swagger UI tersedia di `/swagger`.

---

## 📡 Dokumentasi API

### Auth

| Method | Endpoint | Deskripsi | Auth |
|---|---|---|---|
| POST | `/api/auth/register` | Registrasi user baru | ❌ |
| POST | `/api/auth/login` | Login dan dapatkan token | ❌ |
| POST | `/api/auth/refresh-token` | Perbarui access token | ❌ |
| POST | `/api/auth/logout` | Logout dan hapus refresh token | ❌ |

### Kategori

| Method | Endpoint | Deskripsi | Auth |
|---|---|---|---|
| GET | `/api/category/get-list` | List kategori (paginasi) | ✅ |
| GET | `/api/category/detail/{id}` | Detail kategori | ✅ |
| POST | `/api/category/create` | Tambah kategori | ✅ |
| PUT | `/api/category/update/{id}` | Update kategori | ✅ |
| DELETE | `/api/category/delete/{id}` | Hapus kategori | ✅ |

### Produk

| Method | Endpoint | Deskripsi | Auth |
|---|---|---|---|
| GET | `/api/product/products` | List produk (paginasi) | ✅ |
| GET | `/api/product/product-id/{id}` | Detail produk by ID | ✅ |
| GET | `/api/product/product-code/{code}` | Detail produk by kode | ✅ |
| GET | `/api/product/product-ctived` | Produk aktif | ✅ |
| GET | `/api/product/deactived` | Produk nonaktif | ✅ |
| GET | `/api/product/stock-low` | Produk stok rendah | ✅ |
| GET | `/api/product/out-stock` | Produk stok habis | ✅ |
| POST | `/api/product/create` | Tambah produk | ✅ |
| PUT | `/api/product/update/{id}` | Update produk | ✅ |
| DELETE | `/api/product/delete/{id}` | Hapus produk | ✅ |

### Supplier

| Method | Endpoint | Deskripsi | Auth |
|---|---|---|---|
| GET | `/api/supplier/get-list` | List supplier (paginasi) | ✅ |
| GET | `/api/supplier/detail/{id}` | Detail supplier | ✅ |
| POST | `/api/supplier/create` | Tambah supplier | ✅ |
| PUT | `/api/supplier/update/{id}` | Update supplier | ✅ |
| DELETE | `/api/supplier/delete/{id}` | Hapus supplier | ✅ |

### Stok Masuk (Stock In)

| Method | Endpoint | Deskripsi | Auth | Role |
|---|---|---|---|---|
| GET | `/api/stockin/get-list` | List stock in (paginasi) | ✅ | All |
| GET | `/api/stockin/{id}` | Detail stock in | ✅ | All |
| POST | `/api/stockin/create` | Buat draft stock in | ✅ | All |
| PUT | `/api/stockin/update/{id}` | Update draft stock in | ✅ | All |
| PUT | `/api/stockin/update-status/{id}` | Approve / Cancel stock in | ✅ | Admin |
| DELETE | `/api/stockin/delete/{id}` | Hapus stock in (canceled) | ✅ | Admin |

### Stok Keluar (Stock Out)

| Method | Endpoint | Deskripsi | Auth | Role |
|---|---|---|---|---|
| GET | `/api/stockout/get-list` | List stock out (paginasi) | ✅ | All |
| GET | `/api/stockout/detail/{id}` | Detail stock out | ✅ | All |
| POST | `/api/stockout/create` | Buat draft stock out | ✅ | All |
| PUT | `/api/stockout/update/{id}` | Update draft stock out | ✅ | All |
| PUT | `/api/stockout/update-status/{id}` | Approve / Cancel stock out | ✅ | Admin |
| DELETE | `/api/stockout/delete/{id}` | Hapus stock out (canceled) | ✅ | Admin |

### Role

| Method | Endpoint | Deskripsi | Auth | Role |
|---|---|---|---|---|
| GET | `/api/role/get-list` | List role (paginasi) | ✅ | All |
| GET | `/api/role/detail/{id}` | Detail role | ✅ | All |
| POST | `/api/role/create` | Tambah role | ✅ | Admin |
| PUT | `/api/role/update/{id}` | Update role | ✅ | Admin |
| DELETE | `/api/role/delete/{id}` | Hapus role | ✅ | Admin |

---

## 🔄 Alur Stok

```
STOCK IN                          STOCK OUT
                                  
[Create Draft] ──────────────→ [Create Draft]
      │                               │
      ├──── Approve ──────────────────┤
      │     (Stok +qty)               │  (Stok -qty)
      │                               │
      └──── Cancel ───────────────────┘
            (Tidak ada perubahan stok)
```

---

## 📁 Struktur Response

Semua endpoint mengembalikan format yang konsisten:

```json
{
  "success": true,
  "message": "Data berhasil diambil",
  "data": { ... }
}
```

Untuk error:
```json
{
  "success": false,
  "message": "Pesan error di sini",
  "data": null
}
```

---

## 🔍 Query Parameters (Paginasi)

Semua endpoint list mendukung parameter berikut:

| Parameter | Tipe | Default | Deskripsi |
|---|---|---|---|
| `page` | int | 1 | Halaman saat ini |
| `pageSize` | int | 10 | Jumlah data per halaman (maks 50) |
| `search` | string | - | Kata kunci pencarian |
| `sortBy` | string | - | Field untuk sorting |
| `sortDirection` | string | asc | Arah sort: `asc` atau `desc` |

---

## 🌱 Seed Data

Aplikasi sudah menyertakan seed data awal:
- **50 Kategori** — Category 1 s/d Category 50
- **50 Produk** — Product 1 s/d Product 50
- **50 Supplier** — Supplier 1 s/d Supplier 50
- **2 Role** — `Admin` dan `Staff`

---

## 📝 Catatan Pengembangan

- Logging tersimpan di folder `Logs/` dengan rotasi harian, retensi 7 hari
- Swagger UI hanya aktif di environment `Development`
- Refresh token disimpan sebagai HttpOnly Cookie (tidak bisa diakses JavaScript)
- Hanya record dengan status `Canceled` yang bisa dihapus

---

## 📄 Lisensi

Proyek ini menggunakan lisensi [MIT](LICENSE).
