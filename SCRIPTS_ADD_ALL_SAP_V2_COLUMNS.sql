-- =============================================
-- Script SQL LENGKAP untuk menambahkan semua kolom V2 ke tabel SapNotifications
-- Untuk SQL Server
-- 
-- CARA MENJALANKAN:
-- 1. Buka SQL Server Management Studio (SSMS) atau Azure Data Studio
-- 2. Connect ke database: aims atau aimsdev  
-- 3. Jalankan script ini (F5)
-- 4. Verifikasi hasil di bagian akhir script
-- =============================================

PRINT '========================================';
PRINT 'Memulai penambahan kolom V2 ke tabel SapNotifications...';
PRINT '========================================';
GO

-- =============================================
-- 1. Kolom-kolom dasar V2 (dari SCRIPTS_ADD_SAPNOTIFICATIONS_V2_COLUMNS.sql)
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'CsvId')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [CsvId] NVARCHAR(50) NULL;
    PRINT '✓ Kolom CsvId ditambahkan.';
END
ELSE PRINT '→ Kolom CsvId sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'Message')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [Message] NVARCHAR(100) NULL;
    PRINT '✓ Kolom Message ditambahkan.';
END
ELSE PRINT '→ Kolom Message sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'OrderNo')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [OrderNo] NVARCHAR(100) NULL;
    PRINT '✓ Kolom OrderNo ditambahkan.';
END
ELSE PRINT '→ Kolom OrderNo sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'Type')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [Type] NVARCHAR(50) NULL;
    PRINT '✓ Kolom Type ditambahkan.';
END
ELSE PRINT '→ Kolom Type sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'RefDate')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [RefDate] NVARCHAR(50) NULL;
    PRINT '✓ Kolom RefDate ditambahkan.';
END
ELSE PRINT '→ Kolom RefDate sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'MnWkCtr')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [MnWkCtr] NVARCHAR(100) NULL;
    PRINT '✓ Kolom MnWkCtr ditambahkan.';
END
ELSE PRINT '→ Kolom MnWkCtr sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'Description')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [Description] NVARCHAR(500) NULL;
    PRINT '✓ Kolom Description ditambahkan.';
END
ELSE PRINT '→ Kolom Description sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'EnteredBy')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [EnteredBy] NVARCHAR(100) NULL;
    PRINT '✓ Kolom EnteredBy ditambahkan.';
END
ELSE PRINT '→ Kolom EnteredBy sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'MAT')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [MAT] NVARCHAR(50) NULL;
    PRINT '✓ Kolom MAT ditambahkan.';
END
ELSE PRINT '→ Kolom MAT sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'BscStart')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [BscStart] NVARCHAR(50) NULL;
    PRINT '✓ Kolom BscStart ditambahkan.';
END
ELSE PRINT '→ Kolom BscStart sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'ActStart')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [ActStart] NVARCHAR(50) NULL;
    PRINT '✓ Kolom ActStart ditambahkan.';
END
ELSE PRINT '→ Kolom ActStart sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'BasicFin')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [BasicFin] NVARCHAR(50) NULL;
    PRINT '✓ Kolom BasicFin ditambahkan.';
END
ELSE PRINT '→ Kolom BasicFin sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'ActualEnd')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [ActualEnd] NVARCHAR(50) NULL;
    PRINT '✓ Kolom ActualEnd ditambahkan.';
END
ELSE PRINT '→ Kolom ActualEnd sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'ActStartTime')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [ActStartTime] NVARCHAR(50) NULL;
    PRINT '✓ Kolom ActStartTime ditambahkan.';
END
ELSE PRINT '→ Kolom ActStartTime sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'ActFinish')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [ActFinish] NVARCHAR(50) NULL;
    PRINT '✓ Kolom ActFinish ditambahkan.';
END
ELSE PRINT '→ Kolom ActFinish sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'Priority')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [Priority] NVARCHAR(50) NULL;
    PRINT '✓ Kolom Priority ditambahkan.';
END
ELSE PRINT '→ Kolom Priority sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'Start')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [Start] NVARCHAR(100) NULL;
    PRINT '✓ Kolom Start ditambahkan.';
END
ELSE PRINT '→ Kolom Start sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'Finish')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [Finish] NVARCHAR(100) NULL;
    PRINT '✓ Kolom Finish ditambahkan.';
END
ELSE PRINT '→ Kolom Finish sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'EstimatedLossTimeHr')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [EstimatedLossTimeHr] NVARCHAR(50) NULL;
    PRINT '✓ Kolom EstimatedLossTimeHr ditambahkan.';
END
ELSE PRINT '→ Kolom EstimatedLossTimeHr sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'TotalFailure')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [TotalFailure] NVARCHAR(50) NULL;
    PRINT '✓ Kolom TotalFailure ditambahkan.';
