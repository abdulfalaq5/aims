# Perubahan Risk Matrix sesuai HCML Risk Matrix Baru

## Ringkasan Perubahan

Risk Matrix telah diupdate sesuai dengan gambar HCML Risk Matrix yang baru. Perubahan utama adalah mapping Risk Level dari Low/Medium/High menjadi Risk Level 1-3.

## Mapping Baru

### Struktur Matrix
- **Severity (Baris)**: 1-5 (dari Slight sampai Multiple Fatalities)
- **Likelihood (Kolom)**: A-E 
  - A = Frequent
  - B = Probable  
  - C = Possible
  - D = Unlikely
  - E = Remote
- **Risk Level**: 1, 2, atau 3
  - Risk Level 1 = Low Risk (Green) - Manage through identified controls
  - Risk Level 2 = Medium Risk (Yellow) - Demonstrate risk in ALARP
  - Risk Level 3 = High Risk (Red) - Reduce risks to ALARP through application of further controls

### Mapping Risk Level

| Likelihood | Severity 1 | Severity 2 | Severity 3 | Severity 4 | Severity 5 |
|------------|------------|------------|------------|------------|------------|
| **E (Remote)** | 1 | 1 | 1 | 1 | 1 |
| **D (Unlikely)** | 1 | 1 | 1 | 2 | 2 |
| **C (Possible)** | 1 | 2 | 2 | 3 | 3 |
| **B (Probable)** | 1 | 2 | 2 | 3 | 3 |
| **A (Frequent)** | 3 | 3 | 3 | 3 | 3 |

## File yang Diubah

### 1. `HCML.Structure/Models/RiskMatrix.cs`
- **Digunakan untuk**: Platform RBI Calculation
- **Perubahan**: 
  - Risk array diupdate dengan mapping baru
  - GetMatrix method diupdate untuk handle Risk Level 1-3

### 2. `HCML.Pipeline/ViewModels/PipelineMatrix.cs`
- **Digunakan untuk**: Pipeline RBI Calculation
- **Perubahan**:
  - Risk array diupdate dengan mapping baru menggunakan RiskRanking enum

### 3. `HCML.Structure/Models/CraneRiskMatrix.cs`
- **Digunakan untuk**: Crane RBI Calculation
- **Perubahan**:
  - Risk array diupdate dengan mapping baru
  - GetMatrix method diupdate untuk handle Risk Level 1-3

### 4. `HCML.Mechanical/Models/MechanicalMatrix.cs`
- **Digunakan untuk**: Mechanical Static RBI Calculation
- **Perubahan**:
  - Risk array diupdate dengan mapping baru menggunakan RiskRanking enum

## Detail Perubahan per File

### RiskMatrix.cs (Platform)
```csharp
// SEBELUM:
new Matrix("E",1,"L"),new Matrix("E",2,"L"),...
new Matrix("D",1,"L"),new Matrix("D",2,"L"),new Matrix("D",3,"L"),new Matrix("D",4,"M"),new Matrix("D",5,"M"),
new Matrix("C",1,"L"),new Matrix("C",2,"L"),new Matrix("C",3,"M"),new Matrix("C",4,"M"),new Matrix("C",5,"H"),
new Matrix("B",1,"M"),new Matrix("B",2,"M"),new Matrix("B",3,"M"),new Matrix("B",4,"H"),new Matrix("B",5,"H"),
new Matrix("A",1,"M"),new Matrix("A",2,"M"),new Matrix("A",3,"H"),new Matrix("A",4,"H"),new Matrix("A",5,"H"),

// SESUDAH:
new Matrix("E",1,"1"),new Matrix("E",2,"1"),new Matrix("E",3,"1"),new Matrix("E",4,"1"),new Matrix("E",5,"1"),
new Matrix("D",1,"1"),new Matrix("D",2,"1"),new Matrix("D",3,"1"),new Matrix("D",4,"2"),new Matrix("D",5,"2"),
new Matrix("C",1,"1"),new Matrix("C",2,"2"),new Matrix("C",3,"2"),new Matrix("C",4,"3"),new Matrix("C",5,"3"),
new Matrix("B",1,"1"),new Matrix("B",2,"2"),new Matrix("B",3,"2"),new Matrix("B",4,"3"),new Matrix("B",5,"3"),
new Matrix("A",1,"3"),new Matrix("A",2,"3"),new Matrix("A",3,"3"),new Matrix("A",4,"3"),new Matrix("A",5,"3"),
```

