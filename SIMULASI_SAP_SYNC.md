# Simulasi Sync SAP Notification (tanpa FTP)

Agar data dari file CSV **`4. -20250101-DEV.csv`** tampil di **http://localhost:5001/ReliabilityStatus**, gunakan simulasi sync dari file lokal.

## Yang sudah diubah

1. **`ImportSapNotification.ImportFromLocalFileAsync(string localFilePath)`**  
   - Membaca CSV (delimiter `;`), parse ke `SapNotification`, insert ke `SyncOperation` + `SapNotifications`, lalu `AddOrUpdateAssetIntegrity`.

2. **Endpoint `POST /WorkPack/ImportSapNotificationSimulate`**  
   - Query: `filePath` = path absolut ke file CSV.

3. **Script `scripts/simulate-sap-sync.sh`**  
   - Memanggil endpoint di atas dengan path default ke `4. -20250101-DEV.csv`.

## Cara menjalankan simulasi

### 1. Pastikan app berjalan di http://localhost:5001

```bash
cd HCML.Web
dotnet run
```

### 2. Pilih salah satu

**A. Pakai script (path default ke CSV Anda):**

```bash
./scripts/simulate-sap-sync.sh
```

Dengan path lain:

```bash
./scripts/simulate-sap-sync.sh "/path/ke/4. -20250101-DEV.csv"
```

**B. Langsung pakai curl:**

```bash
curl -X POST "http://localhost:5001/WorkPack/ImportSapNotificationSimulate?filePath=/Users/falaqmsi/Documents/freelance/4.%20-20250101-DEV.csv"
```

(Spasi di nama file: gunakan `%20` di URL.)

**C. Dari browser / Postman:**

- Method: **POST**
- URL:  
  `http://localhost:5001/WorkPack/ImportSapNotificationSimulate?filePath=/Users/falaqmsi/Documents/freelance/4. -20250101-DEV.csv`  
  (encode spasi jika perlu)

### 3. Cek hasil

- Buka: **http://localhost:5001/ReliabilityStatus**
- Data diambil dari tabel **SapNotifications** (isi dari CSV yang di-import).

## Catatan

- Jika dapat **401**: login dulu di browser, lalu jalankan lagi (atau kirim cookie auth jika pakai curl).
- Format CSV harus sama dengan format FTP (delimiter `;`, header: NOTIF_NUMBER, FUNCTIONAL_LOCATION, ORDER_NUMBER, ORDER_TYPE, ORDER_SYS_STATUS, WORKPACK NO, MAIN_WORK_CTR, dll.).
- File `4. -20250101-DEV.csv` (baris 1–1242) kompatibel dengan model `SapNotification`.

