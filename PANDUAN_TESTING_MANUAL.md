# Panduan Testing Manual - HCML Risk Matrix Baru

## Tujuan Testing

Memverifikasi bahwa perubahan Risk Matrix baru berfungsi dengan benar di semua module:
1. Platform Methodology & RBI Calculation
2. Pipeline Methodology & RBI Calculation  
3. Crane Methodology & RBI Calculation
4. Mechanical Static RBI Calculation
5. RCM (jika tersedia)

## Prasyarat

1. ✅ Database sudah di-update dengan script `Script_Testing_Data.sql`
2. ✅ Application sudah di-build dan running di `http://localhost:5001`
3. ✅ User sudah login dengan role Admin/SuperAdmin (untuk create/edit methodology)
4. ✅ Browser sudah siap dengan developer tools untuk melihat error

---

## TEST CASE 1: Platform Methodology

### Step 1: Akses Platform Methodology
1. Buka browser dan akses: `http://localhost:5001/Methodologies/Platform`
2. **Expected**: Halaman menampilkan list Platform Methodology yang ada

### Step 2: Create New Platform Methodology
1. Klik tombol **"Create New"** atau akses langsung: `http://localhost:5001/Methodologies/Create`
2. Isi form:
   - **Methodology Name**: `HCML Risk Matrix Test Platform`
   - Klik **"Create"**
3. **Expected**: 
   - Methodology berhasil dibuat
   - Redirect ke halaman Platform Methodology list
   - Methodology baru muncul di list

### Step 3: Verify Score Weights & Assessment Scores
1. Klik **"Details"** pada methodology yang baru dibuat
2. **Expected**: 
   - Menampilkan Platform Score Weights untuk LOF categories
   - Menampilkan Platform Score Weights untuk COF categories
   - Menampilkan RBI Assessment Scores untuk LOF (Bin 1-5)
   - Menampilkan RBI Assessment Scores untuk COF (BinLetter A-E)

### Step 4: Edit Platform Methodology (Optional)
1. Klik **"Edit"** pada methodology
2. Ubah beberapa score weights atau assessment scores
3. Klik **"Save"**
4. **Expected**: Perubahan tersimpan dengan benar

---

## TEST CASE 2: Platform RBI Calculation (PostProcessing)

### Step 1: Run Platform RBI Calculation
1. Akses: `http://localhost:5001/RiskCalculator/Run`
2. Isi form:
   - **Year**: `2024`
   - **Platform Methodology**: Pilih methodology yang baru dibuat
   - **Oil Price**: `60`
   - **Gas Price**: `3`
   - **Fabrication Cost**: `1000000`
   - **Platforms**: Pilih minimal 1 platform (atau "All")
3. Klik **"Run"**
4. **Expected**: 
   - Redirect ke halaman PostProcessing
   - Job berjalan di background (cek notification jika ada)

### Step 2: Check PostProcessing Results
1. Akses: `http://localhost:5001/RiskCalculator/PostProcessing`
2. **Expected**: 
   - Menampilkan list RBI runs yang sudah dijalankan
   - Run terbaru muncul di list dengan status sesuai

### Step 3: View PostProcessing Detail
1. Klik pada salah satu run untuk melihat detail
2. **Expected**: 
   - Menampilkan detail assessment untuk setiap platform
   - **Risk Level** ditampilkan sebagai **1, 2, atau 3** (bukan Low/Medium/High)
   - **LOF Bin** ditampilkan (1-5)
   - **COF Bin Letter** ditampilkan (A-E)
   - **Risk Category** sesuai dengan Risk Matrix baru:
     - Risk Level 1 = Low Risk (Green)
     - Risk Level 2 = Medium Risk (Yellow)
     - Risk Level 3 = High Risk (Red)

### Step 4: Verify Risk Matrix Mapping
**Test Scenario untuk berbagai kombinasi LOF dan COF:**

| Test Case | LOF Bin | COF Bin | Expected Risk Level | Expected Color |
|-----------|---------|---------|---------------------|----------------|
| TC-1 | 1 | E | 1 (Low) | Green |
| TC-2 | 5 | E | 1 (Low) | Green |
| TC-3 | 4 | D | 2 (Medium) | Yellow |
| TC-4 | 5 | D | 2 (Medium) | Yellow |
| TC-5 | 1 | C | 1 (Low) | Green |
| TC-6 | 2 | C | 2 (Medium) | Yellow |
| TC-7 | 3 | C | 2 (Medium) | Yellow |
| TC-8 | 4 | C | 3 (High) | Red |
| TC-9 | 5 | C | 3 (High) | Red |
| TC-10 | 1 | B | 1 (Low) | Green |
| TC-11 | 2 | B | 2 (Medium) | Yellow |
| TC-12 | 3 | B | 2 (Medium) | Yellow |
| TC-13 | 4 | B | 3 (High) | Red |
| TC-14 | 5 | B | 3 (High) | Red |
| TC-15 | 1 | A | 3 (High) | Red |
| TC-16 | 5 | A | 3 (High) | Red |

