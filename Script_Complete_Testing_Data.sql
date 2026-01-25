-- =============================================
-- SCRIPT DATA TESTING LENGKAP UNTUK ASSESSMENT RESULT
-- =============================================
-- Script ini membuat data testing lengkap untuk endpoint /assesment/result
-- Compatible dengan Adminer (tanpa GO statement)
-- 
-- CATATAN:
-- 1. Script ini akan membuat data baru atau menggunakan data yang sudah ada
-- 2. Untuk SQL Server gunakan GETDATE(), untuk MySQL gunakan NOW()
-- 3. Pastikan ada Platform dengan PlatformId = 1 (atau ubah sesuai kebutuhan)
-- =============================================

-- =============================================
-- 1. CEK DAN BUAT PLATFORM (jika belum ada)
-- =============================================
-- Gunakan Platform yang sudah ada atau buat baru
-- Pastikan PlatformId = 1 ada di database
-- Jika belum ada, uncomment query di bawah:

/*
INSERT INTO Platforms (Name, YearBuild, PlatformFunction, NoOfLegs, BracingCombination, GroutedPiles, 
    NumOfPeopleOnBoardDescription, BusinessReputationImpact, EnvironmentalImpact, ScourDepth, AreaId)
SELECT 'Test Platform Complete', 2010, 'Production', 4, 'X-Brace', 1, 
    'Minor injury (RWC)', 'Considerable Impact', 'Minor Effect', 5.0, 
    (SELECT TOP 1 AreaId FROM Areas ORDER BY AreaId)
WHERE NOT EXISTS (SELECT 1 FROM Platforms WHERE PlatformId = 1);
*/

-- =============================================
-- 2. CEK DAN BUAT PLATFORM METHODOLOGY (jika belum ada)
-- =============================================
INSERT INTO Platform_Methodologies (MethodologyName, CreatedOn, CreatedBy)
SELECT 'HCML Complete Test Methodology', GETDATE(), 'TestUser'
WHERE NOT EXISTS (SELECT 1 FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology');

-- =============================================
-- 3. INSERT RBIAssesmentScores untuk LOF
-- =============================================
INSERT INTO Platform_RBIAssesmentScores (Description, Bin, BinLetter, Upper, Lower, AssesmentType, PlatformMethodologyID)
SELECT 'Highly Robust', 1, NULL, 50, 0, 'LOF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentScores 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND Bin = 1 AND AssesmentType = 'LOF'
)
UNION ALL
SELECT 'Robust', 2, NULL, 100, 50, 'LOF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentScores 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND Bin = 2 AND AssesmentType = 'LOF'
)
UNION ALL
SELECT 'Moderately Robust', 3, NULL, 150, 100, 'LOF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentScores 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND Bin = 3 AND AssesmentType = 'LOF'
)
UNION ALL
SELECT 'Minimally Robust', 4, NULL, 200, 150, 'LOF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentScores 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND Bin = 4 AND AssesmentType = 'LOF'
)
UNION ALL
SELECT 'Non Robust', 5, NULL, 999, 200, 'LOF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentScores 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND Bin = 5 AND AssesmentType = 'LOF'
);

-- =============================================
-- 4. INSERT RBIAssesmentScores untuk COF
-- =============================================
INSERT INTO Platform_RBIAssesmentScores (Description, Bin, BinLetter, Upper, Lower, AssesmentType, PlatformMethodologyID)
SELECT 'Slight Effect', 0, 'E', NULL, NULL, 'COF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentScores 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND BinLetter = 'E' AND AssesmentType = 'COF'
)
UNION ALL
SELECT 'Minor Effect', 0, 'D', NULL, NULL, 'COF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentScores 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND BinLetter = 'D' AND AssesmentType = 'COF'
)
UNION ALL
SELECT 'Moderate Effect', 0, 'C', NULL, NULL, 'COF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentScores 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND BinLetter = 'C' AND AssesmentType = 'COF'
)
UNION ALL
SELECT 'Major Effect', 0, 'B', NULL, NULL, 'COF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentScores 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND BinLetter = 'B' AND AssesmentType = 'COF'
)
UNION ALL
SELECT 'Massive Effect', 0, 'A', NULL, NULL, 'COF', PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentScores 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND BinLetter = 'A' AND AssesmentType = 'COF'
);

