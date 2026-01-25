# Analisis Alur Kerja dan Rumus Module AIMS

Dokumen ini berisi analisis lengkap tentang proses dan alur kerja beserta rumus yang digunakan di berbagai module dalam sistem AIMS.

## Daftar Isi
1. [PipelineMethodologies](#pipelinemethodologies)
2. [Methodologies/Platform](#methodologiesplatform)
3. [CraneMethodology](#cranemethodology)
4. [Methodologies/RCM](#methodologiesrcm)
5. [RiskCalculator/PipelinePostProcessing](#riskcalculatorpipelinepostprocessing)
6. [RiskCalculator/PostProcessing](#riskcalculatorpostprocessing)
7. [RiskCalculator/CranePostProcessing](#riskcalculatorcranepostprocessing)
8. [RiskCalculator/RunMechanical](#riskcalculatorrunmechanical)

---

## PipelineMethodologies

### Alur Kerja
1. **Controller**: `PipelineMethodologiesController`
   - Route: `/PipelineMethodologies`
   - Actions: Index, Create, Edit, Delete, Details

2. **Repository**: `PipelineMethodologyRepository`
   - Mengelola data methodology pipeline
   - Mendapatkan inspections berdasarkan methodology ID

3. **Model**: `PipelineMethodology`
   - Menyimpan informasi methodology pipeline

### Rumus dan Perhitungan
- Methodology digunakan sebagai parameter untuk perhitungan RBI Pipeline
- Tidak ada rumus langsung di module ini, hanya CRUD operations
- Methodology digunakan di `PipelineRunner` untuk perhitungan RBI

---

## Methodologies/Platform

### Alur Kerja
1. **Controller**: `MethodologiesController`
   - Route: `/Methodologies/Platform`
   - Actions: Platform, DetailsPlatform, Create, Edit, Delete

2. **Repository**: `PlatformMethodologyRepository`
   - Mengelola methodology platform
   - Inisialisasi score weights dan assessment scores

3. **Model**: `PlatformMethodology`
   - Menyimpan methodology name
   - Relasi dengan `PlatformScoreWeight` dan `RBIAssesmentScore`

### Rumus dan Perhitungan

#### Platform Score Weights
- Setiap methodology memiliki score weights untuk berbagai kategori:
  - **LOF (Likelihood of Failure)**: Platform Characteristic, Present Condition, Loading Susceptibility
  - **COF (Consequence of Failure)**: People, Environmental, Asset, Business Reputation

#### Assessment Scores
- Mapping score ke bin letter (A-E untuk COF, 1-5 untuk LOF)
- Setiap score memiliki range (Lower, Upper) untuk menentukan kategori

#### Inisialisasi Scores
```csharp
_unitofwork.PlatformMethodologyRepository.InitScores(
    platformMethodology, 
    Scores.PlatformScoreWeigths,
    Scores.RbiAssesmentScores
);
```

---

## CraneMethodology

### Alur Kerja
1. **Controller**: `CraneMethodologyController`
   - Route: `/CraneMethodology`
   - Actions: Index, Details, Edit, Delete, Create

2. **Repository**: `CraneMethodologyRepository`
   - Mengelola methodology crane
   - Menyimpan score weights untuk berbagai kriteria

3. **Model**: `CraneMethodology`
   - Menyimpan nama methodology
   - Relasi dengan `CraneMethodologyScore`

### Rumus dan Perhitungan

#### Crane Methodology Score Weights
- **LOF Categories**:
  - Safe Working Load
  - Dynamic Coefficient
  - Environmental Data
  - Fatigue Damage
  - Wall Thickness
  - Critical Component
  - Seismic Zone
  - Type of Installation
  - Hazardous Inventory

- **COF Categories**:
  - People
  - Asset Production
  - Environment
  - Reputation

#### Score Calculation
Setiap kriteria memiliki score yang dikalikan dengan weight dari methodology:
```
Total Score = Σ (Criteria Score × Weight)
```

---

## Methodologies/RCM

### Alur Kerja
1. **Controller**: `MethodologiesController`
   - Route: `/Methodologies/RCM`
   - Action: `RCM()` - hanya return view

2. **Catatan**: Module ini masih dalam tahap development
   - Hanya menampilkan view tanpa logika perhitungan

---

## RiskCalculator/PipelinePostProcessing

### Alur Kerja
1. **Controller**: `RiskCalculatorController`
   - Route: `/RiskCalculator/PipelinePostProcessing`
   - Actions: PipelinePostProcessing, RunPipeline, PipelinePostProcessingDetail

2. **Runner**: `PipelineRunner` (Quartz Job)
   - Menjalankan perhitungan RBI Pipeline secara background
   - Memanggil `PipelineRbiRunRepository.Create()`

3. **Repository**: `PipelineRbiRunRepository`
   - Membuat run baru untuk pipeline RBI calculation
   - Menggunakan `PipelineInspectionCalculation` untuk menghitung interval inspeksi

### Rumus dan Perhitungan

#### Pipeline RBI Assessment
Pipeline RBI menggunakan 4 faktor utama untuk menghitung POF (Probability of Failure):

##### 1. Third Party Damage Factor
**Rumus**: Rata-rata dari beberapa score
```
Third Party Damage Factor = Average(
    WaterDepthAndCoverScore,
    ActivityLevelScore,
    DamageHistoryScore,
    PatrolScore,
    ExternalInspectionScore,
    DebrisScore
)
```

**Untuk OnShore**:
```
Third Party Damage Factor = Average(
    DepthOfCoverScore,
    ActivityLevelScore,
    AboveGroundFacilityScore,
    PatrolScore,
    RightOfWayConditionScore,
    PAwarenessProgramScore
)
```

**Untuk Riser**:
```
Third Party Damage Factor = ActivityLevelScore
```

##### 2. Corrosion Factor
**Rumus**: Rata-rata dari beberapa score
```
Corrosion Factor = Average(
    PipelineAgeScore,
    InternalCorrosionScore,
    CPSystemScore,
    RemainingLifeScore,
    DamageMechanismScore
)
```

**Pipeline Age Score**:
```
Age = InspectionYear - YearBuild
Score berdasarkan range:
- Age ≤ 4: Score 1
- 4 < Age ≤ 8: Score 2
- 8 < Age ≤ 12: Score 3
- 12 < Age ≤ 16: Score 4
- Age > 16: Score 5
```

**Internal Corrosion Score**:
```
InternalCorrosionScore = Average(
    ProductCorrosivityScore,
    InternalCorrosionPreventionScore
)
```

**Product Corrosivity Score**:
```
CorrosionRateInch per tahun:
- ≤ 0.025: Score 1
- 0.025 < rate ≤ 0.13: Score 3
- rate > 0.13: Score 5
```

**CP System Score**:
```
CPSystemScore = Average(
    CPSystemEffectivenessScore,
    CPSurveyStatusScore
)
```

**CPSystemEffectivenessScore** (berdasarkan min CP Potential):
```
- ≥ 900 && < 1000: Score 2
- ≥ 800 && < 900: Score 3
- ≥ 750 && < 800: Score 4
- < 750 || > 1100: Score 5
```

**Remaining Life Score**:
```
PredictionYear:
- > 12 && ≤ 16: Score 2
- > 8 && ≤ 12: Score 3
- > 4 && ≤ 8: Score 4
- ≤ 4: Score 5
```

**Damage Mechanism Score**:
Mengambil nilai maksimum dari berbagai mekanisme korosi:
- Atmospheric Corrosion
- Pitting Corrosion
- Galvanic Corrosion
- Erosion Corrosion
- CO2 Corrosion
- H2S Corrosion
- MIC
- SCC/SSC

Setiap mekanisme: `Score = Susceptibility × InspectionEffectiveness`

Kemudian mapping max score ke damage score:
```
- 1-2: Damage Score 1
- 3: Damage Score 2
- 4-6: Damage Score 3
- 8-9: Damage Score 4
- 10-15: Damage Score 5
```

##### 3. Design Factor
**Rumus**: Rata-rata dari beberapa score
```
Design Factor = Average(
    SafetyFactorScore,
    PipelineCrossingScore,
    SeismicScore,
    FreeSpanScore,
    StabilityScore,
    MarineGrowthScore
)
```

**Safety Factor Score**:
```
MOP (Margin of Overpressure):
- > 1.5 && ≤ 2: Score 2
- > 1.25 && ≤ 1.50: Score 3
- > 1 && ≤ 1.25: Score 4
- ≤ 1: Score 5
```

**Seismic Score**:
```
Seismic value:
- ≥ 0.10 && < 0.25: Score 2
- ≥ 0.25 && < 0.50: Score 3
- ≥ 0.50 && < 0.80: Score 4
- ≥ 0.80 && ≤ 1.20: Score 5
```

**Free Span Score**:
```
Max LengthSpan:
- > 1 && ≤ 1.05: Score 2
- > 1.05 && ≤ 1.1: Score 3
- > 1.1 && ≤ 1.2: Score 4
- > 1.2: Score 5
```

**Marine Growth Score**:
```
RatioMeasuredAllowable:
- < 1.0: Score 1
- ≥ 1 && < 1.25: Score 2
- ≥ 1.25 && < 1.5: Score 3
- ≥ 1.5 && < 2: Score 4
- ≥ 2: Score 5
```

##### 4. Operation Factor
**Rumus**: Rata-rata dari beberapa score
```
Operation Factor = Average(
    PressureCyclingScore,
    CleaningPiggingScore,
    LeakHistoryScore,
    HseManagementSystemScore
)
```

**Pressure Cycling Score**:
```
Cycling count:
- 0: Score 1
- < 10: Score 2
- ≥ 10 && < 50: Score 3
- ≥ 50 && < 100: Score 4
- ≥ 100: Score 5
```

**HSE Management System Score**:
```
HSE Score:
- < 200: Score 5
- ≥ 200 && < 400: Score 4
- ≥ 400 && < 600: Score 3
- ≥ 600 && < 800: Score 2
- ≥ 800: Score 1
```

#### Maximum POF Score
```
MaxPofScore = Max(
    ThirdPartyDamageFactor,
    CorrosionFactor,
    DesignFactor,
    OperationFactor
)
```

#### COF (Consequence of Failure)
COF ditentukan dari nilai minimum dari 4 kategori:
- People
- Asset/Production
- Environment
- Reputation

Setiap kategori memiliki mapping ke letter (A-E):
- A: Highest consequence
- B: High consequence
- C: Medium consequence
- D: Low consequence
- E: Lowest consequence

```
MaxCofScore = Min(
    PeopleScore,
    AssetProductionScore,
    EnvironmentScore,
    ReputationScore
)
```

#### Risk Level
```
Risk Level = Matrix.GetMatrix(MaxPofScore, MaxCofScore)
```

Risk matrix menentukan ranking berdasarkan kombinasi POF dan COF.

#### Inspection Interval
Interval inspeksi ditentukan berdasarkan:
- Maximum Risk Ranking
- Methodology Inspection Intervals

---

## RiskCalculator/PostProcessing

### Alur Kerja
1. **Controller**: `RiskCalculatorController`
   - Route: `/RiskCalculator/PostProcessing`
   - Actions: PostProcessing, PostProcessingDetail, Run

2. **Runner**: `Runner` (Quartz Job)
   - Menjalankan perhitungan RBI Platform secara background
   - Memanggil `AssesmentRunRepository.RunCalculator()`

3. **Service**: `RiskCalculator`
   - Melakukan perhitungan LOF dan COF untuk platform

### Rumus dan Perhitungan

#### Platform RBI Calculation

##### LOF (Likelihood of Failure) Calculation

**Total LOF Score**:
```
Total LOF = Characteristic Score + Condition Score + Loading Susceptibility Score
```

**1. Platform Characteristic Score**:
```
Characteristic = Σ (Criteria Score × Weight)
```

Kriteria yang termasuk:
- Platform Vintage
- Type of Platform
- Number of Legs
- Bracing Combination
- Pile Capacity
- Grouted Piles

**2. Platform Present Condition Score**:
```
Condition = Σ (Criteria Score × Weight)
```

Kriteria yang termasuk:
- Inspection History
- Mechanical Damage
- Corrosion
- Remaining Wall Thickness
- Marine Growth
- Scour
- Flooded Members

**3. Loading Susceptibility Score**:
```
Loading Susceptibility = Σ (Criteria Score × Weight)
```

Kriteria yang termasuk:
- Fatigue
- Seismic
- Wave in Deck
- Platform Load Changes

**LOF Bin Determination**:
```
LOF Bin = Methodology Score yang sesuai dengan range:
Total LOF >= Lower && Total LOF <= Upper
```

##### COF (Consequence of Failure) Calculation

**COF Categories**:
1. **People Score**: Berdasarkan `NumOfPeopleOnBoardDescription`
2. **Environmental Score**: Berdasarkan `EnvironmentalImpact`
3. **Asset/Production Score**: 
   ```
   ProductionLoss = TotalProductionLoss
   Score berdasarkan impact category
   ```
4. **Business Reputation Score**: Berdasarkan `BusinessReputationImpact`

**COF Bin Letter**:
```
COF Bin Letter = Min(PeopleScore, EnvironmentalScore, AssetScore, BusinessRepScore)
```

**COF Score Determination**:
```
COF Score = Methodology Score dengan:
BinLetter == MinCofScore && AssesmentType == COF
```

#### Risk Matrix
```
Risk Level = Matrix.GetMatrix(LOF Bin, COF Bin Letter)
```

#### Inspection Interval
```
Inspection Interval = Matrix.GetInterval(LOF Bin, COF Bin Letter)
```

Interval menentukan berapa tahun inspeksi berikutnya.

#### Inspection Details
Untuk setiap tahun dalam interval:
- Year 1 sampai (Interval-1): Inspection Level = "L1"
- Year Interval: Inspection Level = "L1,L2"

---

## RiskCalculator/CranePostProcessing

### Alur Kerja
1. **Controller**: `RiskCalculatorController`
   - Route: `/RiskCalculator/CranePostProcessing`
   - Actions: CranePostProcessing, RunCrane, CranePostProcessingDetail

2. **Runner**: `CraneRunner` (Quartz Job)
   - Menjalankan perhitungan RBI Crane secara background
   - Memanggil `CraneRbiRunRepository.RunCalculator()`

3. **Calculator**: `CraneCalculator`
   - Menggunakan `CraneLofCalculation` dan `CraneCofCalculation`

### Rumus dan Perhitungan

#### Crane RBI Calculation

##### LOF (Likelihood of Failure) Calculation

**Total LOF Score**:
```
Total LOF = TotalDesign + TotalCondition + TotalLoading
```

**1. Design Score (TotalDesign)**:
```
TotalDesign = SafeWorkingLoadScore + DynamicCoeficientScore + EnvironmentalDataScore
```

**Safe Working Load Score**:
```
SafeWorkingLoadScore = SafeWorkingLoad.Item2 × Methodology.SafeWorkingLoad
```

**Dynamic Coefficient Score**:
```
DynamicCoeficientScore = DynamicCoeficient.Item2 × Methodology.DynamicCoeficient

Dynamic Coefficient berdasarkan MaxOffboard:
- MaxOffboard == 0: Score 5 (No data)
- MaxOffboard == 2.0: Score 4
- 2.0 < MaxOffboard < 2.5: Score 3
- 2.5 ≤ MaxOffboard < 3.0: Score 2
- MaxOffboard ≥ 3.0: Score 1
```

**Environmental Data Score**:
```
EnvironmentalDataScore = EnvironmentalData.Item2 × Methodology.DynamicCoeficient
```

**2. Condition Score (TotalCondition)**:
```
TotalCondition = FatiqueDamageScore + WallThicknessScore + CriticalComponentScore
```

**Fatigue Damage Score**:
```
FatiqueDamageScore = FatiqueDamage.Item2 × Methodology.FatiqueDamage

Fatigue Damage berdasarkan CalculatedFatiqueDamage:
- < 20%: Score 1
- 20% - 40%: Score 2
- 40% - 60%: Score 3
- 60% - 80%: Score 4
- ≥ 80%: Score 5
```

**Wall Thickness Score**:
```
WallThicknessScore = WallThickness.Item2 × Methodology.WallThickness
```

**Critical Component Score**:
```
CriticalComponentScore = CriticalComponent.Item2 × Methodology.CriticalComponent
```

**3. Loading Score (TotalLoading)**:
```
TotalLoading = SeismicZoneScore + TypeOfInstallationScore + HazardousInventoryScore
```

**Seismic Zone Score**:
```
SeismicZoneScore = SeismicZone.Item2 × Methodology.SeismicZone

Seismic Zone berdasarkan PeakGroundAccelaration:
- < 0.03 g: Score 1
- 0.03 - 0.10 g: Score 2
- 0.11 - 0.25 g: Score 3
- 0.26 - 0.40 g: Score 4
- > 0.40 g: Score 5
```

**Type of Installation Score**:
```
TypeOfInstallationScore = TypeOfInstallation.Item2 × Methodology.TypeOfInstallation
```

**Hazardous Inventory Score**:
```
HazardousInventoryScore = HazardousInventory.Item2 × Methodology.HazardousInventory
```

**LOF Bin Determination**:
```
LOF Bin = Methodology Score yang sesuai dengan range:
Total LOF > Lower && Total LOF <= Upper
```

##### COF (Consequence of Failure) Calculation

**COF Categories**:

**1. People Score**:
```
Jika UseAsPersonalTransfer == true:
  Score = "A" (Massive Effect)
Jika UseAsPersonalTransfer == false:
  Score = "E" (Slight Effect)
```

**2. Asset Production Score**:
```
Berdasarkan Price:
- Price ≤ $10,000: Score "E" (Slight Damage)
- $10,000 < Price ≤ $100,000: Score "D" (Minor Damage)
- $100,000 < Price ≤ $500,000: Score "C" (Local Damage)
- $500,000 < Price ≤ $10,000,000: Score "B" (Major Damage)
- Price > $10,000,000: Score "A" (Massive Damage)
```

**3. Environment Score**:
```
Berdasarkan EnvironmentDesc dari lookup table
```

**4. Reputation Score**:
```
Berdasarkan ReputationDesc dari lookup table
```

**COF Bin Letter**:
```
COF Bin Letter = Min(PeopleScore, AssetProductionScore, EnvironmentScore, ReputationScore)
```

**COF Score Determination**:
```
COF Score = Methodology Score dengan:
BinLetter == CofScore && AssesmentType == COF
```

#### Risk Matrix
Risk matrix menentukan ranking berdasarkan kombinasi LOF Bin dan COF Bin Letter.

#### Inspection Interval
Interval inspeksi ditentukan berdasarkan risk ranking dari methodology.

---

## RiskCalculator/RunMechanical

### Alur Kerja
1. **Controller**: `RiskCalculatorController`
   - Route: `/RiskCalculator/RunMechanical`
   - Actions: RunMechanical

2. **Runner**: `MechanicalRunner` (Quartz Job)
   - Menjalankan perhitungan RBI Mechanical Static secara background
   - Menggunakan `MechanicalStaticCalculator` untuk setiap component

3. **Calculator**: `MechanicalStaticCalculator`
   - Menghitung POF dan COF untuk mechanical static components

### Rumus dan Perhitungan

#### Mechanical Static RBI Calculation

##### POF (Probability of Failure) Calculation

**Total POF RBI Date**:
```
TotalPofRbiDate = Max(
    InternalThinningPof,
    ExternalThinningPof,
    CrackingPof,
    MechanicalFatiguePof
)
```

**1. Internal Thinning POF**:
Menggunakan `InternalThinningPofCalculation`:
- Generic Failure Frequency (GFF) berdasarkan Component Category
- Measured CR (Corrosion Rate) calculation
- Inspection effectiveness
- Age factor

**Measured CR**:
```
MeasuredCR = (FurnishedThickness - MeasuredThickness) / 
              ((LastInspectionDate - StartDate).TotalDays / 365) × 1000
```

**2. External Thinning POF**:
Menggunakan `ExternalThinningPofCalculation`:
- Painting Calculated CR
- Insulation Calculated CR
- Governing Thinning Mechanism

**Painting Calculated CR**:
```
Berdasarkan PaintingCondition dan ClimateFactor
```

**Insulation Calculated CR**:
```
Berdasarkan InsulationCondition dan ClimateFactor
```

**3. Cracking POF**:
Menggunakan `CrackingPofCalculation`:
- Susceptibility factor
- Inspection effectiveness
- Age factor

**4. Mechanical Fatigue POF**:
Menggunakan `MechanicalFatiguePofCalculation`:
- Pipe Support Quality
- Fatigue life calculation

**Probability Rating RBI Date**:
```
Berdasarkan TotalPofRbiDate dan lookup table
```

##### COF (Consequence of Failure) Calculation

**Total COF**:
```
TotalCof = TotalHseCof + EnvironmentCof + EconomicCof
```

**1. HSE COF**:
Menggunakan `CalculateCof`:
- Flammability score berdasarkan FluidCategory
- Toxicity score berdasarkan FluidCategory
- Population Density Factor

**Population Density Factor**:
```
PopulationDensityFactor = (4 / 2) × (8 / 24)
```

**2. Environment COF**:
```
EnvironmentCof berdasarkan:
- Environment Release Quantity Score
- Environment Potential

Environment Release Quantity Score berdasarkan SelectedMass:
- < 44 lbs: Score 1
- < 440 lbs: Score 2
- < 22,000 lbs: Score 3
- < 220,000 lbs: Score 4
- ≥ 220,000 lbs: Score 5
```

**Selected Mass**:
```
SelectedMass = InventoryMass atau VolumeofEquipment × Density
```

**Inventory Mass**:
```
InventoryMass = (51.76 + 3.2) × (MolecularWeight × 1)
```

**Volume of Equipment**:
```
VolumeofEquipment = π × (Diameter/2)² / 12 × Length
```

**3. Economic COF**:
```
EconomicCof = (DaysToRepair × DailyProductionLost) + RepairCost
```

**Consequence Rating**:
```
Rating berdasarkan TotalCof dan lookup table
```

##### Risk Calculation

**Risk RBI Date**:
```
RiskRbiDate = TotalCof × TotalPofRbiDate
```

**Risk Category RBI Date**:
```
RiskCategoryRbiDate = ProbabilityRatingRbiDate + ConsequenceRating
```

**Risk Ranking RBI Date**:
```
RiskRankingRbiDate = Matrix.GetMatrix(ProbabilityRatingRbiDate, ConsequenceRating)
```

**Risk Plan Date**:
```
RiskPlanDate = TotalCof × TotalPofPlanDate
```

**Risk Plan Date with Inspection**:
```
RiskPlanDateWithInspection = TotalCof × MinInspEffectiveRecommendation.TotalPofPlanDate
```

#### Minimum Inspection Effective Recommendation
Menggunakan `RecommendationPofCalculation`:
- Menentukan inspection interval yang efektif
- Menghitung POF setelah inspection

---

## Kesimpulan

### Ringkasan Alur Kerja

1. **Methodology Setup**:
   - PipelineMethodologies, PlatformMethodologies, CraneMethodologies
   - Menyimpan score weights dan assessment score mappings

2. **RBI Calculation**:
   - Pipeline: 4 faktor POF (Third Party, Corrosion, Design, Operation)
   - Platform: 3 kategori LOF (Characteristic, Condition, Loading)
   - Crane: 3 kategori LOF (Design, Condition, Loading)
   - Mechanical: 4 damage mechanism (Internal Thinning, External Thinning, Cracking, Fatigue)

3. **Risk Assessment**:
   - Semua menggunakan Risk Matrix (POF/LOF × COF)
   - Menentukan Risk Ranking dan Inspection Interval

4. **Post Processing**:
   - Menyimpan hasil perhitungan
   - Menampilkan hasil untuk review dan analisis

### Catatan Penting untuk Perubahan Rumus

1. **Pipeline**:
   - Perhatikan faktor-faktor yang digunakan untuk setiap PipelineType (OffShore, OnShore, Riser)
   - Pastikan semua score calculation konsisten dengan methodology

2. **Platform**:
   - Perhatikan weight dari setiap kriteria di PlatformScoreWeight
   - Pastikan LOF dan COF calculation sesuai dengan methodology

3. **Crane**:
   - Perhatikan weight dari setiap kriteria di CraneMethodologyScore
   - Pastikan calculation untuk Design, Condition, dan Loading sesuai

4. **Mechanical**:
   - Perhatikan Generic Failure Frequency (GFF) untuk setiap Component Category
   - Pastikan calculation untuk setiap damage mechanism sesuai

### File-file Penting untuk Referensi

- **Pipeline**: `HCML.Pipeline/ViewModels/PipelinePofCriteriaCalculation.cs`, `PipelineCofCriteriaCalculation.cs`
- **Platform**: `Aims.Services/Services/RiskCalculator.cs`
- **Crane**: `HCML.Structure/Calculators/CraneLofCriteria.cs`, `CraneCofCriteria.cs`
- **Mechanical**: `Aims.Services/Services/MechanicalStaticCalculator.cs`

---

*Dokumen ini dibuat untuk membantu memahami alur kerja dan rumus yang digunakan sebelum melakukan perubahan rumus terbaru.*

