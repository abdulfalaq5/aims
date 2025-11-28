# Cara Memperbaiki Masalah Halaman ReliabilityStatus Tidak Bisa Diakses

## ⚠️ Masalah
Halaman `http://localhost:5001/ReliabilityStatus` tidak bisa diakses meskipun tabel `ReliabilityData` sudah dibuat.

## ✅ Solusi Langkah Demi Langkah

### Langkah 1: Stop Aplikasi yang Sedang Berjalan
Jika aplikasi sedang berjalan, tekan `Ctrl+C` di terminal untuk menghentikannya.

### Langkah 2: Rebuild Aplikasi
Setelah menambahkan entity `ReliabilityData` baru, aplikasi **WAJIB** di-rebuild:

```bash
cd /Users/falaqmsi/Documents/freelance/aims
dotnet clean
dotnet build
```

**Catatan**: `dotnet clean` akan membersihkan build sebelumnya dan memastikan semua perubahan dikompilasi ulang.

### Langkah 3: Restart Aplikasi
Setelah rebuild berhasil, jalankan aplikasi lagi:

```bash
dotnet run --project HCML.Web
```

atau jika menggunakan launch settings:

```bash
dotnet run
```

### Langkah 4: Verifikasi Database
Pastikan tabel sudah dibuat dengan benar di Adminer:

```sql
-- Jalankan query ini di Adminer untuk memastikan tabel ada
SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'ReliabilityData'
ORDER BY ORDINAL_POSITION;
```

### Langkah 5: Test Akses Halaman
1. Buka browser
2. Akses: `http://localhost:5001/ReliabilityStatus`
3. Jika masih error, lihat Langkah 6

### Langkah 6: Cek Error Detail

#### A. Cek Browser Console (F12)
1. Buka Developer Tools (F12)
2. Buka tab **Console**
3. Lihat error JavaScript yang muncul
4. Buka tab **Network**
5. Cari request yang gagal (status merah)
6. Klik request yang gagal untuk melihat detail error

#### B. Cek Log Aplikasi
Lihat output di terminal/console tempat aplikasi dijalankan untuk melihat error detail.

#### C. Common Error Messages

**Error: "Table 'ReliabilityData' does not exist"**
- ✅ **Solusi**: Jalankan script SQL di Adminer lagi

**Error: "Object reference not set to an instance"**
- ✅ **Solusi**: Pastikan rebuild aplikasi sudah dilakukan

**Error: "Could not load type 'ReliabilityData'"**
- ✅ **Solusi**: Rebuild aplikasi dengan `dotnet clean` kemudian `dotnet build`

**Error: 404 Not Found**
- ✅ **Solusi**: 
  1. Pastikan controller `ReliabilityStatusController` ada
  2. Pastikan view file `Views/ReliabilityStatus/Index.cshtml` ada
  3. Restart aplikasi

**Error: 500 Internal Server Error**
- ✅ **Solusi**: 
  1. Cek log aplikasi untuk detail error
  2. Pastikan database connection string benar
  3. Pastikan semua dependency sudah terinstall

## 🔍 Checklist Verifikasi

Sebelum mencoba akses halaman, pastikan:

- [ ] Tabel `ReliabilityData` sudah dibuat di database
- [ ] File `HCML.Data/Models/ReliabilityData.cs` ada
- [ ] File `Aims.DataPersistence/AIMSDb.cs` sudah memiliki `DbSet<ReliabilityData> ReliabilityDatas`
- [ ] File `Aims.Services/Repositories/IUnitOfWork.cs` sudah memiliki `GenericRepository<ReliabilityData> ReliabilityData`
- [ ] File `Aims.Services/Repositories/UnitOfWorkPipeline.cs` sudah memiliki implementasi `ReliabilityData` repository
- [ ] File `HCML.Web/Controllers/ReliabilityStatusController.cs` ada
- [ ] File `HCML.Web/Views/ReliabilityStatus/Index.cshtml` ada
- [ ] Aplikasi sudah di-rebuild setelah semua perubahan
- [ ] Aplikasi sudah di-restart setelah rebuild

## 🚀 Quick Fix Command

Jalankan semua command ini secara berurutan:

```bash
cd /Users/falaqmsi/Documents/freelance/aims
dotnet clean
dotnet build
# Tunggu sampai build selesai, kemudian:
dotnet run --project HCML.Web
```

## 📝 Jika Masih Error

Jika setelah semua langkah di atas masih error, kirimkan informasi berikut:

1. **Error message** dari browser console (F12)
2. **Error message** dari log aplikasi (terminal/console)
3. **Screenshot** error yang muncul
4. **Output** dari command `dotnet build`

## ✅ Expected Result

Setelah langkah-langkah di atas, halaman `http://localhost:5001/ReliabilityStatus` seharusnya:
- ✅ Bisa diakses tanpa error
- ✅ Menampilkan dashboard Reliability Status
- ✅ Menampilkan tabel "Work Order Details"
- ✅ Menampilkan tabel "Reliability Summary" di bawahnya
- ✅ Semua fitur berfungsi normal

