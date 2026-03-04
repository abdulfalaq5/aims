-- =============================================
-- SCRIPT TESTING DATA UNTUK HCML RISK MATRIX BARU
-- =============================================
-- Script ini digunakan untuk insert data testing
-- untuk memverifikasi perubahan Risk Matrix baru
-- Compatible dengan Adminer (tanpa GO statement)
-- 
-- CATATAN PENTING:
-- 1. Kolom Bin tidak boleh NULL, jadi untuk COF kita gunakan Bin = 0
-- 2. Untuk Platform, Pipeline, dan Crane data - gunakan data yang sudah ada
--    atau uncomment alternatif jika perlu insert data baru
-- 3. Jika menggunakan MySQL, ganti GETDATE() dengan NOW()
-- =============================================

-- =============================================
-- 1. PLATFORM METHODOLOGY TESTING DATA
-- =============================================

-- Insert Platform Methodology baru untuk testing
-- Note: Untuk SQL Server gunakan GETDATE(), untuk MySQL gunakan NOW()
INSERT INTO Platform_Methodologies (MethodologyName, CreatedOn, CreatedBy)
VALUES ('HCML Risk Matrix Test Methodology', GETDATE(), 'TestUser');

-- Insert RBIAssesmentScores untuk LOF (Likelihood of Failure)
-- Menggunakan ID dari insert sebelumnya (ambil ID terakhir)
INSERT INTO Platform_RBIAssesmentScores (Description, Bin, BinLetter, Upper, Lower, AssesmentType, PlatformMethodologyID)
SELECT 
    'Highly Robust' AS Description, 1 AS Bin, NULL AS BinLetter, 50 AS Upper, 0 AS Lower, 'LOF' AS AssesmentType, PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Risk Matrix Test Methodology'
UNION ALL
SELECT 'Robust', 2, NULL, 100, 50, 'LOF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Risk Matrix Test Methodology'
UNION ALL
SELECT 'Moderately Robust', 3, NULL, 150, 100, 'LOF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Risk Matrix Test Methodology'
UNION ALL
SELECT 'Minimally Robust', 4, NULL, 200, 150, 'LOF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Risk Matrix Test Methodology'
UNION ALL
SELECT 'Non Robust', 5, NULL, 999, 200, 'LOF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Risk Matrix Test Methodology';

-- Insert RBIAssesmentScores untuk COF (Consequence of Failure)
-- Note: Kolom Bin tidak boleh NULL, jadi kita gunakan 0 untuk COF (karena COF menggunakan BinLetter, bukan Bin)
INSERT INTO Platform_RBIAssesmentScores (Description, Bin, BinLetter, Upper, Lower, AssesmentType, PlatformMethodologyID)
SELECT 
    'Slight Effect' AS Description, 0 AS Bin, 'E' AS BinLetter, NULL AS Upper, NULL AS Lower, 'COF' AS AssesmentType, PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Risk Matrix Test Methodology'
UNION ALL
SELECT 'Minor Effect', 0, 'D', NULL, NULL, 'COF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Risk Matrix Test Methodology'
UNION ALL
SELECT 'Moderate Effect', 0, 'C', NULL, NULL, 'COF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Risk Matrix Test Methodology'
UNION ALL
SELECT 'Major Effect', 0, 'B', NULL, NULL, 'COF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Risk Matrix Test Methodology'
UNION ALL
SELECT 'Massive Effect', 0, 'A', NULL, NULL, 'COF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Risk Matrix Test Methodology';

-- =============================================
-- 2. PIPELINE METHODOLOGY TESTING DATA
-- =============================================

-- Insert Pipeline Methodology baru untuk testing
-- Note: Untuk SQL Server gunakan GETDATE(), untuk MySQL gunakan NOW()
INSERT INTO Pipeline_Methodologies (MethodologyName, CreatedOn, CreatedBy)
VALUES ('HCML Pipeline Risk Matrix Test', GETDATE(), 'TestUser');

