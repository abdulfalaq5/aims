# Cara Test Sync FTP SAP Notification

Dokumen ini menjelaskan berbagai cara untuk menguji proses sync SAP Notification dari FTP ke database, menggunakan file CSV `4. -20250101-DEV.csv` yang Anda miliki.

## 📋 Ringkasan

Ada **3 cara** untuk test sync FTP:

1. **✅ Simulasi dari File Lokal** (Paling Mudah - Tidak perlu FTP)
2. **✅ Test dengan FTP Lokal** (Simulasi FTP tanpa server)
3. **✅ Test dengan FTP Server Sungguhan** (Test real FTP)

---

## 🚀 Cara 1: Simulasi dari File Lokal (Paling Mudah)

**Keuntungan**: Tidak perlu setup FTP, langsung test dengan file CSV Anda.

### Langkah-langkah:

#### 1. Pastikan aplikasi AIMS berjalan

```bash
cd HCML.Web
dotnet run
```

Aplikasi akan berjalan di `http://localhost:5001` (atau port yang dikonfigurasi).

#### 2. Jalankan simulasi import

**Opsi A: Menggunakan Script Bash (Paling Mudah)**

```bash
# Gunakan path default (file Anda)
./scripts/simulate-sap-sync.sh

# Atau dengan path custom
./scripts/simulate-sap-sync.sh "/Users/falaqmsi/Documents/freelance/4. -20250101-DEV.csv"
```

**Opsi B: Menggunakan cURL**

```bash
curl -X POST "http://localhost:5001/WorkPack/ImportSapNotificationSimulate?filePath=/Users/falaqmsi/Documents/freelance/4.%20-20250101-DEV.csv"
```

**Opsi C: Menggunakan Browser/Postman**

- **Method**: `POST`
- **URL**: `http://localhost:5001/WorkPack/ImportSapNotificationSimulate?filePath=/Users/falaqmsi/Documents/freelance/4. -20250101-DEV.csv`
- **Headers**: Tidak perlu (kecuali perlu authentication)

**Opsi D: Menggunakan PowerShell (Windows)**

```powershell
$filePath = "C:\path\to\4. -20250101-DEV.csv"
$url = "http://localhost:5001/WorkPack/ImportSapNotificationSimulate?filePath=$([System.Web.HttpUtility]::UrlEncode($filePath))"
Invoke-WebRequest -Method POST -Uri $url
```

#### 3. Verifikasi hasil

1. **Cek log aplikasi** - Pastikan tidak ada error
2. **Buka browser**: `http://localhost:5001/ReliabilityStatus`
3. **Cek database**: Query tabel `SapNotifications` untuk memastikan data ter-insert

```sql
SELECT COUNT(*) FROM SapNotifications;
SELECT TOP 10 * FROM SapNotifications ORDER BY ID DESC;
```

---

## 🗂️ Cara 2: Test dengan FTP Lokal (Simulasi FTP)

**Keuntungan**: Test alur FTP tanpa perlu server FTP sungguhan. Sistem akan membaca dari directory lokal.

### Langkah-langkah:

#### 1. Setup konfigurasi FTP lokal

Edit file `HCML.Web/appsettings.Development.json`:

```json
{
  "Ftp": {
    "Url": "file://localhost",  // Bukan ftp://, jadi akan pakai mode lokal
    "UserName": "dummy",
    "Password": "dummy",
    "DirectoryPath": "INBOUND",
    "ImportDirectoryPath": "/Users/falaqmsi/Documents/freelance/ftp-test"  // Path lokal
  }
}
```

**Catatan**: Jika `Ftp.Url` tidak dimulai dengan `ftp://`, sistem akan menggunakan mode lokal (lihat `ImportSapNotification.cs` line 60-88).

#### 2. Buat directory FTP lokal dan copy file CSV

```bash
# Buat directory untuk simulasi FTP
mkdir -p /Users/falaqmsi/Documents/freelance/ftp-test

# Copy file CSV ke directory FTP lokal
# Rename sesuai pattern yang diharapkan: HM02-YYYYMMDD-STATUS.csv atau PM02-YYYYMMDD-STATUS.csv
cp "/Users/falaqmsi/Documents/freelance/4. -20250101-DEV.csv" \
   "/Users/falaqmsi/Documents/freelance/ftp-test/HM02-20250101-DEV.csv"
```

#### 3. Trigger import via endpoint

**Opsi A: Via cURL**

```bash
curl -X POST "http://localhost:5001/WorkPack/ImportSapNotificationAsync" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "readAllFiles=true"
```

**Opsi B: Via Browser/Postman**

- **Method**: `POST`
- **URL**: `http://localhost:5001/WorkPack/ImportSapNotificationAsync`
- **Body** (form-data): `readAllFiles=true`

#### 4. Verifikasi hasil

Sama seperti Cara 1, cek:
- Log aplikasi
- Browser: `http://localhost:5001/ReliabilityStatus`
- Database: Query `SapNotifications`

---

## 🌐 Cara 3: Test dengan FTP Server Sungguhan

