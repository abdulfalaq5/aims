-- =============================================
-- Script SQL untuk membuat tabel SapNotificationV2
-- Migration: CreateSapNotificationV2Table
-- Tanggal: 2025-01-23
-- 
-- CARA MENJALANKAN:
-- 1. Buka SQL Server Management Studio (SSMS) atau Adminer
-- 2. Connect ke database: aims atau aimsdev
-- 3. Buka file ini dan jalankan seluruh script (F5)
-- 4. Verifikasi hasil di bagian akhir script
-- =============================================

USE [aims]; -- Ganti dengan nama database Anda jika berbeda (misalnya: aimsdev)
GO

-- =============================================
-- 1. Create Table SapNotificationV2
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SapNotificationV2]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SapNotificationV2](
        [ID] [int] IDENTITY(1,1) NOT NULL,
        [SyncOperationID] [int] NOT NULL,
        [Id] [nvarchar](50) NULL,
        [Message] [nvarchar](100) NULL,
        [Order] [nvarchar](100) NULL,
        [Type] [nvarchar](50) NULL,
        [FunctionalLocation] [nvarchar](100) NULL,
        [RefDate] [nvarchar](50) NULL,
        [MnWkCtr] [nvarchar](100) NULL,
        [Description] [nvarchar](500) NULL,
        [FunctLocDescrip] [nvarchar](500) NULL,
        [EnteredBy] [nvarchar](100) NULL,
        [SystemStatus] [nvarchar](200) NULL,
        [UserStatus] [nvarchar](100) NULL,
        [MAT] [nvarchar](50) NULL,
        [BscStart] [nvarchar](50) NULL,
        [ActStart] [nvarchar](50) NULL,
        [BasicFin] [nvarchar](50) NULL,
        [ActualEnd] [nvarchar](50) NULL,
        [ActStartTime] [nvarchar](50) NULL,
        [ActFinish] [nvarchar](50) NULL,
        [Priority] [nvarchar](50) NULL,
        [Equipment] [nvarchar](100) NULL,
        [FailureMode] [nvarchar](100) NULL,
        [FailureModeDesc] [nvarchar](500) NULL,
        [FailureDetail] [nvarchar](100) NULL,
        [FailureDetailDesc] [nvarchar](500) NULL,
        [FailureCause] [nvarchar](100) NULL,
        [FailureCauseDesc] [nvarchar](500) NULL,
        [AssetClass] [nvarchar](100) NULL,
        [AssetReplacedRepair] [nvarchar](500) NULL,
        CONSTRAINT [PK_SapNotificationV2] PRIMARY KEY CLUSTERED 
        (
            [ID] ASC
        ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
    ) ON [PRIMARY];
    
    PRINT 'Table SapNotificationV2 berhasil dibuat.';
END
ELSE
BEGIN
    PRINT 'Table SapNotificationV2 sudah ada.';
END
GO

-- =============================================
-- 2. Create Foreign Key Constraint
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_SapNotificationV2_SapSyncOperations_SyncOperationID')
BEGIN
    ALTER TABLE [dbo].[SapNotificationV2]
    ADD CONSTRAINT [FK_SapNotificationV2_SapSyncOperations_SyncOperationID] 
    FOREIGN KEY([SyncOperationID])
    REFERENCES [dbo].[SapSyncOperations] ([ID])
    ON DELETE CASCADE;
    
    PRINT 'Foreign Key FK_SapNotificationV2_SapSyncOperations_SyncOperationID berhasil dibuat.';
END
ELSE
BEGIN
    PRINT 'Foreign Key FK_SapNotificationV2_SapSyncOperations_SyncOperationID sudah ada.';
END
GO

-- =============================================
-- 3. Create Index on SyncOperationID
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_SapNotificationV2_SyncOperationID' AND object_id = OBJECT_ID('dbo.SapNotificationV2'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_SapNotificationV2_SyncOperationID]
    ON [dbo].[SapNotificationV2] ([SyncOperationID] ASC)
    WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY];
    
    PRINT 'Index IX_SapNotificationV2_SyncOperationID berhasil dibuat.';
END
ELSE
BEGIN
    PRINT 'Index IX_SapNotificationV2_SyncOperationID sudah ada.';
END
GO

-- =============================================
-- 4. Verification Query
-- =============================================
-- Cek apakah tabel sudah dibuat dengan benar
SELECT 
    t.name AS TableName,
    c.name AS ColumnName,
    ty.name AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable
FROM sys.tables t
INNER JOIN sys.columns c ON t.object_id = c.object_id
INNER JOIN sys.types ty ON c.user_type_id = ty.user_type_id
WHERE t.name = 'SapNotificationV2'
ORDER BY c.column_id;
GO

-- Cek Foreign Key
SELECT 
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS TableName,
    COL_NAME(fc.parent_object_id, fc.parent_column_id) AS ColumnName,
    OBJECT_NAME(fk.referenced_object_id) AS ReferencedTableName,
    COL_NAME(fc.referenced_object_id, fc.referenced_column_id) AS ReferencedColumnName
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fc ON fk.object_id = fc.constraint_object_id
WHERE fk.name = 'FK_SapNotificationV2_SapSyncOperations_SyncOperationID';
GO

-- Cek Index
SELECT 
    i.name AS IndexName,
    OBJECT_NAME(i.object_id) AS TableName,
    COL_NAME(ic.object_id, ic.column_id) AS ColumnName,
    i.type_desc AS IndexType
FROM sys.indexes i
INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
WHERE OBJECT_NAME(i.object_id) = 'SapNotificationV2'
ORDER BY i.name, ic.key_ordinal;
GO

PRINT '=============================================';
PRINT 'Migration selesai!';
PRINT 'Tabel SapNotificationV2 berhasil dibuat.';
PRINT '=============================================';
GO