END
ELSE PRINT '→ Kolom TotalFailure sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'StartOfPeriod')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [StartOfPeriod] NVARCHAR(100) NULL;
    PRINT '✓ Kolom StartOfPeriod ditambahkan.';
END
ELSE PRINT '→ Kolom StartOfPeriod sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'EndOfPeriod')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [EndOfPeriod] NVARCHAR(100) NULL;
    PRINT '✓ Kolom EndOfPeriod ditambahkan.';
END
ELSE PRINT '→ Kolom EndOfPeriod sudah ada.';
GO

-- =============================================
-- 2. Kolom-kolom Failure Mode, Detail, Cause (dari SCRIPTS_ADD_SAP_NOTIFICATION_V2_FIELDS.sql)
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'FAILURE_MODE')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [FAILURE_MODE] NVARCHAR(100) NULL;
    PRINT '✓ Kolom FAILURE_MODE ditambahkan.';
END
ELSE PRINT '→ Kolom FAILURE_MODE sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'FAILURE_MODE_DESC')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [FAILURE_MODE_DESC] NVARCHAR(500) NULL;
    PRINT '✓ Kolom FAILURE_MODE_DESC ditambahkan.';
END
ELSE PRINT '→ Kolom FAILURE_MODE_DESC sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'FAILURE_DETAIL')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [FAILURE_DETAIL] NVARCHAR(100) NULL;
    PRINT '✓ Kolom FAILURE_DETAIL ditambahkan.';
END
ELSE PRINT '→ Kolom FAILURE_DETAIL sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'FAILURE_DETAIL_DESC')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [FAILURE_DETAIL_DESC] NVARCHAR(500) NULL;
    PRINT '✓ Kolom FAILURE_DETAIL_DESC ditambahkan.';
END
ELSE PRINT '→ Kolom FAILURE_DETAIL_DESC sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'FAILURE_CAUSE')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [FAILURE_CAUSE] NVARCHAR(100) NULL;
    PRINT '✓ Kolom FAILURE_CAUSE ditambahkan.';
END
ELSE PRINT '→ Kolom FAILURE_CAUSE sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'FAILURE_CAUSE_DESC')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [FAILURE_CAUSE_DESC] NVARCHAR(500) NULL;
    PRINT '✓ Kolom FAILURE_CAUSE_DESC ditambahkan.';
END
ELSE PRINT '→ Kolom FAILURE_CAUSE_DESC sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'ASSET_CLASS')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [ASSET_CLASS] NVARCHAR(100) NULL;
    PRINT '✓ Kolom ASSET_CLASS ditambahkan.';
END
ELSE PRINT '→ Kolom ASSET_CLASS sudah ada.';
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'ASSET_REPLACED_REPAIR')
BEGIN
    ALTER TABLE [dbo].[SapNotifications] ADD [ASSET_REPLACED_REPAIR] NVARCHAR(500) NULL;
    PRINT '✓ Kolom ASSET_REPLACED_REPAIR ditambahkan.';
END
ELSE PRINT '→ Kolom ASSET_REPLACED_REPAIR sudah ada.';
GO

-- =============================================
-- Verifikasi
-- =============================================
PRINT '';
PRINT '========================================';
PRINT 'Verifikasi kolom yang ditambahkan:';
PRINT '========================================';
GO

SELECT 
    COLUMN_NAME AS 'Nama Kolom',
    DATA_TYPE AS 'Tipe Data',
    CHARACTER_MAXIMUM_LENGTH AS 'Max Length',
    IS_NULLABLE AS 'Nullable'
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'SapNotifications'
    AND COLUMN_NAME IN (
        'CsvId', 'Message', 'OrderNo', 'Type', 'RefDate', 'MnWkCtr', 'Description', 'EnteredBy',
        'MAT', 'BscStart', 'ActStart', 'BasicFin', 'ActualEnd', 'ActStartTime', 'ActFinish', 'Priority',
        'Start', 'Finish', 'EstimatedLossTimeHr', 'TotalFailure', 'StartOfPeriod', 'EndOfPeriod',
        'FAILURE_MODE', 'FAILURE_MODE_DESC', 'FAILURE_DETAIL', 'FAILURE_DETAIL_DESC',
        'FAILURE_CAUSE', 'FAILURE_CAUSE_DESC', 'ASSET_CLASS', 'ASSET_REPLACED_REPAIR'
    )
ORDER BY COLUMN_NAME;
GO

PRINT '';
PRINT '========================================';
PRINT 'Migration selesai!';
PRINT 'Jika Anda melihat semua kolom di atas, migration berhasil.';
PRINT 'Sekarang Anda bisa menggunakan endpoint ImportCsvFromSapV2.';
PRINT '========================================';

