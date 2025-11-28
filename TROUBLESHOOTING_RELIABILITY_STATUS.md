# Troubleshooting - Halaman ReliabilityStatus Tidak Bisa Diakses

## Masalah
Halaman `http://localhost:5001/ReliabilityStatus` tidak bisa diakses meskipun tabel `ReliabilityData` sudah dibuat.

## Langkah Troubleshooting

### 1. Rebuild Aplikasi
Setelah menambahkan entity baru, aplikasi perlu di-rebuild:

```bash
cd /Users/falaqmsi/Documents/freelance/aims
dotnet build
```

### 2. Restart Aplikasi
Setelah rebuild, restart aplikasi:

```bash
# Stop aplikasi yang sedang berjalan (Ctrl+C)
# Kemudian jalankan lagi
dotnet run --project HCML.Web
```

### 3. Cek Error di Browser
1. Buka browser dengan Developer Tools (F12)
2. Buka tab **Console** untuk melihat error JavaScript
3. Buka tab **Network** untuk melihat request yang gagal
4. Akses `http://localhost:5001/ReliabilityStatus`
5. Lihat error yang muncul

### 4. Cek Error di Log Aplikasi
Cek log aplikasi untuk melihat error detail. Error biasanya muncul di:
- Console output saat aplikasi dijalankan
- File log (jika menggunakan file logging)

### 5. Verifikasi Tabel di Database
Pastikan tabel sudah dibuat dengan benar:

```sql
-- Jalankan di Adminer
SELECT * FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME = 'ReliabilityData';
```

### 6. Verifikasi DbContext
Pastikan `AIMSDb.cs` sudah memiliki DbSet:

```csharp
public DbSet<ReliabilityData> ReliabilityDatas { get;set;}
```

### 7. Cek Error Runtime
Jika ada error saat runtime, kemungkinan:
- Entity `ReliabilityData` tidak ditemukan
- Repository `ReliabilityData` belum terdaftar
- Ada masalah dengan migration

### 8. Clear dan Rebuild
Jika masih error, coba clear build:

```bash
dotnet clean
dotnet build
```

## Common Issues

### Issue 1: "Table 'ReliabilityData' does not exist"
**Solusi**: Pastikan script SQL sudah dijalankan di Adminer

### Issue 2: "Object reference not set to an instance"
**Solusi**: Pastikan repository `ReliabilityData` sudah terdaftar di `IUnitOfWork`

### Issue 3: Compilation Error
**Solusi**: 
1. Pastikan semua file sudah disave
2. Rebuild aplikasi
3. Cek error di Output window

### Issue 4: 404 Not Found
**Solusi**: 
1. Pastikan route sudah benar
2. Cek apakah controller ada
3. Cek apakah view file ada di folder `Views/ReliabilityStatus/`

### Issue 5: 500 Internal Server Error
**Solusi**: 
1. Cek log aplikasi untuk detail error
2. Pastikan database connection string benar
3. Pastikan semua dependency sudah terinstall

## Testing Manual

1. Test endpoint langsung:
   ```
   GET http://localhost:5001/ReliabilityStatus/Index
   ```

2. Test API endpoint:
   ```
   POST http://localhost:5001/ReliabilityStatus/GetReliabilitySummary
   ```

3. Cek apakah view bisa di-render:
   - Akses URL di browser
   - Lihat source code HTML yang di-generate

## Jika Masih Error

Jika setelah semua langkah di atas masih error, kirimkan:
1. Error message dari browser console
2. Error message dari log aplikasi
3. Screenshot error yang muncul
4. Stack trace (jika ada)