-- =============================================
-- 5. INSERT Platform Score Weights
-- =============================================
INSERT INTO Platform_ScoreWeights (Category, CategoryType, CategoryWeight, PlatformMethodologyID)
SELECT 'Platform Vintage', 'LOF', 2.50, PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_ScoreWeights 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND Category = 'Platform Vintage' AND CategoryType = 'LOF'
)
UNION ALL
SELECT 'Type of Platform', 'LOF', 2.50, PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_ScoreWeights 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND Category = 'Type of Platform' AND CategoryType = 'LOF'
)
UNION ALL
SELECT 'Inspection History', 'LOF', 1.50, PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_ScoreWeights 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND Category = 'Inspection History' AND CategoryType = 'LOF'
)
UNION ALL
SELECT 'Fatigue', 'LOF', 1.50, PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_ScoreWeights 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND Category = 'Fatigue' AND CategoryType = 'LOF'
)
UNION ALL
SELECT 'People', 'COF', 1.00, PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_ScoreWeights 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND Category = 'People' AND CategoryType = 'COF'
)
UNION ALL
SELECT 'Environmental', 'COF', 1.00, PlatformMethodologyID
FROM Platform_Methodologies 
WHERE MethodologyName = 'HCML Complete Test Methodology'
AND NOT EXISTS (
    SELECT 1 FROM Platform_ScoreWeights 
    WHERE PlatformMethodologyID = (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology')
    AND Category = 'Environmental' AND CategoryType = 'COF'
);

-- =============================================
-- 6. INSERT AssessmentRun
-- =============================================
INSERT INTO Platform_RBIAssesmentRuns (Title, PlatformMethodologyID, OilPrice, GasPrice, FabricationCost, Status, CreatedOn, CreatedBy)
SELECT 'Complete Test Assessment Run', 
    (SELECT PlatformMethodologyID FROM Platform_Methodologies WHERE MethodologyName = 'HCML Complete Test Methodology'),
    60.00, 3.50, 1000000.00, 'Completed', GETDATE(), 'TestUser'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentRuns 
    WHERE Title = 'Complete Test Assessment Run'
);

-- =============================================
-- 7. INSERT AssessmentData
-- =============================================
-- Pastikan PlatformId = 1 ada di database
INSERT INTO Platform_RBIAssesments (AssesmentRunID, PlatformId, RiskLevel, InspectionInterval, 
    LofCategory, CofCategory, LofBin, CofBin, LastInspectionYear, LastInspectionLevel,
    L1, L2, L3, L4, DesignScore, ConditionScore, LoadingScore, Year, CreatedOn, CreatedBy)
SELECT 
    (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run'),
    (SELECT TOP 1 PlatformId FROM Platforms ORDER BY PlatformId),
    'Medium', '5 Years', 'Moderately Robust', 'Moderate Effect', 3, 'C', 
    YEAR(GETDATE()) - 2, 'L2', 1, 1, 0, 0,
    75.00, 50.00, 25.00, YEAR(GETDATE()), GETDATE(), 'TestUser'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesments 
    WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
    AND PlatformId = (SELECT TOP 1 PlatformId FROM Platforms ORDER BY PlatformId)
);

