# 📋 Dokumentasi Konfigurasi FTP & Proses Sync SAP

## 📍 Lokasi File Konfigurasi

### 1. **File Konfigurasi Utama**

#### **Production:**
- **File:** `HCML.Web/appsettings.json`
- **Path:** `/Users/falaqmsi/Documents/freelance/aims/HCML.Web/appsettings.json`

#### **Development:**
- **File:** `HCML.Web/appsettings.Development.json`
- **Path:** `/Users/falaqmsi/Documents/freelance/aims/HCML.Web/appsettings.Development.json`

---

## ⚙️ Konfigurasi FTP

### **Struktur Konfigurasi di `appsettings.json`:**

```json
{
  "Ftp": {
    "Url": "ftp://ftp.hcml.co.id",           // URL FTP Server
    "UserName": "ftpUserName",                 // Username FTP
    "Password": "ftpPassword",                 // Password FTP
    "DirectoryPath": "INBOUND",               // Directory untuk EXPORT (upload file ke SAP)
    "ImportDirectoryPath": "OUTBOUND"         // Directory untuk IMPORT (download file dari SAP)
  }
}
```

### **Penjelasan Setiap Parameter:**

| Parameter | Deskripsi | Contoh |
|-----------|-----------|--------|
| `Url` | Alamat FTP server (dengan protocol `ftp://`) | `ftp://ftp.hcml.co.id` atau `ftp://127.0.0.1` |
| `UserName` | Username untuk login ke FTP server | `ftpUserName` atau `raditlocal` |
| `Password` | Password untuk login ke FTP server | `ftpPassword` atau `KataSandi@0!` |
| `DirectoryPath` | Folder di FTP untuk **EXPORT** (upload Work Pack ke SAP) | `INBOUND` |
| `ImportDirectoryPath` | Folder di FTP untuk **IMPORT** (download SAP Notification dari SAP) | `OUTBOUND` atau path lokal untuk testing |

### **Catatan Penting:**
- Jika `ImportDirectoryPath` adalah **path lokal** (misalnya `C:\Users\...` atau `/Users/...`), sistem akan membaca file dari lokal tanpa menggunakan FTP
- Jika `Url` dimulai dengan `ftp://`, sistem akan menggunakan FTP client
- Jika tidak, sistem akan membaca dari path lokal

---

## 🕐 Konfigurasi Cron Schedule (Quartz)

### **Struktur Konfigurasi di `appsettings.json`:**

```json
{
  "Quartz": {
    "ImportSapNotification": "0 1 13 ? * FRI",  // Sync SAP setiap Jumat jam 13:01
    "AnomaliesRegisterNotification": "0 0 2 1 * ?",  // Setiap tanggal 1 jam 02:00
    "ExportWorkPack": "0 0 2 2 * ?"  // Export Work Pack setiap tanggal 2 jam 02:00
  }
}
```

### **Format Cron Expression (Quartz.NET):**

```
┌───────────── detik (0-59)
│ ┌─────────── menit (0-59)
│ │ ┌───────── jam (0-23)
│ │ │ ┌─────── hari dalam bulan (1-31)
│ │ │ │ ┌───── bulan (1-12 atau JAN-DEC)
│ │ │ │ │ ┌─── hari dalam minggu (0-6 atau SUN-SAT)
│ │ │ │ │ │
* * * * * ?
```

### **Contoh Cron Expression:**

| Cron Expression | Deskripsi |
|----------------|-----------|
| `0 1 13 ? * FRI` | Setiap Jumat jam 13:01 |
| `0 0 2 1 * ?` | Setiap tanggal 1 jam 02:00 |
| `0 0 2 2 * ?` | Setiap tanggal 2 jam 02:00 |
| `0 1 13 ? * MON` | Setiap Senin jam 13:01 |
| `0 0 9 ? * MON-FRI` | Setiap hari kerja (Senin-Jumat) jam 09:00 |
| `0 */30 * * * ?` | Setiap 30 menit |
| `0 0 0 * * ?` | Setiap hari jam 00:00 (tengah malam) |

### **Generator Cron Expression:**
Gunakan tool online: https://www.freeformatter.com/cron-expression-generator-quartz.html

---

## 📁 File-file yang Terkait

### **1. File Konfigurasi:**
- `HCML.Web/appsettings.json` - Konfigurasi production
- `HCML.Web/appsettings.Development.json` - Konfigurasi development

### **2. File Model/Config:**
- `HCML.Web/Models/AIMSConfig.cs` - Class yang membaca konfigurasi FTP dari `appsettings.json`

