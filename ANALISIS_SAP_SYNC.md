# Analisis Script Sync SAP di Sistem AIMS

## 📋 Ringkasan Eksekutif

**✅ YA, sistem ini memiliki script untuk sync SAP!**

Sistem AIMS memiliki mekanisme sinkronisasi data dari **SAP (Sistem Enterprise Resource Planning)** melalui import file CSV dari FTP server. Script ini berjalan secara **scheduled (otomatis)** dan juga bisa di-trigger **manual**.

### **Key Points:**
- ✅ **Script utama**: `ImportSapNotification.cs` (Quartz Job)
- ✅ **Scheduled**: Berjalan otomatis sesuai cron di `appsettings.json`
- ✅ **Manual trigger**: Via endpoint `POST /WorkPack/ImportSapNotificationAsync`
- ✅ **Source**: File CSV dari FTP server dengan pattern `HM02-{date}` atau `PM02-{date}`
- ✅ **Update**: Asset Integrity Status, Work Pack, Anomaly Register
- ✅ **Tracking**: History sync disimpan di `SyncOperation` table

## 🔍 Lokasi Script Sync SAP

### 1. **Main Job Class: `ImportSapNotification`**
   - **File**: `HCML.Web/Providers/QuartzJobs/ImportSapNotification.cs`
   - **Type**: Quartz Job yang berjalan secara scheduled
   - **Interface**: `IMyRecurringJob`, `IJob`

### 2. **Repository Handler: `SapNotificationRepository`**
   - **File**: `Aims.Services/Repositories/SapNotificationRepository.cs`
   - **Method utama**: `AddOrUpdateAssetIntegrity()`
   - **Method tambahan**: `ParseAnomalyRegister()`

### 3. **Model Data: `SapNotification`**
   - **File**: `HCML.Data/Models/WorkOrder.cs` (line 36-104)
   - Berisi field-field dari SAP notification

### 4. **Sync Operation Tracking: `SyncOperation`**
   - **File**: `HCML.Data/Models/SyncOperation.cs`
   - Menyimpan history setiap sync operation

## 🚀 Cara Kerja Sync SAP

### **Flow Process:**