-- Insert Pipeline Methodology Inspections
-- Inspection Method 1: CIPS/DCVG
INSERT INTO Pipeline_MethodologyInspections (PipelineMethodologyId, InspectionMethod, InspectionScope)
SELECT ID, 'CIPS/DCVG (Onshore)', 'I-1'
FROM Pipeline_Methodologies 
WHERE MethodologyName = 'HCML Pipeline Risk Matrix Test';

-- Insert Inspection Intervals untuk Method 1
INSERT INTO Pipeline_MethodologyInspectionIntervals (PipelineMethodologyInspectionId, MaximumRisk, Interval, TimeUnit)
SELECT 
    ID, 'Low', 8, 'Years'
FROM Pipeline_MethodologyInspections 
WHERE InspectionMethod = 'CIPS/DCVG (Onshore)' 
    AND PipelineMethodologyId IN (SELECT ID FROM Pipeline_Methodologies WHERE MethodologyName = 'HCML Pipeline Risk Matrix Test')
UNION ALL
SELECT ID, 'Medium', 4, 'Years'
FROM Pipeline_MethodologyInspections 
WHERE InspectionMethod = 'CIPS/DCVG (Onshore)' 
    AND PipelineMethodologyId IN (SELECT ID FROM Pipeline_Methodologies WHERE MethodologyName = 'HCML Pipeline Risk Matrix Test')
UNION ALL
SELECT ID, 'High', 2, 'Years'
FROM Pipeline_MethodologyInspections 
WHERE InspectionMethod = 'CIPS/DCVG (Onshore)' 
    AND PipelineMethodologyId IN (SELECT ID FROM Pipeline_Methodologies WHERE MethodologyName = 'HCML Pipeline Risk Matrix Test');

-- Inspection Method 2: UT Thickness
INSERT INTO Pipeline_MethodologyInspections (PipelineMethodologyId, InspectionMethod, InspectionScope)
SELECT ID, 'UT Thickness (Riser & Onshore)', 'I-2'
FROM Pipeline_Methodologies 
WHERE MethodologyName = 'HCML Pipeline Risk Matrix Test';

-- Insert Inspection Intervals untuk Method 2
INSERT INTO Pipeline_MethodologyInspectionIntervals (PipelineMethodologyInspectionId, MaximumRisk, Interval, TimeUnit)
SELECT 
    ID, 'Low', 4, 'Years'
FROM Pipeline_MethodologyInspections 
WHERE InspectionMethod = 'UT Thickness (Riser & Onshore)' 
    AND PipelineMethodologyId IN (SELECT ID FROM Pipeline_Methodologies WHERE MethodologyName = 'HCML Pipeline Risk Matrix Test')
UNION ALL
SELECT ID, 'Medium', 2, 'Years'
FROM Pipeline_MethodologyInspections 
WHERE InspectionMethod = 'UT Thickness (Riser & Onshore)' 
    AND PipelineMethodologyId IN (SELECT ID FROM Pipeline_Methodologies WHERE MethodologyName = 'HCML Pipeline Risk Matrix Test')
UNION ALL
SELECT ID, 'High', 1, 'Years'
FROM Pipeline_MethodologyInspections 
WHERE InspectionMethod = 'UT Thickness (Riser & Onshore)' 
    AND PipelineMethodologyId IN (SELECT ID FROM Pipeline_Methodologies WHERE MethodologyName = 'HCML Pipeline Risk Matrix Test');

-- =============================================
-- 3. CRANE METHODOLOGY TESTING DATA
-- =============================================

-- Insert Crane Methodology baru untuk testing
-- Note: Untuk SQL Server gunakan GETDATE(), untuk MySQL gunakan NOW()
INSERT INTO Crane_Methodologies (Name, SafeWorkingLoad, DynamicCoeficient, EnvironmentalData, 
    FatiqueDamage, WallThickness, CriticalComponent, SeismicZone, TypeOfInstallation, 
    HazardousInventory, CreatedOn, CreatedBy)
VALUES ('HCML Crane Risk Matrix Test', 10, 10, 10, 10, 10, 10, 10, 10, 10, GETDATE(), 'TestUser');

