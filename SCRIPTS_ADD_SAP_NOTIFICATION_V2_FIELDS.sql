-- =============================================
-- Script SQL untuk menambahkan kolom baru ke tabel SapNotifications
-- Migration: AddSapNotificationV2Fields
-- Tanggal: 2025-11-22
-- 
-- CARA MENJALANKAN:
-- 1. Buka SQL Server Management Studio (SSMS) atau Azure Data Studio
-- 2. Connect ke database: aims atau aimsdev
-- 3. Buka file ini dan jalankan seluruh script (F5)
-- 4. Verifikasi hasil di bagian akhir script
-- =============================================

PRINT 'Memulai penambahan kolom baru ke tabel SapNotifications...';
GO

-- Tambahkan kolom-kolom baru untuk format CSV V2
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'FAILURE_MODE')
BEGIN
    ALTER TABLE [dbo].[SapNotifications]
    ADD [FAILURE_MODE] nvarchar(100) NULL;
    PRINT 'Kolom FAILURE_MODE berhasil ditambahkan.';
END
ELSE
BEGIN
    PRINT 'Kolom FAILURE_MODE sudah ada.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'FAILURE_MODE_DESC')
BEGIN
    ALTER TABLE [dbo].[SapNotifications]
    ADD [FAILURE_MODE_DESC] nvarchar(500) NULL;
    PRINT 'Kolom FAILURE_MODE_DESC berhasil ditambahkan.';
END
ELSE
BEGIN
    PRINT 'Kolom FAILURE_MODE_DESC sudah ada.';
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'FAILURE_DETAIL')
BEGIN
    ALTER TABLE [dbo].[SapNotifications]
    ADD [FAILURE_DETAIL] nvarchar(100) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'FAILURE_DETAIL_DESC')
BEGIN
    ALTER TABLE [dbo].[SapNotifications]
    ADD [FAILURE_DETAIL_DESC] nvarchar(500) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'FAILURE_CAUSE')
BEGIN
    ALTER TABLE [dbo].[SapNotifications]
    ADD [FAILURE_CAUSE] nvarchar(100) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'FAILURE_CAUSE_DESC')
BEGIN
    ALTER TABLE [dbo].[SapNotifications]
    ADD [FAILURE_CAUSE_DESC] nvarchar(500) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'ASSET_CLASS')
BEGIN
    ALTER TABLE [dbo].[SapNotifications]
    ADD [ASSET_CLASS] nvarchar(100) NULL;
END
GO

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[SapNotifications]') AND name = 'ASSET_REPLACED_REPAIR')
BEGIN
    ALTER TABLE [dbo].[SapNotifications]
    ADD [ASSET_REPLACED_REPAIR] nvarchar(500) NULL;
END
GO

-- Verifikasi kolom sudah ditambahkan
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
        'FAILURE_MODE',
        'FAILURE_MODE_DESC',
        'FAILURE_DETAIL',
        'FAILURE_DETAIL_DESC',
        'FAILURE_CAUSE',
        'FAILURE_CAUSE_DESC',
        'ASSET_CLASS',
        'ASSET_REPLACED_REPAIR'
    )
ORDER BY COLUMN_NAME;
GO

PRINT '';
PRINT '========================================';
PRINT 'Migration selesai!';
PRINT 'Jika Anda melihat 8 kolom di atas, migration berhasil.';
PRINT '========================================';

