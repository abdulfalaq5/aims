# Quick Start Guide - Testing HCML Risk Matrix Baru

## File-file yang Dibutuhkan

1. ✅ `Script_Testing_Data.sql` - SQL script untuk insert data testing
2. ✅ `PANDUAN_TESTING_MANUAL.md` - Panduan lengkap testing manual
3. ✅ `PERUBAHAN_RISK_MATRIX.md` - Dokumentasi perubahan Risk Matrix

## Langkah Cepat Testing

### 1. Persiapan Database (5 menit)

```sql
-- Jalankan script SQL
-- File: Script_Testing_Data.sql
-- Pastikan database name sesuai dengan environment Anda
```

**Expected Result**: 
- 3 Methodology baru terbuat (Platform, Pipeline, Crane)
- Data testing tersedia untuk RBI calculation

### 2. Testing Platform RBI (10 menit)

**URL**: `http://localhost:5001/Methodologies/Platform`
1. Create Platform Methodology baru
2. Verify Score Weights & Assessment Scores
3. Run RBI Calculation: `http://localhost:5001/RiskCalculator/Run`
4. Check Results: `http://localhost:5001/RiskCalculator/PostProcessing`
5. **Verify**: Risk Level = 1, 2, atau 3 (bukan Low/Medium/High)

### 3. Testing Pipeline RBI (10 menit)

**URL**: `http://localhost:5001/PipelineMethodologies`
1. Create Pipeline Methodology baru
2. Verify Inspection Intervals
3. Run RBI Calculation: `http://localhost:5001/RiskCalculator/RunPipeline`
4. Check Results: `http://localhost:5001/RiskCalculator/PipelinePostProcessing`
5. **Verify**: Risk Level = 1, 2, atau 3

### 4. Testing Crane RBI (10 menit)

**URL**: `http://localhost:5001/CraneMethodology`
1. Create Crane Methodology baru
2. Verify Methodology Scores
3. Run RBI Calculation: `http://localhost:5001/RiskCalculator/RunCrane`
4. Check Results: `http://localhost:5001/RiskCalculator/CranePostProcessing`
5. **Verify**: Risk Level = 1, 2, atau 3

### 5. Testing Mechanical Static RBI (5 menit)

**URL**: `http://localhost:5001/RiskCalculator/RunMechanical`
1. Run RBI Calculation
2. Check Results di Asset Register Mechanical
3. **Verify**: Risk Level = 1, 2, atau 3

## Quick Verification Checklist

### ✅ Risk Level Mapping (PENTING!)

Pastikan kombinasi berikut menghasilkan Risk Level yang benar:

| Test | LOF/POF | COF | Expected Risk Level |
|------|---------|-----|---------------------|
| 1 | 1 | E | **1** (Low/Green) |
| 2 | 5 | E | **1** (Low/Green) |
| 3 | 4 | D | **2** (Medium/Yellow) |
| 4 | 1 | C | **1** (Low/Green) |
| 5 | 4 | C | **3** (High/Red) |
| 6 | 1 | A | **3** (High/Red) |
| 7 | 5 | A | **3** (High/Red) |

### ✅ Display Format

- [ ] Risk Level ditampilkan sebagai angka: **1**, **2**, atau **3**
- [ ] Bukan sebagai text: Low, Medium, High
- [ ] Color coding sesuai (Green/Yellow/Red)

### ✅ Calculation Accuracy

- [ ] Semua calculation berjalan tanpa error
- [ ] Risk Level sesuai dengan Risk Matrix baru
- [ ] Inspection Interval sesuai dengan Risk Level

## Expected Results Summary

### Risk Level 1 (Low Risk - Green)
- **Action**: Manage through identified controls
- **Mapping**: E1-5, D1-3, C1, B1

### Risk Level 2 (Medium Risk - Yellow)
- **Action**: Demonstrate risk in ALARP
- **Mapping**: D4-5, C2-3, B2-3

### Risk Level 3 (High Risk - Red)
- **Action**: Reduce risks to ALARP through application of further controls
- **Mapping**: C4-5, B4-5, A1-5

## Troubleshooting Quick Fix

### Problem: Risk Level masih Low/Medium/High
**Solution**: 
1. Rebuild application
2. Clear browser cache (Ctrl+Shift+Delete)
3. Restart application server

### Problem: Calculation Error
**Solution**:
1. Cek application logs
2. Pastikan semua required data sudah ada
3. Cek database connection

### Problem: Data tidak tersimpan
**Solution**:
1. Cek user permissions (harus Admin/SuperAdmin)
2. Cek database constraints
3. Pastikan semua required fields terisi

## Testing Time Estimate

- **Database Setup**: 5 menit
- **Platform Testing**: 10 menit
- **Pipeline Testing**: 10 menit
- **Crane Testing**: 10 menit
- **Mechanical Testing**: 5 menit
- **Verification**: 10 menit

**Total**: ~50 menit untuk complete testing

## Next Steps After Testing

1. ✅ Document hasil testing
2. ✅ Report issues (jika ada)
3. ✅ Verify semua Risk Level sesuai expected
4. ✅ Update production jika semua test passed

---

*Quick Start Guide - Testing HCML Risk Matrix Baru*

