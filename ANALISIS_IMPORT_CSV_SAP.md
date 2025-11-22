# Analisis Fitur Import CSV dari SAP di Halaman Reliability Status

## 📋 Ringkasan Eksekutif

**✅ Fitur Import CSV dari SAP telah ditambahkan di halaman Reliability Status!**

Halaman Reliability Status (`/ReliabilityStatus`) sekarang memiliki 2 tombol untuk mengelola data dari SAP:
1. **Import CSV dari SAP** - Upload dan parse file CSV dari SAP, simpan ke database (tanpa update)
2. **Update Data dari SAP** - Proses update data dari CSV yang sudah di-import (update Asset Integrity, Work Pack, Anomaly Register)

### **Key Points:**
- ✅ **Tombol 1**: Import CSV - Upload file CSV dan simpan ke `SyncOperation` table
- ✅ **Tombol 2**: Update Data - Proses update dari `SyncOperation` yang sudah ada
- ✅ **Format CSV**: Delimiter semicolon (;) dengan kolom sesuai format SAP
- ✅ **Two-step process**: Import terlebih dahulu, kemudian update (tidak otomatis)
- ✅ **Error handling**: Comprehensive error handling dengan logging
- ✅ **User feedback**: Alert dan notification untuk user

## 🔍 Lokasi File

### 1. **Controller: `ReliabilityStatusController`**
   - **File**: `HCML.Web/Controllers/ReliabilityStatusController.cs`
   - **Method 1**: `ImportCsvFromSap(IFormFile csvFile)` - POST endpoint untuk upload CSV
   - **Method 2**: `UpdateDataFromSap(int? syncOperationId)` - POST endpoint untuk update data

### 2. **View: `Index.cshtml`**
   - **File**: `HCML.Web/Views/ReliabilityStatus/Index.cshtml`
   - **Tombol 1**: "Import CSV dari SAP" (hijau)
   - **Tombol 2**: "Update Data dari SAP" (biru)
   - **Modal**: Modal dialog untuk upload file CSV

### 3. **Repository Handler: `SapNotificationRepository`**
   - **File**: `Aims.Services/Repositories/SapNotificationRepository.cs`
   - **Method utama**: `AddOrUpdateAssetIntegrity()` - Proses update data
   - Digunakan oleh method `UpdateDataFromSap`

## 🚀 Cara Kerja Fitur Import CSV

### **Flow Process Import CSV:**

```
1. User klik tombol "Import CSV dari SAP"
   ↓
2. Modal dialog muncul untuk upload file
   ↓
3. User pilih file CSV dan klik "Import"
   ↓
4. File di-upload ke server
   ↓
5. Parse CSV dengan CsvHelper (delimiter: semicolon)
   ↓
6. Validasi data CSV
   ↓
7. Simpan ke SyncOperation table (tanpa update data)
   ↓
8. Return success message dengan jumlah records
```

### **Flow Process Update Data:**

