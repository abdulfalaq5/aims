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


## setp by step dari awal untuk dev
Step 1: Siapkan File CSV
Pastikan nama file disesuaikan dengan pola (pattern) yang dikenali oleh sistem, yaitu berawalan HM02 atau PM02. Contoh yang valid: 

HM02-20250101-DEV.csv
.

Step 2: Upload File ke FTP
Jika merujuk pada 

appsettings.Development.json
 yang saat ini ada di perangkat Anda, kredensial FTP-nya adalah:

Host/URL: ftp://194.238.23.50
Username: ftpusername (Ganti jika pakai milik production)
Password: ftppassword (Ganti jika pakai milik production)
Folder Tujuan: OUTBOUND
Anda bisa menggunakan aplikasi seperti FileZilla untuk mengupload file 

HM02-20250101-DEV.csv
 tersebut agar masuk ke dalam folder /OUTBOUND di server FTP.

Step 3: Proses Sync Data
Secara bawaan, aplikasi AIMS menggunakan Scheduler (Quartz) sebagai cron system di dalam aplikasi. Berdasarkan appsettings.json, nilai cron 

ImportSapNotification
 diset:

json
"Quartz": {
  "ImportSapNotification": "0 1 13 ? * MON"
}
Artinya: Scheduler secara diam-diam akan memproses file dari FTP ini secara rutin setiap hari Senin pada jam 13:01.

Namun, jika Anda baru saja meng-upload data ke FTP dan ingin agar datanya langsung diproses hari ini juga (Trigger Sync Manual FTP), Anda hanya perlu melakukan pemanggilan endpoint yang ditujukan khusus untuk proses FTP tersebut menggunakan curl:

bash
curl -X POST "http://localhost:5000/WorkPack/ImportSapNotificationAsync" \
  -H "Content-Type: application/x-www-form-urlencoded" \
  -d "readAllFiles=true"

jika pathsnya ada di lokal sistem bisa seperti ini:
curl -X POST "http://localhost:5000/WorkPack/ImportSapNotificationSimulate?filePath=/app/test-data/HM02-20250101-DEV.csv"


curl -X POST "http://localhost:5000/WorkPack/ImportSapNotificationSimulate?filePath=/var/www/hcml-dotnet/test-data/HM02-20250101-DEV.csv"
Penjelasan Parameter:

Endpoint ini (/WorkPack/ImportSapNotificationAsync) adalah trigger asli untuk proses baca FTP.
Jika readAllFiles=true, maka sistem akan sedot seluruh file (HM02/PM02) yang ada di folder OUTBOUND FTP saat ini.
Ringkasan Proses yang Berjalan Saat Anda Jalankan Perintah / Cron Tadi:

AIMS mendeteksi permintaan sync.
AIMS mencoba login ke ftp://103.169.73.226 dengan akun FTP yang ada.
Mencari file HM / PM di folder OUTBOUND.
Mendownload dan memparsing CSV.
Memasukkan rekaman di tabel SyncOperation.
Melakukan Update/Insert ke tabel SapNotifications yang berujung langsung ter-update di menu tabel /ReliabilityStatus.