**Cara Test**:
- Buat atau edit platform data dengan kombinasi LOF dan COF yang berbeda
- Run RBI calculation
- Verifikasi Risk Level sesuai dengan expected di tabel di atas

---

## TEST CASE 3: Pipeline Methodology

### Step 1: Akses Pipeline Methodology
1. Akses: `http://localhost:5001/PipelineMethodologies`
2. **Expected**: Halaman menampilkan list Pipeline Methodology

### Step 2: Create New Pipeline Methodology
1. Klik tombol **"Create New"**
2. **Expected**: 
   - Form create muncul
   - Inspection methods sudah ter-initialize dengan default values
   - Setiap inspection method memiliki intervals untuk Low, Medium, High risk

### Step 3: Verify Inspection Intervals
1. Setelah create, klik **"Details"** atau **"Edit"**
2. **Expected**: 
   - Menampilkan semua inspection methods
   - Setiap inspection method memiliki intervals:
     - Low Risk: 8 Years
     - Medium Risk: 6 Years
     - High Risk: 4 Years

### Step 4: Edit Inspection Intervals (Optional)
1. Edit beberapa intervals
2. Save
3. **Expected**: Perubahan tersimpan

---

## TEST CASE 4: Pipeline RBI Calculation (PipelinePostProcessing)

### Step 1: Run Pipeline RBI Calculation
1. Akses: `http://localhost:5001/RiskCalculator/RunPipeline`
2. Isi form:
   - **Methodology**: Pilih methodology yang baru dibuat
   - **Pipeline**: Pilih pipeline (atau biarkan kosong untuk semua)
3. Klik **"Run"**
4. **Expected**: 
   - Redirect ke PipelinePostProcessing
   - Job berjalan di background

### Step 2: Check PipelinePostProcessing Results
1. Akses: `http://localhost:5001/RiskCalculator/PipelinePostProcessing`
2. **Expected**: 
   - Menampilkan list Pipeline RBI runs
   - Run terbaru muncul di list

### Step 3: View PipelinePostProcessing Detail
1. Klik pada salah satu run untuk melihat detail
2. **Expected**: 
   - Menampilkan detail untuk setiap pipeline section
   - **Risk Level** ditampilkan sebagai **1, 2, atau 3**
   - **POF Score** (1-5) ditampilkan
   - **COF Score** (A-E) ditampilkan
   - **Maximum Risk Ranking** sesuai dengan Risk Matrix baru
   - **Inspection Interval** sesuai dengan Maximum Risk

### Step 4: Verify Risk Matrix Mapping untuk Pipeline
**Test dengan berbagai kombinasi POF dan COF:**
- POF 1 dengan COF E → Risk Level 1
- POF 5 dengan COF E → Risk Level 1
- POF 4 dengan COF D → Risk Level 2
- POF 1 dengan COF C → Risk Level 1
- POF 4 dengan COF C → Risk Level 3
- POF 1 dengan COF A → Risk Level 3
- POF 5 dengan COF A → Risk Level 3

---

## TEST CASE 5: Crane Methodology

### Step 1: Akses Crane Methodology
1. Akses: `http://localhost:5001/CraneMethodology`
2. **Expected**: Halaman menampilkan list Crane Methodology

### Step 2: Create New Crane Methodology
1. Klik tombol **"Create New"**
2. Isi form:
   - **Name**: `HCML Crane Risk Matrix Test`
   - **Score Weights**: Isi dengan nilai default (misal: 10 untuk semua)
3. Klik **"Create"**
4. **Expected**: Methodology berhasil dibuat

### Step 3: Verify Crane Methodology Scores
1. Klik **"Details"** pada methodology yang baru dibuat
2. **Expected**: 
   - Menampilkan score weights untuk semua LOF categories
   - Menampilkan Crane Methodology Scores untuk LOF (Bin 1-5)
   - Menampilkan Crane Methodology Scores untuk COF (BinLetter A-E)

---

## TEST CASE 6: Crane RBI Calculation (CranePostProcessing)

### Step 1: Run Crane RBI Calculation
1. Akses: `http://localhost:5001/RiskCalculator/RunCrane`
2. Isi form:
   - **Crane Methodology**: Pilih methodology yang baru dibuat
3. Klik **"Run"**
4. **Expected**: 
   - Redirect ke CranePostProcessing
   - Job berjalan di background

### Step 2: Check CranePostProcessing Results
1. Akses: `http://localhost:5001/RiskCalculator/CranePostProcessing`
2. **Expected**: 
   - Menampilkan list Crane RBI runs
   - Run terbaru muncul di list

### Step 3: View CranePostProcessing Detail
1. Klik pada salah satu run untuk melihat detail
2. **Expected**: 
   - Menampilkan detail untuk setiap crane
   - **Risk Level** ditampilkan sebagai **1, 2, atau 3**
   - **LOF Bin** (1-5) ditampilkan
   - **COF Bin Letter** (A-E) ditampilkan
   - Risk Level sesuai dengan Risk Matrix baru