### **3. File FTP Client:**
- `HCML.Proto/Utilities/FtpClientWrapper.cs` - Wrapper untuk FluentFTP library
- **Namespace:** `HCML.Utility`

### **4. File Job/Quartz:**
- `HCML.Web/Providers/QuartzJobs/ImportSapNotification.cs` - Job untuk import SAP Notification dari FTP
- `HCML.Web/Providers/QuartzJobs/ExportWorkPack.cs` - Job untuk export Work Pack ke FTP
- `HCML.Web/Providers/CustomerQuartzScheduleManager.cs` - Manager untuk register Quartz jobs

### **5. File Dependency Injection:**
- `HCML.Web/Providers/DIServicesExtensions.cs` - Register services dan jobs
- `HCML.Web/Program.cs` - Setup Quartz scheduler

---

## 🔧 Cara Mengubah Konfigurasi

### **1. Mengubah Konfigurasi FTP:**

#### **Langkah-langkah:**

1. **Buka file konfigurasi:**
   ```bash
   # Production
   code HCML.Web/appsettings.json
   
   # Development
   code HCML.Web/appsettings.Development.json
   ```

2. **Edit section `Ftp`:**
   ```json
   {
     "Ftp": {
       "Url": "ftp://your-ftp-server.com",      // Ganti dengan FTP server Anda
       "UserName": "your-username",               // Ganti dengan username FTP
       "Password": "your-password",               // Ganti dengan password FTP
       "DirectoryPath": "INBOUND",                // Folder untuk export
       "ImportDirectoryPath": "OUTBOUND"          // Folder untuk import
     }
   }
   ```

3. **Restart aplikasi** agar konfigurasi ter-load

### **2. Mengubah Schedule Cron:**

#### **Langkah-langkah:**

1. **Buka file konfigurasi:**
   ```bash
   code HCML.Web/appsettings.json
   ```

2. **Edit section `Quartz`:**
   ```json
   {
     "Quartz": {
       "ImportSapNotification": "0 1 13 ? * FRI",  // Ubah sesuai kebutuhan
       "AnomaliesRegisterNotification": "0 0 2 1 * ?",
       "ExportWorkPack": "0 0 2 2 * ?"
     }
   }
   ```

3. **Restart aplikasi** agar schedule ter-update

---

## 🚀 Cara Eksekusi

### **1. Otomatis (Menggunakan Quartz Cron):**

Sistem akan **otomatis menjalankan** job sesuai schedule yang dikonfigurasi di `appsettings.json`.

#### **Kapan Job Berjalan:**

- **ImportSapNotification:** Sesuai cron expression di `Quartz:ImportSapNotification`
  - **Production:** `0 1 13 ? * FRI` = Setiap **Jumat jam 13:01**
  - **Development:** `0 1 13 ? * MON` = Setiap **Senin jam 13:01**

#### **Cara Kerja:**
1. Aplikasi startup → Quartz scheduler di-initialize
2. `CustomerQuartzScheduleManager.InitScheduler()` membaca cron dari `appsettings.json`
3. Job di-register dan di-schedule sesuai cron expression
4. Job akan **otomatis berjalan** sesuai jadwal

### **2. Manual (Via Endpoint/Controller):**

#### **Import SAP Notification:**

**Endpoint:** `POST /WorkPack/ImportSapNotificationAsync`

**Parameter:**
- `readAllFiles` (boolean):
  - `true` = Import semua file di directory OUTBOUND
  - `false` = Hanya import file dengan tanggal hari ini (Senin minggu ini)

**Contoh Request:**
```bash
curl -X POST "http://localhost:5001/WorkPack/ImportSapNotificationAsync" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "readAllFiles=true"
```

**Atau via Browser:**
```
http://localhost:5001/WorkPack/ImportSapNotificationAsync?readAllFiles=true
```

#### **Test FTP Connection:**

**Endpoint:** `GET /workpack/TestFtp`

**Contoh Request:**
```bash
curl "http://localhost:5001/workpack/TestFtp"
```

---

## 📝 Alur Proses Sync SAP

### **Import SAP Notification (ImportSapNotification.cs):**