-- Insert Crane Methodology Scores untuk LOF
INSERT INTO Crane_MethodologyScores (CraneMethodologyID, AssesmentType, Bin, BinLetter, Description, Lower, Upper)
SELECT 
    ID, 'LOF', 1, NULL, 'Highly Robust', 0, 50
FROM Crane_Methodologies 
WHERE Name = 'HCML Crane Risk Matrix Test'
UNION ALL
SELECT ID, 'LOF', 2, NULL, 'Robust', 50, 100
FROM Crane_Methodologies 
WHERE Name = 'HCML Crane Risk Matrix Test'
UNION ALL
SELECT ID, 'LOF', 3, NULL, 'Moderately Robust', 100, 150
FROM Crane_Methodologies 
WHERE Name = 'HCML Crane Risk Matrix Test'
UNION ALL
SELECT ID, 'LOF', 4, NULL, 'Minimally Robust', 150, 200
FROM Crane_Methodologies 
WHERE Name = 'HCML Crane Risk Matrix Test'
UNION ALL
SELECT ID, 'LOF', 5, NULL, 'Non Robust', 200, 999
FROM Crane_Methodologies 
WHERE Name = 'HCML Crane Risk Matrix Test';

-- Insert Crane Methodology Scores untuk COF
-- Note: Kolom Bin tidak boleh NULL, jadi kita gunakan 0 untuk COF (karena COF menggunakan BinLetter, bukan Bin)
INSERT INTO Crane_MethodologyScores (CraneMethodologyID, AssesmentType, Bin, BinLetter, Description, Lower, Upper)
SELECT 
    ID, 'COF', 0, 'E', 'Slight Effect', NULL, NULL
FROM Crane_Methodologies 
WHERE Name = 'HCML Crane Risk Matrix Test'
UNION ALL
SELECT ID, 'COF', 0, 'D', 'Minor Effect', NULL, NULL
FROM Crane_Methodologies 
WHERE Name = 'HCML Crane Risk Matrix Test'
UNION ALL
SELECT ID, 'COF', 0, 'C', 'Moderate Effect', NULL, NULL
FROM Crane_Methodologies 
WHERE Name = 'HCML Crane Risk Matrix Test'
UNION ALL
SELECT ID, 'COF', 0, 'B', 'Major Effect', NULL, NULL
FROM Crane_Methodologies 
WHERE Name = 'HCML Crane Risk Matrix Test'
UNION ALL
SELECT ID, 'COF', 0, 'A', 'Massive Effect', NULL, NULL
FROM Crane_Methodologies 
WHERE Name = 'HCML Crane Risk Matrix Test';

-- =============================================
-- 4. PLATFORM DATA UNTUK TESTING RBI CALCULATION
-- =============================================

-- Pastikan ada Platform data untuk testing
-- Note: PlatformId adalah identity column, jadi tidak perlu insert ID secara eksplisit
-- Jika perlu insert dengan ID tertentu, gunakan SET IDENTITY_INSERT ON terlebih dahulu
-- Atau gunakan data platform yang sudah ada di database

-- Alternatif 1: Gunakan platform yang sudah ada (disarankan)
-- Cek apakah ada platform yang bisa digunakan untuk testing
-- SELECT TOP 1 PlatformId, Name FROM Platforms;

-- Alternatif 2: Insert tanpa ID (akan auto-increment)
-- INSERT INTO Platforms (Name, YearBuild, PlatformFunction, NoOfLegs, 
--     BracingCombination, GroutedPiles, NumOfPeopleOnBoardDescription, 
--     BusinessReputationImpact, EnvironmentalImpact, ScourDepth)
-- SELECT 'Test Platform for Risk Matrix', 2010, 'Production', 4, 
--     'X-Brace', 1, 'Minor injury (RWC)', 'Considerable Impact', 
--     'Minor Effect', 5.0
-- WHERE NOT EXISTS (SELECT 1 FROM Platforms WHERE Name = 'Test Platform for Risk Matrix');