---

## TEST CASE 7: Mechanical Static RBI Calculation (RunMechanical)

### Step 1: Run Mechanical Static RBI Calculation
1. Akses: `http://localhost:5001/RiskCalculator/RunMechanical`
2. Pilih **Component** (atau "All" untuk semua)
3. Klik **"Run"**
4. **Expected**: 
   - Redirect ke Asset Register Mechanical
   - Job berjalan di background

### Step 2: Verify Mechanical Static Results
1. Akses halaman Mechanical Static Asset Register
2. **Expected**: 
   - Menampilkan list mechanical components dengan risk results
   - **Risk Level** ditampilkan sebagai **1, 2, atau 3**
   - **POF Rating** ditampilkan
   - **COF Rating** ditampilkan
   - **Risk Ranking** sesuai dengan Risk Matrix baru

---

## TEST CASE 8: RCM (Reliability Centered Maintenance)

### Step 1: Akses RCM View
1. Akses: `http://localhost:5001/Methodologies/RCM`
2. **Expected**: 
   - Halaman RCM muncul (jika sudah diimplementasi)
   - Atau halaman kosong jika belum diimplementasi

### Step 2: Update RCM View (Jika diperlukan)
- Jika view masih kosong, bisa ditambahkan informasi tentang RCM methodology
- **Expected**: View menampilkan informasi yang relevan

---

## CHECKLIST VERIFICATION

Gunakan checklist berikut untuk memastikan semua fitur berfungsi:

### Platform RBI
- [ ] Platform Methodology bisa dibuat
- [ ] Score Weights ter-initialize dengan benar
- [ ] Assessment Scores ter-initialize dengan benar
- [ ] RBI Calculation berjalan tanpa error
- [ ] Risk Level ditampilkan sebagai 1, 2, atau 3
- [ ] Risk Level mapping sesuai dengan Risk Matrix baru
- [ ] Inspection Interval sesuai dengan Risk Level

### Pipeline RBI
- [ ] Pipeline Methodology bisa dibuat
- [ ] Inspection Intervals ter-initialize dengan benar
- [ ] RBI Calculation berjalan tanpa error
- [ ] Risk Level ditampilkan sebagai 1, 2, atau 3
- [ ] Risk Level mapping sesuai dengan Risk Matrix baru
- [ ] Inspection Interval sesuai dengan Maximum Risk

### Crane RBI
- [ ] Crane Methodology bisa dibuat
- [ ] Methodology Scores ter-initialize dengan benar
- [ ] RBI Calculation berjalan tanpa error
- [ ] Risk Level ditampilkan sebagai 1, 2, atau 3
- [ ] Risk Level mapping sesuai dengan Risk Matrix baru

### Mechanical Static RBI
- [ ] RBI Calculation berjalan tanpa error
- [ ] Risk Level ditampilkan sebagai 1, 2, atau 3
- [ ] Risk Level mapping sesuai dengan Risk Matrix baru

---

## EXPECTED RESULTS SUMMARY

### Risk Level Mapping (Harus Sesuai)

| Likelihood | Severity 1 | Severity 2 | Severity 3 | Severity 4 | Severity 5 |
|------------|------------|------------|------------|------------|------------|
| **E (Remote)** | **1** | **1** | **1** | **1** | **1** |
| **D (Unlikely)** | **1** | **1** | **1** | **2** | **2** |
| **C (Possible)** | **1** | **2** | **2** | **3** | **3** |
| **B (Probable)** | **1** | **2** | **2** | **3** | **3** |
| **A (Frequent)** | **3** | **3** | **3** | **3** | **3** |

### Risk Level Display
- **Risk Level 1** = Low Risk (Green) - "Manage through identified controls"
- **Risk Level 2** = Medium Risk (Yellow) - "Demonstrate risk in ALARP"
- **Risk Level 3** = High Risk (Red) - "Reduce risks to ALARP through application of further controls"

### Error Handling
- Tidak ada error di console browser
- Tidak ada error di application logs
- Semua calculation berjalan dengan benar
- Data tersimpan dengan benar di database

---

## TROUBLESHOOTING

### Jika Risk Level masih menampilkan Low/Medium/High:
1. Pastikan semua file Risk Matrix sudah di-update
2. Rebuild application
3. Clear browser cache
4. Restart application

### Jika Calculation Error:
1. Cek application logs
2. Cek database connection
3. Pastikan semua required data sudah ada
4. Cek browser console untuk JavaScript errors

### Jika Data tidak tersimpan:
1. Cek database permissions
2. Cek foreign key constraints
3. Pastikan semua required fields terisi

---

## REPORTING

Setelah testing selesai, buat laporan yang mencakup:
1. ✅ Test cases yang berhasil
2. ❌ Test cases yang gagal (dengan error message)
3. 📝 Catatan khusus atau issue yang ditemukan
4. 🔄 Rekomendasi perbaikan (jika ada)

---

*Dokumen ini dibuat untuk memandu testing manual perubahan Risk Matrix baru.*