```
1. User klik tombol "Update Data dari SAP"
   ↓
2. Konfirmasi dialog muncul
   ↓
3. User konfirmasi
   ↓
4. Ambil data dari SyncOperation (semua atau berdasarkan ID)
   ↓
5. Proses melalui SapNotificationRepository.AddOrUpdateAssetIntegrity()
   ↓
6. Update Asset Integrity Status berdasarkan Work Order Status
   ↓
7. Parse Anomaly Register dari NOTIF_LONGTXT
   ↓
8. Update/Create Work Pack jika belum ada
   ↓
9. Return success message
   ↓
10. Reload dashboard data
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
- `ORDER_ACT_STRT_DATE`, `ORDER_ACT_FIN_DATE`: Format `yyyyMMdd` (actual dates)

## ⚙️ Endpoint API

### **1. Import CSV dari SAP**

**Endpoint**: `POST /ReliabilityStatus/ImportCsvFromSap`

**Request**:
- Method: `POST`
- Content-Type: `multipart/form-data`
- Body: `csvFile` (file upload)

**Response Success**:
```json
{
  "success": true,
  "message": "Berhasil import 150 records dari file sap_data.csv",
  "recordsCount": 150,
  "syncOperationId": 123
}
```

**Response Error**:
```json
{
  "success": false,
  "message": "Error parsing CSV: Invalid format"
}
```

### **2. Update Data dari SAP**

**Endpoint**: `POST /ReliabilityStatus/UpdateDataFromSap`

**Request**:
- Method: `POST`
- Query Parameter (optional): `syncOperationId` - ID sync operation tertentu (jika tidak ada, akan proses semua)

**Response Success**:
```json
{
  "success": true,
  "message": "Berhasil update data dari 2 file(s), total 300 records",
  "filesProcessed": 2,
  "totalRecords": 300
}
```

**Response Error**:
```json
{
  "success": false,
  "message": "Tidak ada data untuk diproses."
}
```

## 🎯 Status Work Order yang Diproses

Sistem memproses status berikut dari SAP saat update data:

| Status | Deskripsi | Aksi di AIMS |
|--------|-----------|--------------|
| **TECO** | Technically Complete | Close Asset Integrity Status, update finish date |
| **CNF/PCNF** | Confirmed | Update status ke InProgress |
| **CRTD** | Created | Update status ke Open |
| **REL** | Released | Update status ke Open |

## 🔧 Cara Menggunakan Fitur

### **Langkah 1: Import CSV**

1. Buka halaman `/ReliabilityStatus`
2. Klik tombol **"Import CSV dari SAP"** (hijau)
3. Modal dialog akan muncul
4. Pilih file CSV yang ingin di-import
5. Klik tombol **"Import"**
6. Tunggu proses selesai
7. Jika berhasil, akan muncul pesan sukses dengan jumlah records
8. Modal akan tertutup otomatis setelah 2 detik

### **Langkah 2: Update Data**

1. Setelah import CSV selesai, klik tombol **"Update Data dari SAP"** (biru)
2. Konfirmasi dialog akan muncul
3. Klik **"OK"** untuk melanjutkan
4. Tunggu proses update selesai
5. Dashboard akan otomatis reload setelah update selesai

## 📊 Data yang Diupdate oleh Update Data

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
- Log level: Information/Error
- Log file: `log/log.txt`
- Log mencakup:
  - Start/finish import
  - File yang di-upload
  - Error parsing
  - Jumlah records yang di-import
  - Error update data

### **User Feedback:**
- Success/Error alert di modal (untuk import)
- Success/Error alert di browser (untuk update)
- Auto-reload dashboard setelah update berhasil

## 🛠️ Troubleshooting

### **Issue: File tidak bisa di-upload**
- Check format file (harus .csv)
- Check ukuran file (tidak terlalu besar)
- Check koneksi internet
- Lihat log untuk error detail

### **Issue: Error parsing CSV**
- Check format CSV (delimiter semicolon)
- Check header CSV sesuai format yang diharapkan
- Check encoding file (UTF-8 recommended)
- Lihat log untuk parsing errors

### **Issue: Data tidak terupdate**
- Pastikan sudah klik "Update Data dari SAP" setelah import
- Check format CSV (delimiter semicolon)
- Verify WORKPACK NO match dengan database
- Check ORDER_SYS_STATUS valid
- Lihat log untuk update errors

### **Issue: Anomaly tidak tercreate**
- Check NOTIF_LONGTXT tidak kosong
- Verify EQUIPMENT match dengan SAPNumber di database
- Check apakah anomaly sudah ada (by NOTIF_NUMBER)

## 📝 Database Tables Terkait

1. **SyncOperations** - History sync operations (menyimpan CSV yang di-import)
2. **SapNotifications** - Data notification dari SAP (array di SyncOperation)
3. **AssetIntegrityStatuses** - Status integritas aset
4. **WorkPacks** - Work pack data
5. **AnomalyRegisters** - Anomaly findings
6. **Equipments** - Equipment master data

## 📌 Quick Reference

### **File-file Penting:**
| File | Lokasi | Fungsi |
|------|--------|--------|
| `ReliabilityStatusController.cs` | `HCML.Web/Controllers/` | Controller dengan 2 endpoint (Import & Update) |
| `Index.cshtml` | `HCML.Web/Views/ReliabilityStatus/` | View dengan 2 tombol dan modal |
| `SapNotificationRepository.cs` | `Aims.Services/Repositories/` | Business logic handler untuk update |
| `SapNotification` model | `HCML.Data/Models/WorkOrder.cs` | Data model untuk CSV |
| `SyncOperation` model | `HCML.Data/Models/SyncOperation.cs` | Model untuk tracking import |

### **Cara Cepat Menggunakan:**

1. **Import CSV:**
   - Klik tombol hijau "Import CSV dari SAP"
   - Pilih file CSV
   - Klik Import
   - Tunggu pesan sukses

2. **Update Data:**
   - Klik tombol biru "Update Data dari SAP"
   - Konfirmasi
   - Tunggu proses selesai
   - Dashboard akan reload otomatis

## ✅ Kesimpulan

**Fitur Import CSV dari SAP di halaman Reliability Status telah berhasil ditambahkan dengan fitur:**

✅ **Two-step process** - Import CSV terlebih dahulu, kemudian update (tidak otomatis)
✅ **Upload file CSV** via modal dialog dengan validasi
✅ **Parse CSV** dengan CsvHelper (delimiter semicolon)
✅ **Save to SyncOperation** untuk tracking history
✅ **Update data** dari SyncOperation yang sudah di-import
✅ **Asset Integrity update** berdasarkan Work Order status (TECO, CNF, CRTD, REL)
✅ **Work Pack management** auto-create/update jika belum ada
✅ **Anomaly Register parsing** dari NOTIF_LONGTXT field
✅ **Sync history tracking** via SyncOperation table
✅ **Comprehensive logging** dengan Serilog
✅ **Error handling** yang robust dengan try-catch
✅ **User feedback** dengan alert dan notification
✅ **Auto-reload dashboard** setelah update berhasil

**File utama**: 
- `HCML.Web/Controllers/ReliabilityStatusController.cs` (2 method: ImportCsvFromSap & UpdateDataFromSap)
- `HCML.Web/Views/ReliabilityStatus/Index.cshtml` (2 tombol + modal)

## 🛠️ Bantuan yang Bisa Saya Berikan

Saya bisa membantu dengan:
- ✅ **Modifikasi logic import** - tambah/ubah validasi CSV
- ✅ **Tambah field baru dari SAP** - extend model dan parsing
- ✅ **Adjust status mapping** - ubah mapping WO status ke AIMS status
- ✅ **Optimasi performance** - improve query dan bulk operations
- ✅ **Fix issues** - debug dan fix bugs yang ditemukan
- ✅ **Tambah monitoring/alerting** - email notification, dashboard
- ✅ **Custom filtering** - tambah kondisi filter file
- ✅ **Error recovery** - retry mechanism, dead letter queue
- ✅ **Testing** - buat unit test atau integration test

Silakan beri tahu jika ada adjustment spesifik yang ingin dilakukan!