-- Alternatif 3: Jika benar-benar perlu ID 9999, aktifkan IDENTITY_INSERT
-- SET IDENTITY_INSERT Platforms ON;
-- INSERT INTO Platforms (PlatformId, Name, YearBuild, PlatformFunction, NoOfLegs, 
--     BracingCombination, GroutedPiles, NumOfPeopleOnBoardDescription, 
--     BusinessReputationImpact, EnvironmentalImpact, ScourDepth)
-- SELECT 9999, 'Test Platform for Risk Matrix', 2010, 'Production', 4, 
--     'X-Brace', 1, 'Minor injury (RWC)', 'Considerable Impact', 
--     'Minor Effect', 5.0
-- WHERE NOT EXISTS (SELECT 1 FROM Platforms WHERE PlatformId = 9999);
-- SET IDENTITY_INSERT Platforms OFF;

-- =============================================
-- 5. PIPELINE DATA UNTUK TESTING RBI CALCULATION
-- =============================================

-- Pastikan ada Pipeline data untuk testing
-- Note: PipelineId adalah identity column
-- Gunakan pipeline yang sudah ada atau insert tanpa ID

-- Alternatif 1: Gunakan pipeline yang sudah ada
-- SELECT TOP 1 PipelineId, PipelineName FROM Pipelines;

-- Alternatif 2: Insert tanpa ID (akan auto-increment)
-- INSERT INTO Pipelines (PipelineName, YearBuild)
-- SELECT 'Test Pipeline for Risk Matrix', 2010
-- WHERE NOT EXISTS (SELECT 1 FROM Pipelines WHERE PipelineName = 'Test Pipeline for Risk Matrix');

-- Alternatif 3: Jika benar-benar perlu ID 9999
-- SET IDENTITY_INSERT Pipelines ON;
-- INSERT INTO Pipelines (PipelineId, PipelineName, YearBuild)
-- SELECT 9999, 'Test Pipeline for Risk Matrix', 2010
-- WHERE NOT EXISTS (SELECT 1 FROM Pipelines WHERE PipelineId = 9999);
-- SET IDENTITY_INSERT Pipelines OFF;

-- =============================================
-- 6. CRANE DATA UNTUK TESTING RBI CALCULATION
-- =============================================

-- Pastikan ada Crane data untuk testing
-- Note: ID adalah identity column
-- Gunakan crane yang sudah ada atau insert tanpa ID

-- Alternatif 1: Gunakan crane yang sudah ada
-- SELECT TOP 1 ID, CraneCapacity FROM Cranes;

-- Alternatif 2: Insert tanpa ID (akan auto-increment)
-- INSERT INTO Cranes (CraneCapacity, MaxOffboard, EnvironmentalData, 
--     CalculatedFatiqueDamage, PeakGroundAccelaration, TypeOfInstallation, 
--     HazardousInventory, UseAsPersonalTransfer, Price, EnvironmentDesc, ReputationDesc)
-- SELECT 'Small', 2.5, 'Design data available', 25.0, 0.15, 
--     'Fixed', 0, 0, 50000, 'Minor Effect', 'Limited Impact'
-- WHERE NOT EXISTS (SELECT 1 FROM Cranes WHERE CraneCapacity = 'Small' AND MaxOffboard = 2.5);

-- Alternatif 3: Jika benar-benar perlu ID 9999
-- SET IDENTITY_INSERT Cranes ON;
-- INSERT INTO Cranes (ID, CraneCapacity, MaxOffboard, EnvironmentalData, 
--     CalculatedFatiqueDamage, PeakGroundAccelaration, TypeOfInstallation, 
--     HazardousInventory, UseAsPersonalTransfer, Price, EnvironmentDesc, ReputationDesc)
-- SELECT 9999, 'Small', 2.5, 'Design data available', 25.0, 0.15, 
--     'Fixed', 0, 0, 50000, 'Minor Effect', 'Limited Impact'
-- WHERE NOT EXISTS (SELECT 1 FROM Cranes WHERE ID = 9999);
-- SET IDENTITY_INSERT Cranes OFF;

-- =============================================
-- VERIFICATION QUERIES (Jalankan secara terpisah di Adminer)
-- =============================================