-- =============================================
-- 8. INSERT AssesmentDataDetail untuk LOF - Platform Characteristic
-- =============================================
INSERT INTO Platform_RBIAssesmentDetails (AssesmentDataID, Criteria, Score, ScoreLetter, Weight, AssesmentType)
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Platform Vintage', 15.00, NULL, 2.50, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Platform Vintage'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Type of Platform', 12.00, NULL, 2.50, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Type of Platform'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Number of Legs', 10.00, NULL, 2.00, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Number of Legs'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Bracing Combination', 8.00, NULL, 2.00, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Bracing Combination'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Pile Capacity', 10.00, NULL, 2.00, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Pile Capacity'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Grouted Piles', 10.00, NULL, 1.50, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Grouted Piles'
);

-- =============================================
-- 9. INSERT AssesmentDataDetail untuk LOF - Platform Present Condition
-- =============================================
INSERT INTO Platform_RBIAssesmentDetails (AssesmentDataID, Criteria, Score, ScoreLetter, Weight, AssesmentType)
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Inspection History', 8.00, NULL, 1.50, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Inspection History'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Mechanical Damage', 5.00, NULL, 1.00, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Mechanical Damage'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Corrosion', 6.00, NULL, 1.00, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Corrosion'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Remaining Wall Thickness', 7.00, NULL, 1.00, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Remaining Wall Thickness'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Marine Growth', 4.00, NULL, 0.50, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Marine Growth'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Scour', 5.00, NULL, 0.50, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Scour'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Flooded Members', 3.00, NULL, 0.50, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Flooded Members'
);

-- =============================================
-- 10. INSERT AssesmentDataDetail untuk LOF - Loading Susceptibility
-- =============================================
INSERT INTO Platform_RBIAssesmentDetails (AssesmentDataID, Criteria, Score, ScoreLetter, Weight, AssesmentType)
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Fatigue', 8.00, NULL, 1.50, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Fatigue'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Seismic', 5.00, NULL, 1.00, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Seismic'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Wave in Deck', 4.00, NULL, 1.00, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Wave in Deck'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Platform Load Changes', 8.00, NULL, 1.00, 'LOF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Platform Load Changes'
);

-- =============================================
-- 11. INSERT AssesmentDataDetail untuk COF
-- =============================================
INSERT INTO Platform_RBIAssesmentDetails (AssesmentDataID, Criteria, Score, ScoreLetter, Weight, AssesmentType)
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'People', 0, 'C', 1.00, 'COF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'People' AND AssesmentType = 'COF'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Environmental', 0, 'C', 1.00, 'COF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Environmental' AND AssesmentType = 'COF'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Asset', 0, 'D', 1.00, 'COF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Asset' AND AssesmentType = 'COF'
)
UNION ALL
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    'Business Reputation', 0, 'C', 1.00, 'COF'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Criteria = 'Business Reputation' AND AssesmentType = 'COF'
);

-- =============================================
-- 12. INSERT InspectionData (untuk GetPresentCondition)
-- =============================================
-- Note: Tabel sebenarnya adalah Platform_InspectionDatas (dengan 's' di akhir)
-- Kolom NumOfCrack tidak boleh NULL, jadi harus diisi dengan 0
INSERT INTO Platform_InspectionDatas (PlatformId, InspectionYear, InspectionLevel, 
    NumOfFloodedMembers, NumOfMechanicalDamage, NumOfCrack, IsActive)
SELECT 
    (SELECT TOP 1 PlatformId FROM Platforms ORDER BY PlatformId),
    YEAR(GETDATE()) - 2, 'L2', 0, 0, 0, 1
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_InspectionDatas 
    WHERE PlatformId = (SELECT TOP 1 PlatformId FROM Platforms ORDER BY PlatformId)
    AND InspectionYear = YEAR(GETDATE()) - 2
);

-- =============================================
-- 13. INSERT InspectionDataInspectionDetail
-- =============================================
-- Note: Tidak ada tabel terpisah untuk InspectionDataInspectionDetail
-- Data inspection detail sudah ada di Platform_RBIAssesmentInspectionDetails
-- atau mungkin tidak diperlukan karena InspectionData sudah memiliki kolom yang diperlukan

