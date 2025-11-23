# Cara Menjalankan Migration - Panduan Sederhana

Karena `dotnet ef` tidak bisa digunakan, gunakan **SQL Script langsung** yang lebih mudah.

## ✅ Metode Paling Mudah: Jalankan SQL Script Langsung

### Langkah-langkah:

1. **Buka SQL Server Management Studio (SSMS) atau Azure Data Studio atau tool database lain**

2. **Hubungkan ke database Anda:**
   - Server: Sesuai dengan connection string di `appsettings.json`
   - Database: `aims` atau `aimsdev`
   - Username & Password: sesuai konfigurasi Anda

3. **Buka file SQL:**
   ```
   SCRIPTS_ADD_SAP_NOTIFICATION_V2_FIELDS.sql
   ```

4. **Jalankan seluruh script** (tekan F5 atau klik Execute)

5. **Verifikasi hasil:**
   - Script akan menampilkan hasil query di akhir
   - Pastikan Anda melihat 8 kolom baru

### Catatan:
- ✅ Script **AMAN** - akan mengecek dulu apakah kolom sudah ada sebelum menambahkan
- ✅ **Tidak akan merusak data** yang sudah ada
- ✅ Semua kolom **nullable** - tidak mempengaruhi data lama
- ✅ Bisa dijalankan **berkali-kali** tanpa error

## 🔧 Alternatif: Melalui Command Line (jika memiliki sqlcmd)

Jika Anda memiliki `sqlcmd` terinstall:

```bash
# Sesuaikan connection string dengan database Anda
sqlcmd -S localhost -d aims -U sa -P "del123" -i SCRIPTS_ADD_SAP_NOTIFICATION_V2_FIELDS.sql
```

Atau jika menggunakan Docker:

```bash
# Jika database berjalan di Docker
docker exec -i <container-name> /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "del123" -d aims -i /path/to/SCRIPTS_ADD_SAP_NOTIFICATION_V2_FIELDS.sql
```

## 📋 Connection String yang Digunakan (dari appsettings.json):

Berdasarkan file konfigurasi:
- **Development**: `Server=db,1433;Database=aims;User Id=sa;Password=Kia2020%`
- **Production**: `Server=host.docker.internal;Database=aimsdb;uid=sa;pwd=del123`

## ✅ Setelah Migration Selesai:

1. **Verifikasi kolom sudah ada:**
   Jalankan query ini untuk memastikan:
   ```sql
   SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE
   FROM INFORMATION_SCHEMA.COLUMNS
   WHERE TABLE_NAME = 'SapNotifications'
       AND COLUMN_NAME IN (
           'FAILURE_MODE', 'FAILURE_MODE_DESC',
           'FAILURE_DETAIL', 'FAILURE_DETAIL_DESC',
           'FAILURE_CAUSE', 'FAILURE_CAUSE_DESC',
           'ASSET_CLASS', 'ASSET_REPLACED_REPAIR'
       )
   ORDER BY COLUMN_NAME;
   ```

2. **Test Import CSV Format Baru:**
   - Buka: `http://localhost:5001/ReliabilityStatus`
   - Klik tombol **"Import CSV Format Baru"** (tombol orange)
   - Upload file CSV dengan format baru
   - Data akan tersimpan dengan field baru

## ⚠️ Troubleshooting:

### Jika kolom sudah ada tapi script error:
- Script sudah mengecek apakah kolom ada
- Error biasanya karena syntax atau permission
- Pastikan Anda punya permission untuk ALTER TABLE

### Jika tidak punya akses ke database:
- Minta database administrator untuk menjalankan script
- Atau gunakan user dengan permission ALTER TABLE

### Jika masih menggunakan dotnet ef (opsional):
Coba install EF tools dulu:
```bash
dotnet tool install --global dotnet-ef
```

Lalu coba lagi dengan specify startup project:
```bash
dotnet ef database update --project Aims.DataPersistence --startup-project HCML.Web --context AimsDb
```