**Keuntungan**: Test dengan FTP server real, mirip production.

### Prasyarat:

1. **FTP Server** yang bisa diakses (misalnya FileZilla Server, vsftpd, atau FTP server production)
2. **Kredensial FTP** (username & password)
3. **Directory OUTBOUND** di FTP server untuk upload file

### Langkah-langkah:

#### 1. Setup konfigurasi FTP di appsettings.json

Edit `HCML.Web/appsettings.json` atau `appsettings.Development.json`:

```json
{
  "Ftp": {
    "Url": "ftp://your-ftp-server.com",  // Ganti dengan FTP server Anda
    "UserName": "your-username",
    "Password": "your-password",
    "DirectoryPath": "INBOUND",
    "ImportDirectoryPath": "OUTBOUND"  // Directory di FTP server
  }
}
```

#### 2. Upload file CSV ke FTP server

Upload file `4. -20250101-DEV.csv` ke directory `OUTBOUND` di FTP server dengan nama sesuai pattern:

```
OUTBOUND/HM02-20250101-DEV.csv
```

Atau gunakan command line:

```bash
# Menggunakan curl untuk upload ke FTP
curl -T "/Users/falaqmsi/Documents/freelance/4. -20250101-DEV.csv" \
  "ftp://your-ftp-server.com/OUTBOUND/HM02-20250101-DEV.csv" \
  --user "username:password"
```

#### 3. Trigger import via endpoint

```bash
curl -X POST "http://localhost:5001/WorkPack/ImportSapNotificationAsync" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "readAllFiles=true"
```

**Parameter `readAllFiles`**:
- `true`: Import semua file di directory OUTBOUND
- `false`: Hanya import file dengan tanggal hari ini (Senin minggu ini)

#### 4. Verifikasi hasil

Sama seperti sebelumnya, cek log, browser, dan database.

---

## 🔍 Troubleshooting

### Error: "File tidak ditemukan"

**Solusi**: 
- Pastikan path file benar (gunakan path absolut)
- Pastikan file ada di lokasi tersebut
- Di macOS/Linux, pastikan permission file OK

### Error: "401 Unauthorized" saat call endpoint

**Solusi**:
- Login dulu di browser ke `http://localhost:5001`
- Atau kirim cookie authentication jika menggunakan curl
- Atau tambahkan `[AllowAnonymous]` di controller (untuk development saja)

### Data tidak muncul di ReliabilityStatus

**Solusi**:
1. Cek log aplikasi untuk error
2. Cek database: `SELECT COUNT(*) FROM SapNotifications;`
3. Pastikan data memiliki `FUNCTIONAL_LOCATION` yang valid
4. Pastikan mapping kolom CSV benar (delimiter `;`)

### Error saat parsing CSV

**Solusi**:
- Pastikan delimiter adalah semicolon (`;`)
- Pastikan header CSV sesuai dengan model `SapNotification`
- Cek log untuk detail error parsing

---

## 📝 Catatan Penting

### Format File CSV yang Diharapkan

- **Delimiter**: Semicolon (`;`)
- **Header**: Harus sesuai dengan property di model `SapNotification`
- **Kolom penting**:
  - `NOTIF_NUMBER`
  - `FUNCTIONAL_LOCATION`
  - `ORDER_NUMBER`
  - `ORDER_TYPE`
  - `ORDER_SYS_STATUS`
  - `WORKPACK NO`
  - `MAIN_WORK_CTR`
  - dll.

### Pattern Nama File FTP

Sistem akan memfilter file dengan pattern:
- `HM02-{YYYYMMDD}-{STATUS}.csv`
- `PM02-{YYYYMMDD}-{STATUS}.csv`

Contoh: `HM02-20250101-DEV.csv`, `PM02-20250101-REL.csv`

### Flow Proses Import

```
1. Trigger Import (via endpoint atau scheduled job)
   ↓
2. Connect ke FTP (atau baca dari lokal)
   ↓
3. List files di directory OUTBOUND
   ↓
4. Download files (jika FTP) atau baca langsung (jika lokal)
   ↓
5. Parse CSV dengan CsvHelper
   ↓
6. Insert ke SyncOperation (untuk tracking)
   ↓
7. Insert/Update ke SapNotifications
   ↓
8. Process AddOrUpdateAssetIntegrity
   ↓
9. Update Asset Integrity Status & Work Pack
```

---

## 🎯 Rekomendasi untuk Testing

**Untuk testing cepat**: Gunakan **Cara 1 (Simulasi dari File Lokal)**

**Untuk testing alur FTP**: Gunakan **Cara 2 (FTP Lokal)**

**Untuk testing production-like**: Gunakan **Cara 3 (FTP Server Sungguhan)**

---

## 📞 Bantuan

Jika masih ada masalah, cek:
1. Log aplikasi di `HCML.Web/log/log.txt`
2. Console output saat aplikasi berjalan
3. Database untuk melihat data yang ter-insert
4. File `SIMULASI_SAP_SYNC.md` untuk dokumentasi tambahan

