CREATE TABLE [gis_layers] (
    [id] INT IDENTITY(1,1) PRIMARY KEY,
    [layer_name] NVARCHAR(255) NULL,
    [group_type] NVARCHAR(50) NULL,
    [color] NVARCHAR(50) NULL,
    [updated_at] DATETIME2 NULL,
    [geo_json] VARCHAR(MAX) NULL
);
GO

CREATE TABLE [inspeksi_point] (
    [id_point] INT IDENTITY(1,1) PRIMARY KEY,
    [lat] FLOAT NOT NULL,
    [long_col] FLOAT NOT NULL,
    [name] NVARCHAR(255) NULL,
    [year] DATETIME2 NULL,
    [layer_id] INT NULL,
    [segment_id] INT NULL,
    [category] NVARCHAR(100) NULL,
    [identity] NVARCHAR(255) NULL
);
GO

CREATE TABLE [inspeksi_gallery] (
    [id_gallery] INT IDENTITY(1,1) PRIMARY KEY,
    [id_inspeksi_point] INT NOT NULL,
    [image_url] NVARCHAR(500) NULL,
    [description] NVARCHAR(1000) NULL
    -- Tambahan foreign key bila diperlukan:
    -- CONSTRAINT [FK_inspeksi_gallery_inspeksi_point] FOREIGN KEY ([id_inspeksi_point]) REFERENCES [inspeksi_point]([id_point]) ON DELETE CASCADE
);
GO

ALTER TABLE [dbo].[inspeksi_point]
ALTER COLUMN [name] NVARCHAR(MAX);