```
1. Scheduled Job Trigger (Quartz)
   ↓
2. ImportSapNotification.Execute() dipanggil
   ↓
3. Connect ke FTP Server
   ↓
4. List files dengan pattern HM02-{date} atau PM02-{date}
   ↓
5. Download CSV files dari FTP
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

## 📄 Format File CSV yang Diharapkan

File CSV dari SAP harus memiliki format dengan **delimiter semicolon (;)** dan kolom-kolom berikut:

```csv
NOTIF_NUMBER;NOTIF_DESCRIPTION;NOTIF_SYSTEM_STATUS;NOTIF_USER_STATUS;FUNCTIONAL_LOCATION;FUNCTLOC_DESCRP;EQUIPMENT;EQUIPMENT_DESCRP;ORDER_NUMBER;ORDER_TYPE;ORDER_DESCRIPTION;PM_ACT_TYPE;ORDER_START_DATE;ORDER_START_TIME;ORDER_FINISH_DATE;ORDER_FINISH_TIME;ORDER_USR_STATUS;ORDER_SYS_STATUS;WORKPACK NO;NOTIF_LONGTXT;ORDER_ACT_STRT_DATE;ORDER_ACT_STRT_TIME;ORDER_ACT_FIN_DATE;ORDER_ACT_FIN_TIME
```

### **Field Penting:**
- `ORDER_NUMBER`: Nomor Work Order dari SAP
- `ORDER_SYS_STATUS`: Status sistem (CRTD, REL, CNF, TECO, dll)
- `WORKPACK NO`: Nomor work pack di AIMS
- `FUNCTIONAL_LOCATION`: Functional location equipment
- `EQUIPMENT`: Nomor equipment SAP
- `NOTIF_LONGTXT`: Long text untuk anomaly register
- `ORDER_START_DATE`, `ORDER_FINISH_DATE`: Format `yyyyMMdd`

### **Naming Convention File:**
- Pattern: `HM02-{YYYYMMDD}-{STATUS}.csv` atau `PM02-{YYYYMMDD}-{STATUS}.csv`
- Contoh: `HM02-20211108-REL.csv`, `PM02-20211108-TECO.csv`
- **Filter Logic**: 
  - Jika `allFiles=false`: Hanya file dengan tanggal = CurrentWeekMonday (Senin minggu ini)
  - Jika `allFiles=true`: Semua file di FTP directory
  - Pattern matching: File harus mengandung `HM02-{date}` atau `PM02-{date}`

## ⚙️ Konfigurasi

### **1. FTP Configuration di `appsettings.json`:**

```json
"Ftp": {
  "Url": "ftp://ftp.hcml.co.id",
  "UserName": "ftpUserName",
  "Password": "ftpPassword",
  "DirectoryPath": "INBOUND",
  "ImportDirectoryPath": "OUTBOUND"
}
```

### **2. Quartz Schedule di `appsettings.json`:**

```json
"Quartz": {
  "ImportSapNotification": "0 1 13 ? * FRI"
}
```

**Default di Program.cs**: `"0/5 * * * * ?"` (setiap 5 detik - untuk testing)
**Production**: Biasanya dijadwalkan harian atau mingguan

### **3. Local Directory untuk File:**
- Path: `{CurrentDirectory}/files/notifications/`
- File yang didownload dari FTP disimpan di sini

## 🎯 Status Work Order yang Diproses

Sistem memproses status berikut dari SAP:

| Status | Deskripsi | Aksi di AIMS |
|--------|-----------|--------------|
| **TECO** | Technically Complete | Close Asset Integrity Status, update finish date |
| **CNF/PCNF** | Confirmed | Update status ke InProgress |
| **CRTD** | Created | Update status ke Open |
| **REL** | Released | Update status ke Open |

## 🔧 Cara Trigger Sync SAP

### **1. Automatic (Scheduled)**
   - Berjalan otomatis sesuai cron expression di `appsettings.json`
   - Diatur di `Program.cs` line 103

### **2. Manual Trigger via API/Controller**

**Endpoint**: `POST /WorkPack/ImportSapNotificationAsync`

**Controller**: `HCML.Web/Controllers/WorkPackController.cs` (line 255-278)

**Parameter**:
- `readAllFiles` (bool): 
  - `false`: Hanya file dengan pattern HM02/PM02 hari ini (default)
  - `true`: Semua file di FTP directory

**Contoh Call**:
```csharp
// Via Controller
[HttpPost]
public async Task<IActionResult> ImportSapNotificationAsync([FromForm] bool readAllFiles)
{
    _importSapNotification.allFiles = readAllFiles;
    await _importSapNotification.Run();
    return Ok();
}
```

**Via HTTP Request**:
```bash
# Trigger dengan hanya file hari ini
POST /WorkPack/ImportSapNotificationAsync
Content-Type: application/x-www-form-urlencoded

readAllFiles=false

# Trigger dengan semua file
POST /WorkPack/ImportSapNotificationAsync
Content-Type: application/x-www-form-urlencoded

