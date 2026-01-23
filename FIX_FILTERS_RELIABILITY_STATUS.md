# ✅ Fix Semua Filter di ReliabilityStatus

## 🔍 Masalah yang Ditemukan

Beberapa filter di halaman `/ReliabilityStatus` tidak berfungsi:
1. **Asset Category** - Tidak diimplementasikan di beberapa method
2. **Work Center** - Tidak diimplementasikan di beberapa method
3. Query menggunakan `FunctionalLocation` [NotMapped] bukan `FUNCTIONAL_LOCATION`

## ✅ Perbaikan yang Dilakukan

### 1. GetWorkOrders - Menambahkan Filter Asset Category & Work Center

**Sebelum:**
```csharp
if (!string.IsNullOrEmpty(assetCategory))
{
    // Filter berdasarkan asset category jika ada mapping
}

if (!string.IsNullOrEmpty(workCenter))
{
    // Filter berdasarkan work center
}
```

**Sesudah:**
```csharp
if (!string.IsNullOrEmpty(assetCategory))
{
    // Filter berdasarkan asset category (Mech, Elect, Inst) dari MnWkCtr atau ASSET_CLASS
    var assetCategoryLower = assetCategory.ToLower();
    query = query.Where(x => 
        (x.MnWkCtr != null && (
            (assetCategoryLower == "mech" && (x.MnWkCtr.ToLower().Contains("mech") || x.MnWkCtr.ToLower().Contains("mechanical"))) ||
            (assetCategoryLower == "elect" && (x.MnWkCtr.ToLower().Contains("elec") || x.MnWkCtr.ToLower().Contains("electrical"))) ||
            (assetCategoryLower == "inst" && (x.MnWkCtr.ToLower().Contains("inst") || x.MnWkCtr.ToLower().Contains("instrument")))
        )) ||
        (x.ASSET_CLASS != null && (
            (assetCategoryLower == "mech" && x.ASSET_CLASS.ToLower().Contains("mech")) ||
            (assetCategoryLower == "elect" && x.ASSET_CLASS.ToLower().Contains("elec")) ||
            (assetCategoryLower == "inst" && x.ASSET_CLASS.ToLower().Contains("inst"))
        ))
    );
}

if (!string.IsNullOrEmpty(workCenter))
{
    // Filter berdasarkan work center dari MnWkCtr atau extract dari FUNCTIONAL_LOCATION
    var workCenterLower = workCenter.ToLower();
    var allDataForWorkCenter = query.ToList();
    allDataForWorkCenter = allDataForWorkCenter.Where(x => 
        (x.MnWkCtr != null && x.MnWkCtr.ToLower().Contains(workCenterLower)) ||
        (!string.IsNullOrEmpty(x.FUNCTIONAL_LOCATION) && ExtractWorkCenter(x.FUNCTIONAL_LOCATION).ToLower() == workCenterLower)
    ).ToList();
    query = allDataForWorkCenter.AsQueryable();
}
```

### 2. GetKPIData - Menambahkan Filter Asset Category & Work Center

Menambahkan filter yang sama seperti di GetWorkOrders untuk konsistensi.

### 3. GetChartData - Menambahkan Filter Asset Category & Work Center

Menambahkan filter assetCategory dan workCenter sebelum filter PM/CM.

### 4. GetAssetDistribution - Sudah Ada, Perbaikan Query

Filter sudah ada, hanya perlu memastikan menggunakan `FUNCTIONAL_LOCATION` bukan `FunctionalLocation`.

### 5. Perbaikan Query Menggunakan FUNCTIONAL_LOCATION

Mengganti semua penggunaan `FunctionalLocation` [NotMapped] menjadi `FUNCTIONAL_LOCATION` di query LINQ to Entities.

## 📝 File yang Dimodifikasi

**File:** `HCML.Web/Controllers/ReliabilityStatusController.cs`

**Methods yang diperbaiki:**
1. `GetWorkOrders()` - Line ~82-143
2. `GetKPIData()` - Line ~385-439
3. `GetChartData()` - Line ~687-759
4. `GetAssetDistribution()` - Line ~926-997

## 🧪 Testing

Setelah aplikasi restart, test semua filter:

1. **Asset Type** (BD, MBH, MDA)
   - Filter berdasarkan FUNCTIONAL_LOCATION yang mengandung nilai tersebut

2. **Asset Category** (Mech, Elect, Inst)
   - Filter berdasarkan MnWkCtr atau ASSET_CLASS yang mengandung:
     - "mech" untuk Mechanical
     - "elec" untuk Electrical
     - "inst" untuk Instrument

3. **Work Center** (Mech, Elect, Inst)
   - Filter berdasarkan MnWkCtr yang mengandung nilai tersebut
   - Atau extract dari FUNCTIONAL_LOCATION menggunakan ExtractWorkCenter()

4. **PM/CM Type** (PM, CM)
   - PM: Type = HM02 dan MAT = H03, H04, H05, H06, atau H07
   - CM: Type = HM01 dan MAT = H01, H02, H03, atau H05

5. **Status** (Open, CLSD, TECO, REL)
   - Filter berdasarkan NOTIF_SYSTEM_STATUS atau ORDER_SYS_STATUS

6. **Priority** (HIGH, Medium, Low)
   - Filter berdasarkan kolom Priority

## 🔍 Kriteria Filter

### Asset Category
- **Mech**: `MnWkCtr` mengandung "mech" atau "mechanical" ATAU `ASSET_CLASS` mengandung "mech"
- **Elect**: `MnWkCtr` mengandung "elec" atau "electrical" ATAU `ASSET_CLASS` mengandung "elec"
- **Inst**: `MnWkCtr` mengandung "inst" atau "instrument" ATAU `ASSET_CLASS` mengandung "inst"

### Work Center
- **Mech**: `MnWkCtr` mengandung "mech" ATAU `FUNCTIONAL_LOCATION` mengandung "MECH"
- **Elect**: `MnWkCtr` mengandung "elect" ATAU `FUNCTIONAL_LOCATION` mengandung "ELECT"
- **Inst**: `MnWkCtr` mengandung "inst" ATAU `FUNCTIONAL_LOCATION` mengandung "INST"

## ⚠️ Catatan Penting

1. **Filter Asset Category dan Work Center** sekarang sudah diimplementasikan di semua method
2. **Query menggunakan `FUNCTIONAL_LOCATION`** langsung (bukan `FunctionalLocation` [NotMapped])
3. **Filter bekerja secara kombinasi** - semua filter yang dipilih akan diterapkan bersamaan
4. **Reset Filter** akan mengosongkan semua filter dan reload data

## 🎯 Hasil yang Diharapkan

Setelah perbaikan:
- ✅ Semua filter berfungsi dengan benar
- ✅ Filter dapat dikombinasikan (multiple filters)
- ✅ Data ter-filter sesuai kriteria yang dipilih
- ✅ KPI, Chart, dan Table ter-update sesuai filter
- ✅ Asset Distribution chart ter-update sesuai filter

---

**Setelah aplikasi restart, semua filter seharusnya sudah berfungsi!** ✅

Silakan test dengan memilih berbagai kombinasi filter dan pastikan data ter-filter dengan benar.

