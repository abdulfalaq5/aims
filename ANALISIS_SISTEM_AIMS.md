# Analisis Sistem AIMS (Asset Integrity Management System) untuk HCML

## 📋 Ringkasan Sistem

**AIMS (Asset Integrity Management System)** adalah sistem manajemen integritas aset untuk industri minyak dan gas yang dikembangkan untuk **HCML**. Sistem ini menggunakan metodologi **RBI (Risk-Based Inspection)** untuk mengelola dan mengevaluasi risiko aset infrastruktur offshore.

## 🏗️ Arsitektur Sistem

### Teknologi yang Digunakan:
- **Backend**: .NET 6.0 (C#)
- **Database**: SQL Server dengan Entity Framework Core
- **Frontend**: ASP.NET Core MVC dengan Razor Pages
- **UI Framework**: AdminLTE, Bootstrap 3, jQuery
- **Scheduler**: Quartz.NET untuk background jobs
- **Real-time**: SignalR untuk notifikasi
- **Logging**: Serilog
- **Containerization**: Docker & Docker Compose
- **Build Tools**: Gulp untuk frontend assets

### Struktur Project:
```
HCML.sln (Solution utama)
├── HCML.Web (Web Application - Entry Point)
├── HCML.Data (Data Layer & Models)
├── HCML.Mechanical (Modul Mechanical Components)
├── HCML.Pipeline (Modul Pipeline Analysis)
├── HCML.Structure (Modul Structure/Platform Analysis)
├── HCML.Proto (Shared Utilities)
├── Aims.DataPersistence (Database Context & Migrations)
├── Aims.Services (Business Logic & Repositories)
├── Aims.DataMigrator (Database Migration Tool)
└── HCML.Test (Unit Tests)
```

## 🎯 Fungsi Utama Sistem

### 1. **Risk-Based Inspection (RBI) Calculator**
   - **Platform/Structure RBI**: Analisis risiko untuk platform offshore
   - **Pipeline RBI**: Analisis risiko untuk pipeline
   - **Mechanical Static RBI**: Analisis komponen mekanik statis
   - **Crane RBI**: Analisis risiko untuk crane
   
   Setiap modul menghitung:
   - **POF (Probability of Failure)**: Probabilitas kegagalan
   - **COF (Consequence of Failure)**: Konsekuensi kegagalan
   - **Risk Matrix**: Matriks risiko untuk prioritisasi

### 2. **Asset Integrity Management**
   - Registrasi aset (Equipment, Functional Location)
   - Tracking status integritas aset
   - Anomaly register (pencatatan anomali)
   - Inspection data management
   - Work pack generation

### 3. **Scheduled Jobs (Quartz)**
   - `ImportSapNotification`: Import notifikasi SAP dari FTP (cron: configurable)
   - `AnomaliesRegisterNotification`: Notifikasi anomali terdaftar
   - `ExportWorkPack`: Export work pack
   - `PipelineRunner`: Kalkulasi RBI Pipeline
   - `Runner`: Kalkulasi RBI Platform
   - `CraneRunner`: Kalkulasi RBI Crane
   - `GenerateWorkPack`: Generate work pack

### 4. **Integrasi Eksternal**
   - **SAP Integration**: Import work order status dari SAP via FTP
   - **FTP Server**: Upload/download file
   - **Email Notification**: Mengirim notifikasi via SMTP

### 5. **Reporting & Dashboard**
   - Risk summary dashboard
   - Asset integrity reports
   - Inspection reports
   - PDF generation dengan Rotativa

## 🚀 Cara Menjalankan Sistem

### Prerequisites:
1. **.NET SDK 6.0.428** (sesuai global.json)
2. **Visual Studio 2022** atau VS Code
3. **SQL Server** (local atau remote)
4. **SQL Server Database** dengan nama `aims` atau `aimsdb`
5. **Node.js & npm** (untuk frontend build)
6. **Docker** (opsional, untuk containerization)

### Langkah-langkah Setup:

#### **Opsi 1: Development dengan Visual Studio**

1. **Restore NuGet Packages**
   ```bash
   dotnet restore HCML.sln
   ```

2. **Setup Database Connection**
   - Edit `HCML.Web/appsettings.Development.json`
   - Update connection string:
   ```json
   "AIMSDBConnectionString": "Server=localhost;Database=aims;User Id=sa;Password=YourPassword;"
   ```

3. **Run Database Migrations**
   ```bash
   dotnet ef database update -p .\HCML.Data\HCML.Data.csproj -s .\HCML.Web\HCML.Web.csproj
   ```
   atau untuk AIMS database:
   ```bash
   dotnet ef database update -p .\Aims.DataPersistence\Aims.DataPersistence.csproj -s .\HCML.Web\HCML.Web.csproj
   ```

4. **Install Frontend Dependencies**
   ```bash
   cd HCML.Web
   npm install
   npm run gulp
   ```

5. **Run di Visual Studio**
   - Buka `HCML.sln` di Visual Studio 2022
   - Set `HCML.Web` sebagai startup project
   - Tekan F5 atau klik Debug

#### **Opsi 2: Development dengan Docker**

1. **Setup Database Connection di appsettings.json**
   ```json
   "AIMSDBConnectionString": "Server=host.docker.internal;Database=aimsdb;uid=sa;pwd=del123"
   ```

2. **Build & Run dengan Docker Compose**
   ```bash
   docker-compose up --build
   ```
   
   Aplikasi akan berjalan di `http://localhost:5001`

#### **Opsi 3: Production Build**

1. **Run build script** (Linux):
   ```bash
   ./build-script.sh
   ```

2. **Manual publish**:
   ```bash
   dotnet publish HCML.Web/HCML.Web.csproj -c Release -o ./publish
   ```

## ⚙️ Konfigurasi Penting

### 1. **Authentication Mode**
Di `appsettings.json`:
- `"Authentication": "Form"` - Form-based authentication
- `"Authentication": "Windows"` - Windows Authentication

### 2. **Quartz Scheduler (Cron Jobs)**
Edit di `appsettings.json` section `Quartz`:
```json
"Quartz": {
  "ImportSapNotification": "0 1 13 ? * FRI",  // Setiap Jumat jam 13:01
  "AnomaliesRegisterNotification": "0 0 2 1 * ?"  // Setiap tanggal 1 jam 02:00
}
```
Gunakan generator: https://www.freeformatter.com/cron-expression-generator-quartz.html

### 3. **FTP Configuration**
```json
"Ftp": {
  "Url": "ftp://ftp.hcml.co.id",
  "UserName": "your-username",
  "Password": "your-password",
  "DirectoryPath": "INBOUND",
  "ImportDirectoryPath": "OUTBOUND"
}
```

### 4. **Email Configuration**
```json
"Mail": {
  "UserName": "aims@hcml.co.id",
  "Password": "your-password",
  "Address": "aims@hcml.co.id",
  "SendTo": "recipient@email.com",
  "Smtp": "smtp.server.com",
  "Port": 465
}
```

## 🔧 Kemungkinan Adjustment yang Bisa Dilakukan

### 1. **Database & Connection**
✅ **Mudah dilakukan**:
- Update connection string di `appsettings.json`
- Menambah/mengubah entity models
- Menambah migration baru
- Adjust query timeout

### 2. **Scheduled Jobs**
✅ **Mudah dilakukan**:
- Ubah schedule cron expression di `appsettings.json`
- Tambah job baru dengan membuat class implement `IJob`
- Register job di `Program.cs`
- Disable/enable specific jobs

### 3. **Business Logic & Calculations**
✅ **Bisa dilakukan dengan hati-hati**:
- Modifikasi kalkulasi RBI di:
  - `Aims.Services/Services/RiskCalculator.cs`
  - `Aims.Services/Services/MechanicalStaticCalculator.cs`
  - `HCML.Mechanical/Calculator/`
  - `HCML.Pipeline/Calculator/`
  - `HCML.Structure/Calculators/`
- Tambah kriteria assessment baru
- Ubah risk matrix

### 4. **UI/UX**
✅ **Mudah dilakukan**:
- Update views di `HCML.Web/Views/`
- Tambah controller baru
- Modifikasi dashboard
- Update frontend assets (gulp build)

### 5. **Integration**
✅ **Bisa dilakukan**:
- Tambah integrasi dengan sistem eksternal
- Modifikasi FTP import/export logic
- Tambah API endpoint baru
- Integrasi dengan sistem lain via API

### 6. **Reporting**
✅ **Mudah dilakukan**:
- Tambah report baru di `HCML.Web/Controllers/ReportController.cs`
- Modifikasi template report
- Export format (Excel, PDF, CSV)

### 7. **Authentication & Authorization**
⚠️ **Perlu hati-hati**:
- Ubah authentication mode (Form/Windows)
- Tambah role/permission baru
- Custom authorization logic

### 8. **Performance Optimization**
✅ **Bisa dilakukan**:
- Optimasi query di repositories
- Tambah caching
- Optimasi background jobs
- Database indexing

## 📝 Catatan Penting

1. **Database Migrations**: Sistem menggunakan Entity Framework Core migrations. Pastikan backup database sebelum run migration.

2. **Environment**: 
   - Development: `appsettings.Development.json`
   - Production: `appsettings.json`

3. **Logging**: Logs tersimpan di `log/log.txt` dengan Serilog. Level logging bisa diatur di config.

4. **Health Checks**: Sistem punya health check endpoint di `/healthz` dan UI di `/health`

5. **SignalR Hub**: Real-time notifications via `/notificationhub`

6. **Port Default**: 
   - Development: 5001 (HTTP)
   - Production: sesuai konfigurasi server

## 🎯 Kesimpulan

Sistem AIMS adalah aplikasi enterprise yang kompleks untuk manajemen integritas aset di industri oil & gas. Sistem ini:

✅ **Stabil dan production-ready** dengan arsitektur yang baik
✅ **Modular** dengan separation of concerns yang jelas
✅ **Extensible** - mudah untuk ditambah fitur baru
✅ **Well-documented** dalam kode
✅ **Support containerization** dengan Docker

## 🛠️ Bantuan yang Bisa Saya Berikan

**Saya bisa membantu dengan adjustment seperti:**

### 1. **Setup & Konfigurasi** ✅
- Setup environment development/production
- Konfigurasi database connection
- Setup scheduled jobs (Quartz)
- Konfigurasi FTP, Email, dll

### 2. **Modifikasi Business Logic** ✅
- Update kalkulasi RBI (Risk-Based Inspection)
- Modifikasi risk matrix
- Tambah kriteria assessment baru
- Update calculation formulas

### 3. **Pengembangan Fitur Baru** ✅
- Tambah controller & views baru
- Tambah scheduled job baru
- Tambah report baru
- Tambah API endpoint

### 4. **Database & Data** ✅
- Buat migration baru
- Update entity models
- Optimasi query
- Data migration scripts

### 5. **UI/UX Improvements** ✅
- Update dashboard
- Modifikasi views
- Tambah frontend components
- Update styling

### 6. **Integration** ✅
- Integrasi dengan sistem eksternal
- Modifikasi FTP import/export
- Tambah webhook
- API integration

### 7. **Bug Fixes & Optimization** ✅
- Fix bugs yang ditemukan
- Optimasi performance
- Update dependencies
- Security improvements

### 8. **Documentation** ✅
- Update dokumentasi
- Tambah code comments
- Buat user manual

**Silakan beri tahu adjustment apa yang ingin dilakukan!** Saya siap membantu dengan:
- Analisis lebih detail bagian tertentu
- Implementasi perubahan
- Debugging issues
- Code review
- Best practices recommendations