-- =============================================
-- 14. INSERT AssesmentDataInspectionDetail
-- =============================================
INSERT INTO Platform_RBIAssesmentInspectionDetails (AssesmentDataID, Year, Inspected, InspectionLevel)
SELECT 
    (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
     WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
     ORDER BY AssesmentDataID DESC),
    YEAR(GETDATE()) - 2, 1, 'L2'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_RBIAssesmentInspectionDetails 
    WHERE AssesmentDataID = (SELECT TOP 1 AssesmentDataID FROM Platform_RBIAssesments 
                             WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
                             ORDER BY AssesmentDataID DESC)
    AND Year = YEAR(GETDATE()) - 2
);

-- =============================================
-- 15. INSERT PileCapacityAnalysis (untuk GetCharacteristic)
-- =============================================
-- Note: Tabel sebenarnya adalah Platform_PileCapacityAnalyses (dengan 'es' di akhir)
-- SafetyFactor adalah calculated property, bukan kolom database
-- Kolom yang benar: Leg, PilePenetration, DesignCapacity, TotalImposedLoad, PlatformId
INSERT INTO Platform_PileCapacityAnalyses (PlatformId, Leg, PilePenetration, DesignCapacity, TotalImposedLoad)
SELECT 
    (SELECT TOP 1 PlatformId FROM Platforms ORDER BY PlatformId),
    'Leg1', 100.0, 5000.0, 2000.0
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_PileCapacityAnalyses 
    WHERE PlatformId = (SELECT TOP 1 PlatformId FROM Platforms ORDER BY PlatformId)
    AND Leg = 'Leg1'
);

-- =============================================
-- 16. INSERT FatiqueLifeAnalysis (untuk GetLoadingSusceptibilityCriteria)
-- =============================================
INSERT INTO Platform_FatiqueLifeAnalysis (PlatformId, ActualYears, TargetYears, JointID, Member, MemberType, Location)
SELECT 
    (SELECT TOP 1 PlatformId FROM Platforms ORDER BY PlatformId),
    15.0, 20.0, 'J001', 'Member1', 'Brace', 'Location1'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_FatiqueLifeAnalysis 
    WHERE PlatformId = (SELECT TOP 1 PlatformId FROM Platforms ORDER BY PlatformId)
);

-- =============================================
-- 17. INSERT SeismicData (untuk GetLoadingSusceptibilityCriteria)
-- =============================================
-- Note: Tabel sebenarnya adalah Platform_SeismicDatas (dengan 's' di akhir)
-- Kolom yang benar adalah PGA (bukan PeakGroundAcceleration) dan Condition
INSERT INTO Platform_SeismicDatas (PlatformId, PGA, Condition)
SELECT 
    (SELECT TOP 1 PlatformId FROM Platforms ORDER BY PlatformId),
    0.15, 'Design'
WHERE NOT EXISTS (
    SELECT 1 FROM Platform_SeismicDatas 
    WHERE PlatformId = (SELECT TOP 1 PlatformId FROM Platforms ORDER BY PlatformId)
);

-- =============================================
-- 18. QUERY UNTUK MENDAPATKAN AssesmentDataID YANG BARU DIBUAT
-- =============================================
-- Gunakan query ini untuk mendapatkan AssesmentDataID yang baru dibuat:
SELECT TOP 1 AssesmentDataID 
FROM Platform_RBIAssesments 
WHERE AssesmentRunID = (SELECT ID FROM Platform_RBIAssesmentRuns WHERE Title = 'Complete Test Assessment Run')
ORDER BY AssesmentDataID DESC;

-- =============================================
-- SELESAI
-- =============================================
-- Setelah script ini dijalankan, Anda bisa test endpoint:
-- http://localhost:5001/assesment/result?assesmentid=<AssesmentDataID>
-- 
-- Untuk mendapatkan AssesmentDataID, jalankan query di section 18 di atas
-- =============================================