-- Verifikasi Platform Methodology
SELECT 'Platform Methodology' AS Type, PlatformMethodologyID, MethodologyName 
FROM Platform_Methodologies 
WHERE MethodologyName LIKE '%Test%';

-- Verifikasi Platform Assessment Scores
SELECT 'Platform Assessment Scores' AS Type, PlatformMethodologyID, AssesmentType, Bin, BinLetter, Description
FROM Platform_RBIAssesmentScores 
WHERE PlatformMethodologyID IN (
    SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName LIKE '%Test%'
)
ORDER BY PlatformMethodologyID, AssesmentType, Bin, BinLetter;

-- Verifikasi Pipeline Methodology
SELECT 'Pipeline Methodology' AS Type, ID, MethodologyName 
FROM Pipeline_Methodologies 
WHERE MethodologyName LIKE '%Test%';

-- Verifikasi Pipeline Inspections
SELECT 'Pipeline Inspections' AS Type, pmi.ID, pmi.InspectionMethod, pmi.InspectionScope,
    COUNT(pmii.ID) AS IntervalCount
FROM Pipeline_MethodologyInspections pmi
LEFT JOIN Pipeline_MethodologyInspectionIntervals pmii ON pmi.ID = pmii.PipelineMethodologyInspectionId
WHERE pmi.PipelineMethodologyId IN (
    SELECT ID FROM Pipeline_Methodologies WHERE MethodologyName LIKE '%Test%'
)
GROUP BY pmi.ID, pmi.InspectionMethod, pmi.InspectionScope;

-- Verifikasi Crane Methodology
SELECT 'Crane Methodology' AS Type, ID, Name 
FROM Crane_Methodologies 
WHERE Name LIKE '%Test%';

-- Verifikasi Crane Methodology Scores
SELECT 'Crane Methodology Scores' AS Type, CraneMethodologyID, AssesmentType, Bin, BinLetter, Description
FROM Crane_MethodologyScores 
WHERE CraneMethodologyID IN (
    SELECT ID FROM Crane_Methodologies WHERE Name LIKE '%Test%'
)
ORDER BY CraneMethodologyID, AssesmentType, Bin, BinLetter;

-- Verifikasi Risk Matrix Mapping (Expected Values)
-- Query ini menunjukkan mapping yang seharusnya digunakan
SELECT 'Expected Risk Matrix Mapping' AS Test,
    r.COF AS Likelihood,
    r.POF AS Severity,
    CASE 
        WHEN r.Value = '1' THEN 'Low Risk (Green)'
        WHEN r.Value = '2' THEN 'Medium Risk (Yellow)'
        WHEN r.Value = '3' THEN 'High Risk (Red)'
        ELSE r.Value
    END AS RiskLevel
FROM (
    SELECT 'E' AS COF, 1 AS POF, '1' AS Value UNION ALL
    SELECT 'E', 2, '1' UNION ALL SELECT 'E', 3, '1' UNION ALL SELECT 'E', 4, '1' UNION ALL SELECT 'E', 5, '1' UNION ALL
    SELECT 'D', 1, '1' UNION ALL SELECT 'D', 2, '1' UNION ALL SELECT 'D', 3, '1' UNION ALL SELECT 'D', 4, '2' UNION ALL SELECT 'D', 5, '2' UNION ALL
    SELECT 'C', 1, '1' UNION ALL SELECT 'C', 2, '2' UNION ALL SELECT 'C', 3, '2' UNION ALL SELECT 'C', 4, '3' UNION ALL SELECT 'C', 5, '3' UNION ALL
    SELECT 'B', 1, '1' UNION ALL SELECT 'B', 2, '2' UNION ALL SELECT 'B', 3, '2' UNION ALL SELECT 'B', 4, '3' UNION ALL SELECT 'B', 5, '3' UNION ALL
    SELECT 'A', 1, '3' UNION ALL SELECT 'A', 2, '3' UNION ALL SELECT 'A', 3, '3' UNION ALL SELECT 'A', 4, '3' UNION ALL SELECT 'A', 5, '3'
) AS r
ORDER BY r.COF, r.POF;

