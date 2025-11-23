-- =============================================
-- Script SQL Sederhana untuk membuat tabel SapNotificationV2
-- Compatible dengan Adminer (SQL Server)
-- 
-- CARA MENJALANKAN:
-- 1. Buka Adminer dan connect ke database SQL Server
-- 2. Pilih database: aims atau aimsdev
-- 3. Copy paste script ini ke SQL Command
-- 4. Jalankan script (klik Execute)
-- 
-- CATATAN: Jika tabel sudah ada, hapus dulu dengan:
-- DROP TABLE [dbo].[SapNotificationV2];
-- =============================================

-- =============================================
-- 1. Create Table SapNotificationV2
-- =============================================
CREATE TABLE [dbo].[SapNotificationV2](
    [ID] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [SyncOperationID] [int] NOT NULL,
    [CsvId] [nvarchar](50) NULL,  -- Id dari CSV (diubah jadi CsvId karena ID sudah digunakan untuk primary key, SQL Server case-insensitive)
    [Message] [nvarchar](100) NULL,
    [Order] [nvarchar](100) NULL,  -- Order adalah reserved word, gunakan bracket []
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
    [AssetReplacedRepair] [nvarchar](500) NULL
);

-- =============================================
-- 2. Create Foreign Key Constraint
-- =============================================
ALTER TABLE [dbo].[SapNotificationV2]
ADD CONSTRAINT [FK_SapNotificationV2_SapSyncOperations_SyncOperationID] 
FOREIGN KEY([SyncOperationID])
REFERENCES [dbo].[SapSyncOperations] ([ID])
ON DELETE CASCADE;

-- =============================================
-- 3. Create Index on SyncOperationID
-- =============================================
CREATE INDEX [IX_SapNotificationV2_SyncOperationID]
ON [dbo].[SapNotificationV2] ([SyncOperationID]);

-- =============================================
-- 4. Verification - Cek apakah tabel sudah dibuat
-- =============================================
SELECT * FROM [dbo].[SapNotificationV2] WHERE 1=0;