```
1. Job Triggered (Cron atau Manual)
   ↓
2. Baca konfigurasi FTP dari appsettings.json
   ↓
3. Connect ke FTP Server (jika Url dimulai dengan "ftp://")
   ↓
4. List files di directory OUTBOUND
   - Filter: File dengan pattern HM02-{YYYYMMDD} atau PM02-{YYYYMMDD}
   - Jika allFiles=false: Hanya file dengan tanggal = CurrentWeekMonday
   - Jika allFiles=true: Semua file
   ↓
5. Download file dari FTP ke lokal
   - Lokasi: {CurrentDirectory}/files/notifications/
   ↓
6. Parse CSV dengan CsvHelper (delimiter: semicolon)
   ↓
7. Simpan ke SyncOperation untuk tracking
   ↓
8. Process melalui SapNotificationRepository.AddOrUpdateAssetIntegrity()
   ↓
9. Update Asset Integrity Status berdasarkan Work Order Status
   ↓
10. Parse Anomaly Register dari NOTIF_LONGTXT
   ↓
11. Update/Create Work Pack jika belum ada
```

### **Export Work Pack (ExportWorkPack.cs):**

```
1. Job Triggered (Cron atau Manual)
   ↓
2. Generate CSV file dari Work Pack data
   ↓
3. Connect ke FTP Server
   ↓
4. Upload file ke directory INBOUND
```

---

## 🔍 Troubleshooting

### **1. FTP Connection Failed:**

**Error:** `Cannot connect to FTP server`

**Solusi:**
- Cek `Url`, `UserName`, dan `Password` di `appsettings.json`
- Pastikan FTP server dapat diakses dari server aplikasi
- Test koneksi menggunakan endpoint `/workpack/TestFtp`

### **2. File Tidak Ditemukan:**

**Error:** `File tidak ditemukan di FTP directory`

**Solusi:**
- Pastikan file ada di directory `OUTBOUND` (atau `ImportDirectoryPath`)
- Cek nama file sesuai pattern: `HM02-{YYYYMMDD}-{STATUS}.csv` atau `PM02-{YYYYMMDD}-{STATUS}.csv`
- Jika `allFiles=false`, pastikan tanggal file = Senin minggu ini

### **3. Job Tidak Berjalan:**

**Error:** Job tidak trigger sesuai schedule

**Solusi:**
- Cek log aplikasi untuk melihat apakah job ter-register
- Pastikan cron expression valid
- Restart aplikasi setelah mengubah konfigurasi
- Cek apakah Quartz scheduler berjalan: `CustomerQuartzScheduleManager.InitScheduler()`

### **4. Konfigurasi Tidak Ter-load:**

**Error:** Konfigurasi tidak berubah setelah edit

**Solusi:**
- Pastikan edit file yang benar (`appsettings.json` untuk production, `appsettings.Development.json` untuk development)
- Restart aplikasi
- Cek apakah `AIMSConfig.SetConfigs()` dipanggil saat startup

---

## 📚 Referensi

### **File-file Penting:**

1. **Konfigurasi:**
   - `HCML.Web/appsettings.json`
   - `HCML.Web/appsettings.Development.json`

2. **Code:**
   - `HCML.Web/Models/AIMSConfig.cs` - Baca konfigurasi
   - `HCML.Proto/Utilities/FtpClientWrapper.cs` - FTP client wrapper
   - `HCML.Web/Providers/QuartzJobs/ImportSapNotification.cs` - Import job
   - `HCML.Web/Providers/QuartzJobs/ExportWorkPack.cs` - Export job
   - `HCML.Web/Providers/CustomerQuartzScheduleManager.cs` - Schedule manager

3. **Dokumentasi:**
   - `ANALISIS_SAP_SYNC.md` - Analisis proses sync SAP
   - `CARA_TEST_SYNC_FTP.md` - Cara testing sync FTP

### **Tools:**

- **Cron Expression Generator:** https://www.freeformatter.com/cron-expression-generator-quartz.html
- **Quartz.NET Documentation:** https://www.quartz-scheduler.net/

---

## ✅ Checklist Konfigurasi

- [ ] FTP `Url` sudah benar
- [ ] FTP `UserName` dan `Password` sudah benar
- [ ] `DirectoryPath` (INBOUND) sudah benar
- [ ] `ImportDirectoryPath` (OUTBOUND) sudah benar
- [ ] Cron expression `ImportSapNotification` sudah sesuai kebutuhan
- [ ] Cron expression `ExportWorkPack` sudah sesuai kebutuhan (jika digunakan)
- [ ] File `appsettings.json` atau `appsettings.Development.json` sudah di-save
- [ ] Aplikasi sudah di-restart setelah perubahan konfigurasi
- [ ] Test FTP connection berhasil (`/workpack/TestFtp`)
- [ ] Test import manual berhasil (`/WorkPack/ImportSapNotificationAsync`)

---

**Terakhir di-update:** 2025-01-XX

