-- =============================================
-- Script SQL untuk membuat tabel ReliabilityData
-- Tanggal: 2025-01-27
-- Compatible dengan Adminer (SQL Server)
-- 
-- CARA MENJALANKAN:
-- 1. Buka Adminer dan connect ke database SQL Server
-- 2. Pilih database: aims atau aimsdev
-- 3. Copy paste script ini ke SQL Command
-- 4. Jalankan script (klik Execute)
-- 
-- CATATAN: Jalankan setiap bagian secara terpisah jika ada error
-- =============================================

-- =============================================
-- 1. Create Table ReliabilityData
-- =============================================
-- Hapus tabel jika sudah ada (optional, hati-hati!)
-- DROP TABLE IF EXISTS [dbo].[ReliabilityData];

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ReliabilityData]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[ReliabilityData](
        [ID] [int] IDENTITY(1,1) NOT NULL,
        [FunctionalLocation] [nvarchar](250) NOT NULL,
        [FunctLocDescrip] [nvarchar](500) NULL,
        [MainWorkCenter] [nvarchar](100) NULL,
        [AssetClass] [nvarchar](100) NULL,
        [InstalledYear] [int] NULL,
        [Criticality] [nvarchar](50) NULL,
        [FailureMode] [nvarchar](200) NULL,
        [FailureCause] [nvarchar](200) NULL,
        [MttfOreda] [decimal](18, 2) NULL,
        [MttrOreda] [decimal](18, 2) NULL,
        [FailureDesc] [nvarchar](500) NULL,
        [FailureDetailDesc] [nvarchar](500) NULL,
        [FailureCauseDesc] [nvarchar](500) NULL,
        [AssetReplace] [nvarchar](500) NULL,
        [RiskCategory] [nvarchar](100) NULL,
        [CreatedOn] [datetime] NULL,
        [UpdatedOn] [datetime] NULL,
        [CreatedBy] [nvarchar](100) NULL,
        [UpdatedBy] [nvarchar](100) NULL,
        CONSTRAINT [PK_ReliabilityData] PRIMARY KEY CLUSTERED ([ID] ASC)
    );
    
    -- Create Index untuk FunctionalLocation untuk performa query
    CREATE NONCLUSTERED INDEX [IX_ReliabilityData_FunctionalLocation] 
    ON [dbo].[ReliabilityData] ([FunctionalLocation] ASC);
    
    PRINT 'Tabel ReliabilityData berhasil dibuat!';
END
ELSE
BEGIN
    PRINT 'Tabel ReliabilityData sudah ada.';
END
GO

-- =============================================
-- 2. Verifikasi Tabel
-- =============================================
SELECT 
    TABLE_NAME,
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'ReliabilityData'
ORDER BY ORDINAL_POSITION;
GO

PRINT '=============================================';
PRINT 'Script selesai dieksekusi.';
PRINT 'Silakan verifikasi tabel ReliabilityData di database.';
PRINT '=============================================';