readAllFiles=true
```

**Via cURL**:
```bash
curl -X POST "http://localhost:5001/WorkPack/ImportSapNotificationAsync" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "readAllFiles=true"
```

### **3. Manual Trigger via Quartz Scheduler**

Bisa trigger langsung melalui Quartz scheduler:

```csharp
var scheduler = await _schedulerFactory.GetScheduler();
await scheduler.TriggerJob(new JobKey("ImportSapNotification"));
```

**Monitoring Status**:
- Endpoint: `/SysAdmin/TriggerStatus` (GET)
- Menampilkan status semua scheduled jobs termasuk ImportSapNotification
- Menampilkan next fire time
- Controller: `HCML.Web/Controllers/SysAdminController.cs` (line 195-215)

## 📊 Data yang Diupdate oleh Sync SAP

### **1. Asset Integrity Status**
   - Update status berdasarkan Work Order status
   - Close integrity jika TECO
   - Set InProgress jika CNF/PCNF
   - Set Open jika CRTD/REL

### **2. Work Pack**
   - Update work pack status
   - Create work pack baru jika belum ada (match dengan Equipment)
   - Update work order number

### **3. Anomaly Register**
   - Parse dari `NOTIF_LONGTXT`
   - Create anomaly register baru jika ada findings
   - Link dengan equipment berdasarkan SAP number

### **4. Sync Operation History**
   - Record setiap sync operation
   - Simpan filename, timestamp, hostname
   - Track semua SAP notifications yang diimport

## 🔍 Monitoring & Logging

### **Logging dengan Serilog:**
- Log level: Debug/Information
- Log file: `log/log.txt`
- Log mencakup:
  - Start/finish import
  - File yang didownload
  - Error parsing
  - Jumlah work pack yang diupdate

### **Monitoring via SysAdmin:**
- Endpoint: `/SysAdmin/TriggerStatus`
- Menampilkan status trigger dan next fire time
- Bisa lihat status job ImportSapNotification

## 🛠️ Troubleshooting

### **Issue: File tidak terdownload**
- Check FTP connection di `AIMSConfig`
- Verify FTP credentials
- Check network connectivity
- Lihat log untuk error detail

### **Issue: Data tidak terupdate**
- Check format CSV (delimiter semicolon)
- Verify WORKPACK NO match dengan database
- Check ORDER_SYS_STATUS valid
- Lihat log untuk parsing errors

### **Issue: Anomaly tidak tercreate**
- Check NOTIF_LONGTXT tidak kosong
- Verify EQUIPMENT match dengan SAPNumber di database
- Check apakah anomaly sudah ada (by NOTIF_NUMBER)

## 📝 Database Tables Terkait

1. **SapSyncOperations** - History sync operations
2. **SapNotifications** - Data notification dari SAP
3. **AssetIntegrityStatuses** - Status integritas aset
4. **WorkPacks** - Work pack data
5. **AnomalyRegisters** - Anomaly findings
6. **Equipments** - Equipment master data

## 📌 Quick Reference

### **File-file Penting:**
| File | Lokasi | Fungsi |
|------|--------|--------|
| `ImportSapNotification.cs` | `HCML.Web/Providers/QuartzJobs/` | Main job class untuk sync |
| `SapNotificationRepository.cs` | `Aims.Services/Repositories/` | Business logic handler |
| `SapNotification` model | `HCML.Data/Models/WorkOrder.cs` | Data model |
| `FtpClientWrapper.cs` | `HCML.Proto/Utilities/` | FTP client wrapper |
| `WorkPackController.cs` | `HCML.Web/Controllers/` | Manual trigger endpoint |

### **Cara Cepat Trigger Manual:**
```bash
# Via HTTP POST
curl -X POST "http://localhost:5001/WorkPack/ImportSapNotificationAsync" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "readAllFiles=false"
```

### **Check Status Job:**
- Endpoint: `GET /SysAdmin/TriggerStatus`
- Menampilkan next fire time dan status job

## ✅ Kesimpulan

**Sistem AIMS memiliki script sync SAP yang lengkap dan production-ready dengan fitur:**

✅ **Automatic scheduled sync** via Quartz (configurable cron)
✅ **Manual trigger** via API endpoint (`/WorkPack/ImportSapNotificationAsync`)
✅ **FTP integration** untuk download file dari remote server
✅ **CSV parsing** dengan CsvHelper (delimiter semicolon)
✅ **Smart file filtering** berdasarkan pattern HM02/PM02 dan tanggal
✅ **Asset Integrity update** berdasarkan Work Order status (TECO, CNF, CRTD, REL)
✅ **Work Pack management** auto-create/update jika belum ada
✅ **Anomaly Register parsing** dari NOTIF_LONGTXT field
✅ **Sync history tracking** via SyncOperation table
✅ **Comprehensive logging** dengan Serilog
✅ **Error handling** yang robust dengan try-catch
✅ **Real-time notification** via SignalR hub

**Script utama**: 
- `HCML.Web/Providers/QuartzJobs/ImportSapNotification.cs` (Job executor)
- `Aims.Services/Repositories/SapNotificationRepository.cs` (Business logic)

## 🛠️ Bantuan yang Bisa Saya Berikan

Saya bisa membantu dengan:
- ✅ **Modifikasi logic sync** - tambah/ubah business rules
- ✅ **Tambah field baru dari SAP** - extend model dan parsing
- ✅ **Adjust status mapping** - ubah mapping WO status ke AIMS status
- ✅ **Optimasi performance** - improve query dan bulk operations
- ✅ **Fix issues** - debug dan fix bugs yang ditemukan
- ✅ **Tambah monitoring/alerting** - email notification, dashboard
- ✅ **Custom filtering** - tambah kondisi filter file
- ✅ **Error recovery** - retry mechanism, dead letter queue
- ✅ **Testing** - buat unit test atau integration test

Silakan beri tahu jika ada adjustment spesifik yang ingin dilakukan!

