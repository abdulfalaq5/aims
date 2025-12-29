-- =============================================
-- Script SQL untuk menambahkan kolom baru di tabel SapNotificationV2
-- Compatible dengan Adminer (SQL Server)
-- 
-- CARA MENJALANKAN:
-- 1. Buka Adminer dan connect ke database SQL Server
-- 2. Pilih database: aims atau aimsdev
-- 3. Copy paste script ini ke SQL Command
-- 4. Jalankan script (klik Execute)
-- =============================================

ALTER TABLE [dbo].[SapNotificationV2]
ADD [Start] NVARCHAR(100) NULL,
    [Finish] NVARCHAR(100) NULL,
    [EstimatedLossTimeHr] NVARCHAR(50) NULL,
    [TotalFailure] NVARCHAR(50) NULL,
    [StartOfPeriod] NVARCHAR(100) NULL,
    [EndOfPeriod] NVARCHAR(100) NULL;

