-- =============================================
-- Script SQL Sederhana untuk membuat tabel ReliabilityData
-- Compatible dengan Adminer (SQL Server)
-- 
-- CARA MENJALANKAN:
-- 1. Buka Adminer dan connect ke database SQL Server
-- 2. Pilih database: aims atau aimsdev
-- 3. Copy paste script ini ke SQL Command
-- 4. Jalankan script (klik Execute)
-- =============================================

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

-- Create Index untuk FunctionalLocation
CREATE NONCLUSTERED INDEX [IX_ReliabilityData_FunctionalLocation] 
ON [dbo].[ReliabilityData] ([FunctionalLocation] ASC);