### PipelineMatrix.cs
```csharp
// SEBELUM:
new Matrix("C",1,RiskRanking.Low), new Matrix("C",2,RiskRanking.Low), new Matrix("C",3,RiskRanking.Medium),...
new Matrix("B",1,RiskRanking.Medium), new Matrix("B",2,RiskRanking.Medium),...
new Matrix("A",1,RiskRanking.Medium), new Matrix("A",2,RiskRanking.Medium),...

// SESUDAH:
new Matrix("C",1,RiskRanking.Low), new Matrix("C",2,RiskRanking.Medium), new Matrix("C",3,RiskRanking.Medium),...
new Matrix("B",1,RiskRanking.Low), new Matrix("B",2,RiskRanking.Medium),...
new Matrix("A",1,RiskRanking.High), new Matrix("A",2,RiskRanking.High),...
```

## Dampak Perubahan

### Perubahan Behavior
1. **Risk Level yang lebih konsisten**: Semua module sekarang menggunakan Risk Level 1-3 yang sama
2. **Mapping yang lebih ketat**: 
   - Frequent (A) dengan semua severity sekarang selalu Risk Level 3 (High)
   - Remote (E) dengan semua severity sekarang selalu Risk Level 1 (Low)
   - Mapping untuk Possible (C) dan Probable (B) lebih konsisten

### Module yang Terpengaruh
1. **Platform RBI**: Risk calculation akan menggunakan mapping baru
2. **Pipeline RBI**: Risk calculation akan menggunakan mapping baru
3. **Crane RBI**: Risk calculation akan menggunakan mapping baru
4. **Mechanical Static RBI**: Risk calculation akan menggunakan mapping baru

## Testing yang Disarankan

Setelah perubahan ini, disarankan untuk melakukan testing pada:
1. ✅ Platform RBI Calculation - verifikasi Risk Level sesuai mapping baru
2. ✅ Pipeline RBI Calculation - verifikasi Risk Level sesuai mapping baru
3. ✅ Crane RBI Calculation - verifikasi Risk Level sesuai mapping baru
4. ✅ Mechanical Static RBI Calculation - verifikasi Risk Level sesuai mapping baru
5. ✅ Risk Matrix Display - pastikan UI menampilkan Risk Level dengan benar

## Catatan Penting

1. **Backward Compatibility**: Perubahan ini akan mempengaruhi hasil perhitungan RBI yang sudah ada. Data historis mungkin perlu di-recalculate jika diperlukan.

2. **RiskRanking Enum**: PipelineMatrix dan MechanicalMatrix masih menggunakan RiskRanking enum (Low/Medium/High) yang akan di-mapping ke Risk Level 1-3 melalui IntValue property.

3. **Interval Calculation**: Interval calculation tidak berubah, masih menggunakan mapping yang sama seperti sebelumnya.

## Referensi

- HCML Risk Matrix gambar yang digunakan sebagai referensi
- File-file matrix yang diubah:
  - `HCML.Structure/Models/RiskMatrix.cs`
  - `HCML.Pipeline/ViewModels/PipelineMatrix.cs`
  - `HCML.Structure/Models/CraneRiskMatrix.cs`
  - `HCML.Mechanical/Models/MechanicalMatrix.cs`

---

*Dokumen ini dibuat untuk mendokumentasikan perubahan Risk Matrix sesuai dengan HCML Risk Matrix baru.*

