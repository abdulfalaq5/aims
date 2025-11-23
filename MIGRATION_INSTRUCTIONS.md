# Instruksi Migration untuk Menambahkan Kolom Baru ke Tabel SapNotifications

## 📋 Ringkasan
Migration ini menambahkan 8 kolom baru ke tabel `SapNotifications` untuk mendukung format CSV baru (V2) dengan field Failure Mode, Failure Detail, Failure Cause, Asset Class, dan Asset Replaced/Repair.

## 🗂️ File Migration
- **HCML.Data**: `HCML.Data/Migrations/20251122235236_AddSapNotificationV2Fields.cs`
- **Aims.DataPersistence**: `Aims.DataPersistence/Migrations/20251122235236_AddSapNotificationV2Fields.cs`

## 🚀 Cara Menjalankan Migration

### Metode 1: Menggunakan Entity Framework Migration (Disarankan)

1. **Pastikan dotnet EF tools sudah terinstall:**
   ```bash
   dotnet tool install --global dotnet-ef
   ```

2. **Jalankan migration menggunakan Entity Framework:**
   ```bash
   # Dari folder root project
   cd Aims.DataPersistence
   dotnet ef database update --context AimsDb
   ```

   Atau jika menggunakan HCML.Data:
   ```bash
   cd HCML.Data
   dotnet ef database update
   ```

### Metode 2: Menggunakan Script SQL Langsung

Jika Anda lebih suka menjalankan SQL secara langsung:

1. **Buka SQL Server Management Studio (SSMS) atau tool database Anda**

2. **Jalankan script SQL:**
   - File: `SCRIPTS_ADD_SAP_NOTIFICATION_V2_FIELDS.sql`
   - Script ini akan menambahkan kolom-kolom baru secara aman (mengecek dulu apakah kolom sudah ada)

3. **Verifikasi:**
   Script sudah termasuk query verifikasi di akhir untuk memastikan kolom-kolom sudah ditambahkan.

### Metode 3: Melalui Visual Studio Package Manager Console

1. **Buka Visual Studio**
2. **Buka Package Manager Console**
3. **Pilih Default Project: Aims.DataPersistence**
4. **Jalankan command:**
   ```powershell
   Update-Database -Context AimsDb
   ```

## ✅ Verifikasi Migration

Setelah migration berhasil, verifikasi dengan menjalankan query berikut:

```sql
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'SapNotifications'
    AND COLUMN_NAME IN (
        'FAILURE_MODE',
        'FAILURE_MODE_DESC',
        'FAILURE_DETAIL',
        'FAILURE_DETAIL_DESC',
        'FAILURE_CAUSE',
        'FAILURE_CAUSE_DESC',
        'ASSET_CLASS',
        'ASSET_REPLACED_REPAIR'
    )
ORDER BY COLUMN_NAME;
```

Anda harus melihat 8 kolom baru dengan tipe data nvarchar dan nullable = YES.

## 📝 Kolom yang Ditambahkan

| Kolom Name | Tipe Data | Max Length | Nullable | Keterangan |
|------------|-----------|------------|----------|------------|
| FAILURE_MODE | nvarchar | 100 | Yes | Failure Mode dari CSV format baru |
| FAILURE_MODE_DESC | nvarchar | 500 | Yes | Deskripsi Failure Mode |
| FAILURE_DETAIL | nvarchar | 100 | Yes | Failure Detail dari CSV format baru |
| FAILURE_DETAIL_DESC | nvarchar | 500 | Yes | Deskripsi Failure Detail |
| FAILURE_CAUSE | nvarchar | 100 | Yes | Failure Cause dari CSV format baru |
| FAILURE_CAUSE_DESC | nvarchar | 500 | Yes | Deskripsi Failure Cause |
| ASSET_CLASS | nvarchar | 100 | Yes | Asset Class dari CSV format baru |
| ASSET_REPLACED_REPAIR | nvarchar | 500 | Yes | Asset Replaced/Repair dari CSV format baru |

## ⚠️ Catatan Penting

- **Semua kolom nullable**: Kolom-kolom ini dibuat nullable agar tidak mempengaruhi data lama yang sudah ada.
- **Backward compatible**: Migration ini aman untuk dijalankan dan tidak akan merusak data yang sudah ada.
- **Rollback**: Jika diperlukan, migration bisa di-rollback dengan menjalankan `Down()` method di migration file.

## 🔄 Rollback Migration (Jika Diperlukan)

Jika perlu mengembalikan perubahan:

### Menggunakan EF:
```bash
dotnet ef database update <previous-migration-name> --context AimsDb
```

### Menggunakan SQL:
```sql
ALTER TABLE [dbo].[SapNotifications] DROP COLUMN [FAILURE_MODE];
ALTER TABLE [dbo].[SapNotifications] DROP COLUMN [FAILURE_MODE_DESC];
ALTER TABLE [dbo].[SapNotifications] DROP COLUMN [FAILURE_DETAIL];
ALTER TABLE [dbo].[SapNotifications] DROP COLUMN [FAILURE_DETAIL_DESC];
ALTER TABLE [dbo].[SapNotifications] DROP COLUMN [FAILURE_CAUSE];
ALTER TABLE [dbo].[SapNotifications] DROP COLUMN [FAILURE_CAUSE_DESC];
ALTER TABLE [dbo].[SapNotifications] DROP COLUMN [ASSET_CLASS];
ALTER TABLE [dbo].[SapNotifications] DROP COLUMN [ASSET_REPLACED_REPAIR];
```

## ✨ Setelah Migration Selesai

Setelah migration berhasil:
1. ✅ Kolom baru sudah tersedia di database
2. ✅ Import CSV Format Baru bisa digunakan
3. ✅ Data akan tersimpan dengan field baru
4. ✅ Tabel Work Order Details akan menampilkan kolom baru

