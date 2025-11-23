-- =============================================
-- Script Verifikasi Tabel SapNotificationV2
-- Untuk memastikan tabel sudah dibuat dengan benar
-- =============================================

-- 1. Cek apakah tabel ada
SELECT 
    CASE 
        WHEN EXISTS (SELECT * FROM sys.tables WHERE name = 'SapNotificationV2') 
        THEN 'Tabel SapNotificationV2 ADA' 
        ELSE 'Tabel SapNotificationV2 TIDAK ADA' 
    END AS StatusTabel;

-- 2. Cek struktur kolom tabel
SELECT 
    c.name AS ColumnName,
    t.name AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable,
    CASE WHEN pk.name IS NOT NULL THEN 'YES' ELSE 'NO' END AS IsPrimaryKey
FROM sys.tables tb
INNER JOIN sys.columns c ON tb.object_id = c.object_id
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
LEFT JOIN sys.key_constraints pk ON c.object_id = pk.parent_object_id AND c.column_id IN (
    SELECT column_id FROM sys.index_columns WHERE object_id = pk.parent_object_id AND index_id = pk.unique_index_id
)
WHERE tb.name = 'SapNotificationV2'
ORDER BY c.column_id;

-- 3. Cek Foreign Key
SELECT 
    fk.name AS ForeignKeyName,
    OBJECT_NAME(fk.parent_object_id) AS TableName,
    COL_NAME(fc.parent_object_id, fc.parent_column_id) AS ColumnName,
    OBJECT_NAME(fk.referenced_object_id) AS ReferencedTableName,
    COL_NAME(fc.referenced_object_id, fc.referenced_column_id) AS ReferencedColumnName
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fc ON fk.object_id = fc.constraint_object_id
WHERE OBJECT_NAME(fk.parent_object_id) = 'SapNotificationV2';

-- 4. Cek Index
SELECT 
    i.name AS IndexName,
    OBJECT_NAME(i.object_id) AS TableName,
    COL_NAME(ic.object_id, ic.column_id) AS ColumnName,
    i.type_desc AS IndexType
FROM sys.indexes i
INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
WHERE OBJECT_NAME(i.object_id) = 'SapNotificationV2'
ORDER BY i.name, ic.key_ordinal;

-- 5. Cek jumlah data (jika ada)
SELECT COUNT(*) AS TotalRecords FROM [dbo].[SapNotificationV2];

