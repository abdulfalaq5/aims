# ✅ Fix Asset Distribution FIELD Chart - Data Tidak Muncul

## 🔍 Masalah yang Ditemukan

Diagram **Asset Distribution FIELD** di halaman `/ReliabilityStatus` tidak menampilkan data.

## 🐛 Root Cause

Sama seperti masalah Reliability Summary sebelumnya, query di method `GetAssetDistribution()` menggunakan property `FunctionalLocation` yang merupakan `[NotMapped]` property. Property `[NotMapped]` tidak bisa digunakan dalam LINQ to Entities query karena tidak ada di database.

**Masalah spesifik:**
1. **Line 876-878**: Query menggunakan `x.FunctionalLocation` yang `[NotMapped]`
2. **Line 947, 952, 957, 962**: Menggunakan `x.AssetClass` yang juga `[NotMapped]` alias untuk `ASSET_CLASS`

## ✅ Perbaikan yang Dilakukan

### 1. Perbaikan Query Filter AssetType

**Sebelum:**
```csharp
query = query.Where(x => 
    x.FunctionalLocation != null &&  // ❌ Error: [NotMapped]
    x.FunctionalLocation.ToLower().Contains(assetTypeLower)
);
```

**Sesudah:**
```csharp
query = query.Where(x => 
    x.FUNCTIONAL_LOCATION != null &&  // ✅ Gunakan property database
    x.FUNCTIONAL_LOCATION.ToLower().Contains(assetTypeLower)
);
```

### 2. Perbaikan Count by Asset Category

**Sebelum:**
```csharp
var electrical = allData.Count(x => 
    (x.MnWkCtr != null && ...) ||
    (x.AssetClass != null && x.AssetClass.ToLower().Contains("elect"))  // ❌ [NotMapped]
);
```

**Sesudah:**
```csharp
var electrical = allData.Count(x => 
    (x.MnWkCtr != null && ...) ||
    (x.ASSET_CLASS != null && x.ASSET_CLASS.ToLower().Contains("elect"))  // ✅ Property database
);
```

**Diterapkan untuk semua kategori:**
- `electrical` - menggunakan `ASSET_CLASS` langsung
- `mechanical` - menggunakan `ASSET_CLASS` langsung
- `instrument` - menggunakan `ASSET_CLASS` langsung
- `hse` - menggunakan `ASSET_CLASS` langsung

### 3. Menambahkan Logging untuk Debugging

```csharp
_logger.Debug($"GetAssetDistribution: Found {allData.Count} records after filters (assetType={assetType}, pmCmType={pmCmType}, status={status}, priority={priority})");
_logger.Debug($"GetAssetDistribution: electrical={electrical}, mechanical={mechanical}, instrument={instrument}, hse={hse}");
```

## 📝 File yang Dimodifikasi

**File:** `HCML.Web/Controllers/ReliabilityStatusController.cs`
- **Method:** `GetAssetDistribution()`
- **Line:** ~872-974

## 🧪 Testing

Setelah aplikasi restart, test dengan:

1. **Refresh halaman Reliability Status** di browser
2. **Cek diagram Asset Distribution FIELD** - seharusnya menampilkan data
3. **Cek log** untuk melihat jumlah records dan hasil perhitungan:
   ```bash
   docker logs aims-web-1 --tail 50 | grep "GetAssetDistribution"
   ```

## 🔍 Verifikasi Data di Database

Jika masih tidak muncul, verifikasi data di database:

```sql
-- Cek apakah ada data dengan MnWkCtr atau ASSET_CLASS yang sesuai
SELECT 
    COUNT(*) as TotalRecords,
    COUNT(CASE WHEN MnWkCtr LIKE '%elect%' OR MnWkCtr LIKE '%electrical%' OR ASSET_CLASS LIKE '%elect%' THEN 1 END) as Electrical,
    COUNT(CASE WHEN MnWkCtr LIKE '%mech%' OR MnWkCtr LIKE '%mechanical%' OR ASSET_CLASS LIKE '%mech%' THEN 1 END) as Mechanical,
    COUNT(CASE WHEN MnWkCtr LIKE '%inst%' OR MnWkCtr LIKE '%instrument%' OR ASSET_CLASS LIKE '%inst%' THEN 1 END) as Instrument,
    COUNT(CASE WHEN MnWkCtr LIKE '%hse%' OR ASSET_CLASS LIKE '%hse%' THEN 1 END) as HSE
FROM SapNotifications
WHERE FUNCTIONAL_LOCATION IS NOT NULL AND FUNCTIONAL_LOCATION != '';

-- Cek sample data untuk melihat nilai MnWkCtr dan ASSET_CLASS
SELECT TOP 20 
    FUNCTIONAL_LOCATION,
    MnWkCtr,
    ASSET_CLASS,
    Type,
    MAT
FROM SapNotifications
WHERE FUNCTIONAL_LOCATION IS NOT NULL AND FUNCTIONAL_LOCATION != '';
```

## ⚠️ Catatan Penting

### Kategori Asset Distribution

Diagram mengelompokkan data berdasarkan:
1. **MnWkCtr** (Main Work Center) - kolom di database
2. **ASSET_CLASS** - kolom di database

**Kriteria pengelompokan:**
- **Electrical**: `MnWkCtr` mengandung "elect" atau "electrical" ATAU `ASSET_CLASS` mengandung "elect"
- **Mechanical**: `MnWkCtr` mengandung "mech" atau "mechanical" ATAU `ASSET_CLASS` mengandung "mech"
- **Instrument**: `MnWkCtr` mengandung "inst" atau "instrument" ATAU `ASSET_CLASS` mengandung "inst"
- **HSE**: `MnWkCtr` mengandung "hse" ATAU `ASSET_CLASS` mengandung "hse"

### Jika Data Masih Tidak Muncul

Kemungkinan penyebab:
1. **Data tidak memiliki MnWkCtr atau ASSET_CLASS yang sesuai** - Cek query SQL di atas
2. **Data kosong** - Pastikan sudah import CSV dengan benar
3. **Filter terlalu ketat** - Cek apakah filter assetType, pmCmType, status, atau priority menghilangkan semua data

## 🎯 Hasil yang Diharapkan

Setelah perbaikan:
- ✅ Diagram Asset Distribution FIELD menampilkan data dari `SapNotifications`
- ✅ Data dikelompokkan berdasarkan kategori: Electrical, Mechanical, Instrument, HSE
- ✅ Filter bekerja dengan benar (assetType, pmCmType, status, priority)
- ✅ Logging membantu debugging jika ada masalah

---

**Setelah aplikasi restart, diagram Asset Distribution FIELD seharusnya sudah menampilkan data!** ✅

**Jika masih tidak muncul, kemungkinan data di database tidak memiliki nilai `MnWkCtr` atau `ASSET_CLASS` yang sesuai dengan kriteria pengelompokan.**

