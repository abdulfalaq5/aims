USE [aims-do2021-02-05]
GO
/****** Object:  Table [dbo].[ManHours]    Script Date: 05/07/2021 19:03:33 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ManHours](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[AssetType] [nvarchar](50) NOT NULL,
	[AssetSubType] [nvarchar](50) NULL,
	[InspectionScope] [nvarchar](350) NOT NULL,
	[NumberOfCapacities] [decimal](12, 3) NOT NULL,
	[Duration] [decimal](12, 3) NOT NULL,
	[Work] [decimal](12, 3) NOT NULL,
 CONSTRAINT [PK_ManHours] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[ManHours] ON 
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (1, N'Crane', NULL, N'AI', CAST(1.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (2, N'Crane', NULL, N'FT', CAST(1.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (3, N'Crane', NULL, N'LT', CAST(1.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (4, N'Crane', NULL, N'MI', CAST(1.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (5, N'Crane', NULL, N'PUI', CAST(1.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (6, N'Crane', NULL, N'QI', CAST(1.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (7, N'Mechanical Static', N'Piping', N'Cracking Inspection', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (8, N'Mechanical Static', N'Piping', N'CUI Inspection', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (9, N'Mechanical Static', N'Piping', N'UT Inspection', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (10, N'Mechanical Static', N'Piping', N'Visual Inspection', CAST(1.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (11, N'Mechanical Static', N'Pressure Vesel', N'Cracking Inspection', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (12, N'Mechanical Static', N'Pressure Vesel', N'CUI Inspection', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (13, N'Mechanical Static', N'Pressure Vesel', N'UT Inspection', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (14, N'Mechanical Static', N'Pressure Vesel', N'Visual Inspection', CAST(1.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (15, N'Mechanical Static', N'PSV', N'', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (16, N'Pipeline', NULL, N'I-1', CAST(2.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)), CAST(48.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (17, N'Pipeline', NULL, N'I-2', CAST(1.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (18, N'Pipeline', NULL, N'I-3', CAST(1.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (19, N'Pipeline', NULL, N'I-4', CAST(1.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (20, N'Pipeline', NULL, N'I-5', CAST(1.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (21, N'Pipeline', NULL, N'I-6', CAST(8.000 AS Decimal(12, 3)), CAST(60.000 AS Decimal(12, 3)), CAST(480.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (22, N'Pipeline', NULL, N'I-7', CAST(5.000 AS Decimal(12, 3)), CAST(60.000 AS Decimal(12, 3)), CAST(300.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (23, N'Platform', NULL, N'L1', CAST(1.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (24, N'Platform', NULL, N'L2', CAST(4.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(48.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (25, N'Platform', NULL, N'L3', CAST(4.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(48.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (26, N'Platform', NULL, N'L4', CAST(4.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(48.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (27, N'RCM', N'Actuated Valve', N'apply grease for steam (Actuators if any)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (28, N'RCM', N'Actuated Valve', N'Check Actuated', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (29, N'RCM', N'Actuated Valve', N'Check connection cable and panel control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (30, N'RCM', N'Actuated Valve', N'Check connection valve  & Tubing air instrument (leak monitoring) or Power', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (31, N'RCM', N'Actuated Valve', N'check feedback indicator, cable signal, and solenoid valve  if any', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (32, N'RCM', N'Actuated Valve', N'Cleaning  Actuated', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (33, N'RCM', N'Actuated Valve', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (34, N'RCM', N'Actuated Valve', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (35, N'RCM', N'Air Compressor', N'Change oil', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (36, N'RCM', N'Air Compressor', N'Check & Record Pressure & Temperature ', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (37, N'RCM', N'Air Compressor', N'Check air filter element, if necessary, clean up using an air jet. ', CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (38, N'RCM', N'Air Compressor', N'Check all connection and tubing (leak monitoring)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (39, N'RCM', N'Air Compressor', N'Check and record oil Level', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (40, N'RCM', N'Air Compressor', N'Check Cable connection and control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (41, N'RCM', N'Air Compressor', N'Check compressor, valve, and control unit (HMI). ', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (42, N'RCM', N'Air Compressor', N'Check condesate ', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (43, N'RCM', N'Air Compressor', N'Check coolers, clean if necessary', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (44, N'RCM', N'Air Compressor', N'Cleaning air compressor', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (45, N'RCM', N'Air Compressor', N'Cleaning air compressor after cooler', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (46, N'RCM', N'Air Compressor', N'Drain condesate (manual drain in electronicwater drain/EWD)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (47, N'RCM', N'Air Compressor', N'Replace air filter elements', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (48, N'RCM', N'Air Compressor', N'Replace oil filter element', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (49, N'RCM', N'Air Compressor', N'Replace V-belts', CAST(2.000 AS Decimal(12, 3)), CAST(3.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (50, N'RCM', N'Air Compressor', N'Service (air inlet valve and minimum pressure valve inspected by vendor)', CAST(2.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (51, N'RCM', N'Air Compressor', N'start or running ', CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (52, N'RCM', N'Air Compressor', N'Test safety valve', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (53, N'RCM', N'Air Compressor', N'Test temperature shut-down function', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (54, N'RCM', N'Batterai', N'Check and Record volt, ampere, and temperature batterai', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (55, N'RCM', N'Batterai', N'Check Batterai', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (56, N'RCM', N'Batterai', N'Check cable Connection power & control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (57, N'RCM', N'Batterai', N'Check Leaking (Leaking Monitor)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (58, N'RCM', N'Batterai', N'Cleaning Batterai', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (59, N'RCM', N'Batterai', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (60, N'RCM', N'Batterai', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (61, N'RCM', N'Blow Down Valve', N'apply grease for steam (Actuators if any)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (62, N'RCM', N'Blow Down Valve', N'Check Blowdown Valve', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (63, N'RCM', N'Blow Down Valve', N'Check connection valve  & Tubing air instrument (leak monitoring) or Power', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (64, N'RCM', N'Blow Down Valve', N'check feedback indicator, cable signal, solenoid valve and strainer if any', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (65, N'RCM', N'Blow Down Valve', N'Cleaning Blowdown Valve', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (66, N'RCM', N'Blow Down Valve', N'Perform stroke test valve (function test)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (67, N'RCM', N'Blow Down Valve', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (68, N'RCM', N'Blow Down Valve', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (69, N'RCM', N'Check Valve', N'Check Valve', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (70, N'RCM', N'Check Valve', N'Cleaning  Valve', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (71, N'RCM', N'Check Valve', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (72, N'RCM', N'Crane', N'Bearing wear inspection (slew bearing)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (73, N'RCM', N'Crane', N'change oil lubrication (slew bearing)', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (74, N'RCM', N'Crane', N'Check connection cable and panel control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (75, N'RCM', N'Crane', N'Check HMI (Human Machine Interface)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (76, N'RCM', N'Crane', N'Connection integrity (slew bearing)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (77, N'RCM', N'Crane', N'Operating Characteristic (slew bearing)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (78, N'RCM', N'Crane', N'Replacement part (slew bearing)', CAST(2.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (79, N'RCM', N'Crane', N'Service (slew bearing)', CAST(2.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)), CAST(48.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (80, N'RCM', N'Detector', N'Calibration sensor or detector', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (81, N'RCM', N'Detector', N'Check cable Connection power & control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (82, N'RCM', N'Detector', N'Check Grounding and Bonding', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (83, N'RCM', N'Detector', N'Check safety equipment work properly and no abnormal condition', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (84, N'RCM', N'Detector', N'Grounding & bonding measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (85, N'RCM', N'Detector', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (86, N'RCM', N'Detector', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (87, N'RCM', N'Detector', N'Test signal cable ', CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (88, N'RCM', N'Diesel Engine Crane', N'change oil lubrication', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (89, N'RCM', N'Diesel Engine Crane', N'Check oil filter & Fuel filter', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (90, N'RCM', N'Diesel Engine Crane', N'check oil leakage (leak monitoring)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (91, N'RCM', N'Diesel Engine Crane', N'Check oil level, cooling, air intake, fuel, exhaust, electric starter & battery, and temperature', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (92, N'RCM', N'Diesel Engine Crane', N'Overhaul', CAST(2.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)), CAST(48.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (93, N'RCM', N'Diesel Engine Crane', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (94, N'RCM', N'Diesel Engine Crane', N'Running test', CAST(2.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (95, N'RCM', N'Diesel Engine Crane', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (96, N'RCM', N'Diesel Engine Generator', N'Add Cooling System Coolant Extender (ELC)', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (97, N'RCM', N'Diesel Engine Generator', N'Change System Coolant (ELC)', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (98, N'RCM', N'Diesel Engine Generator', N'Check & Record oil level', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (99, N'RCM', N'Diesel Engine Generator', N'Check & Record Temperature', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (100, N'RCM', N'Diesel Engine Generator', N'Check Alternator & Belt, replace if necessary', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (101, N'RCM', N'Diesel Engine Generator', N'Check cable Connection power & control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (102, N'RCM', N'Diesel Engine Generator', N'Check Connection & Oil (leaking Monitor)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (103, N'RCM', N'Diesel Engine Generator', N'Check cooling, radiator, air intake, and exhaust', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (104, N'RCM', N'Diesel Engine Generator', N'Check Drive belt, cooling fan & cooling fan belt tensioner', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (105, N'RCM', N'Diesel Engine Generator', N'Check ejection valve, radiator hose', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (106, N'RCM', N'Diesel Engine Generator', N'Check grounding and bonding', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (107, N'RCM', N'Diesel Engine Generator', N'Check Instrument & Instrument Panel', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (108, N'RCM', N'Diesel Engine Generator', N'Check oil filter & fuel filter', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (109, N'RCM', N'Diesel Engine Generator', N'Check oil, coolant & lubrication level', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (110, N'RCM', N'Diesel Engine Generator', N'Check rotating rectifier', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (111, N'RCM', N'Diesel Engine Generator', N'Checking electric starter and battery', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (112, N'RCM', N'Diesel Engine Generator', N'Cleaning Diesel Engine', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (113, N'RCM', N'Diesel Engine Generator', N'Grounding & bonding measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (114, N'RCM', N'Diesel Engine Generator', N'Inspect Engine Mounts', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (115, N'RCM', N'Diesel Engine Generator', N'Inspect Hoses and Clamps, replace if necessary', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (116, N'RCM', N'Diesel Engine Generator', N'Inspect Starting Motor, Turbocharger', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (117, N'RCM', N'Diesel Engine Generator', N'Insulation Test', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (118, N'RCM', N'Diesel Engine Generator', N'Oil change', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (119, N'RCM', N'Diesel Engine Generator', N'Replacement air cleaner element if needed', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (120, N'RCM', N'Diesel Engine Generator', N'Replacement Battery', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (121, N'RCM', N'Diesel Engine Generator', N'Replacement Cooling System Water Temperature Regulator', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (122, N'RCM', N'Diesel Engine Generator', N'Replacement Crankcase breather', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (123, N'RCM', N'Diesel Engine Generator', N'Replacement fuel filter & oil filter if needed', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (124, N'RCM', N'Diesel Engine Generator', N'Replacement System Primary Filter (Water Separator) Elements', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (125, N'RCM', N'Diesel Engine Generator', N'Replacement System Secondary Filter', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (126, N'RCM', N'Diesel Engine Generator', N'Service & Overhaul if needed', CAST(2.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (127, N'RCM', N'Diesel Engine Generator', N'Start or running', CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (128, N'RCM', N'Exhaust Fan', N'Check Cable connection and control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (129, N'RCM', N'Exhaust Fan', N'Cleaning Exhaust Fan', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (130, N'RCM', N'Exhaust Fan', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (131, N'RCM', N'FAN COIL UNIT', N'Check FAN COIL UNIT', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (132, N'RCM', N'FAN COIL UNIT', N'Cleaning FAN COIL UNIT', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (133, N'RCM', N'FAN COIL UNIT', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (134, N'RCM', N'Gearbox Pump', N'Check Gearbox Pump', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (135, N'RCM', N'Gearbox Pump', N'Check Oil Level', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (136, N'RCM', N'Gearbox Pump', N'Replace Mechanical Seal', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (137, N'RCM', N'Gearbox Pump', N'Replace membrane diaphragm', CAST(2.000 AS Decimal(12, 3)), CAST(3.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (138, N'RCM', N'Gearbox Pump', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (139, N'RCM', N'Grounding', N'Check connection cable', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (140, N'RCM', N'Grounding', N'Check Grounding and Bonding', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (141, N'RCM', N'Grounding', N'Cleaning', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (142, N'RCM', N'Grounding', N'Grounding & bonding measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (143, N'RCM', N'HVAC (PRESSURIZE FAN)', N'Check HVAC PUA OUTDOOR (PRESSURIZE FAN)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (144, N'RCM', N'HVAC (PRESSURIZE FAN)', N'Cleaning HVAC PUA OUTDOOR (PRESSURIZE FAN)', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (145, N'RCM', N'HVAC (PRESSURIZE FAN)', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (146, N'RCM', N'Hydraulic Power Unit (HPU)', N'change oil lubrication', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (147, N'RCM', N'Hydraulic Power Unit (HPU)', N'Check oil level, temperature, cooling', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (148, N'RCM', N'Hydraulic Power Unit (HPU)', N'Check pressure, pump, pump control, solenoid', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (149, N'RCM', N'Hydraulic Power Unit (HPU)', N'Check return filter', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (150, N'RCM', N'Hydraulic Power Unit (HPU)', N'check valve in accumulator in right position', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (151, N'RCM', N'Hydraulic Power Unit (HPU)', N'Overhaul', CAST(2.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)), CAST(48.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (152, N'RCM', N'Hydraulic Power Unit (HPU)', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (153, N'RCM', N'Hydraulic Power Unit (HPU)', N'Running test', CAST(2.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (154, N'RCM', N'Hydraulic Power Unit (HPU)', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (155, N'RCM', N'ISOLATOR SWITCH & Charger', N'Check ', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (156, N'RCM', N'ISOLATOR SWITCH & Charger', N'Check and Record volt, ampere, temperature and all indicator ', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (157, N'RCM', N'ISOLATOR SWITCH & Charger', N'Check connection cable', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (158, N'RCM', N'ISOLATOR SWITCH & Charger', N'Cleaning ', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (159, N'RCM', N'Manual Valve', N'apply grease for steam (Actuators if any)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (160, N'RCM', N'Manual Valve', N'Check Valve', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (161, N'RCM', N'Manual Valve', N'Cleaning  Valve', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (162, N'RCM', N'Manual Valve', N'Perform valve (function test)', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (163, N'RCM', N'Manual Valve', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (164, N'RCM', N'Manual Valve', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (165, N'RCM', N'Motor ', N'Check Cable connection and control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (166, N'RCM', N'Motor ', N'Check Grounding & Bonding', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (167, N'RCM', N'Motor ', N'Check motor', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (168, N'RCM', N'Motor ', N'Grounding & bonding measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (169, N'RCM', N'Motor ', N'Noise measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (170, N'RCM', N'Motor ', N'Replace bearing', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (171, N'RCM', N'Motor ', N'Replace Coupling Rod', CAST(2.000 AS Decimal(12, 3)), CAST(3.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (172, N'RCM', N'Motor ', N'Replace Stator & Rotor', CAST(2.000 AS Decimal(12, 3)), CAST(3.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (173, N'RCM', N'Motor ', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (174, N'RCM', N'Motor ', N'Temperature measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (175, N'RCM', N'Motor ', N'Vibration measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (176, N'RCM', N'Motor Control Center', N'Breaker Function test (if needed)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (177, N'RCM', N'Motor Control Center', N'Check & record volt, current, cos ? & power', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (178, N'RCM', N'Motor Control Center', N'Check all pilot lights, replace lamps and damaged lenses as necessary', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (179, N'RCM', N'Motor Control Center', N'Check cable Connection power & control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (180, N'RCM', N'Motor Control Center', N'Check grounding and bonding', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (181, N'RCM', N'Motor Control Center', N'Check locking or interlocking devices for proper working condition', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (182, N'RCM', N'Motor Control Center', N'Cleaning panel', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (183, N'RCM', N'Motor Control Center', N'Grounding & bonding measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (184, N'RCM', N'Motor Control Center', N'Insulation Resistance Measurement (if needed)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (185, N'RCM', N'Motor Control Center', N'Protective relay Functional test (if needed)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (186, N'RCM', N'Motor Control Center', N'Thermographic Measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (187, N'RCM', N'Motor Operated Valve', N'Check connection cable and panel control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (188, N'RCM', N'Motor Operated Valve', N'Check MOV', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (189, N'RCM', N'Motor Operated Valve', N'Cleaning  MOV', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (190, N'RCM', N'Motor Operated Valve', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (191, N'RCM', N'Motor Operated Valve', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (192, N'RCM', N'On/OFF Valve', N'Check connection cable and panel control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (193, N'RCM', N'On/OFF Valve', N'Check On/OFF Valve', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (194, N'RCM', N'On/OFF Valve', N'Cleaning  On/OFF Valve', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (195, N'RCM', N'On/OFF Valve', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (196, N'RCM', N'On/OFF Valve', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (197, N'RCM', N'Panel', N'Check & record volt, current, cos ? & power', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (198, N'RCM', N'Panel', N'Check all pilot lights, replace lamps and damaged lenses as necessary', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (199, N'RCM', N'Panel', N'Check cable Connection power & control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (200, N'RCM', N'Panel', N'Check grounding and bonding', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (201, N'RCM', N'Panel', N'Check locking or interlocking devices for proper working condition', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (202, N'RCM', N'Panel', N'Cleaning panel', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (203, N'RCM', N'Panel', N'Grounding & bonding measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (204, N'RCM', N'Portable Fire Pump', N'Check Pump & Driven', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (205, N'RCM', N'Portable Fire Pump', N'Cleaning Portable fire pump', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (206, N'RCM', N'Portable Fire Pump', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (207, N'RCM', N'Portable Fire Pump', N'start or running ', CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (208, N'RCM', N'Pump', N'Check & Record Discharge Pressure', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (209, N'RCM', N'Pump', N'Check & Record Pressure (pressure indicator)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (210, N'RCM', N'Pump', N'Check all connection & flexible hose or tubing (leak monitoring)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (211, N'RCM', N'Pump', N'Check all connection (leak monitoring)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (212, N'RCM', N'Pump', N'Check Oil Level', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (213, N'RCM', N'Pump', N'Check pump, valve, pressure regulator, and filter air utility. ', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (214, N'RCM', N'Pump', N'Checking valve, motor & pump', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (215, N'RCM', N'Pump', N'Cleaning pump and valve', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (216, N'RCM', N'Pump', N'Cleaning valve, motor & pump', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (217, N'RCM', N'Pump', N'Measure Alignment', CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (218, N'RCM', N'Pump', N'Replace Mechanical Seal', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (219, N'RCM', N'Pump', N'Replace membrane diaphragm', CAST(2.000 AS Decimal(12, 3)), CAST(3.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (220, N'RCM', N'Pump', N'Replace O-ring', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (221, N'RCM', N'Pump', N'Service or Overhaul', CAST(2.000 AS Decimal(12, 3)), CAST(24.000 AS Decimal(12, 3)), CAST(48.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (222, N'RCM', N'Pump', N'Start or running', CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (223, N'RCM', N'Shutdown & Control valve', N'apply grease for steam (Actuators if any)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (224, N'RCM', N'Shutdown & Control valve', N'Check & compare local position display with DCS if any', CAST(2.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (225, N'RCM', N'Shutdown & Control valve', N'Check and record pressure', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (226, N'RCM', N'Shutdown & Control valve', N'Check connection cable and panel control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (227, N'RCM', N'Shutdown & Control valve', N'Check connection valve  & Tubing air instrument (leak monitoring) or Power', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (228, N'RCM', N'Shutdown & Control valve', N'check feedback indicator, cable signal, and solenoid valve  if any', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (229, N'RCM', N'Shutdown & Control valve', N'Check Valve', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (230, N'RCM', N'Shutdown & Control valve', N'Cleaning  Valve', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (231, N'RCM', N'Shutdown & Control valve', N'Perform stroke test valve (function test)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (232, N'RCM', N'Shutdown & Control valve', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (233, N'RCM', N'Shutdown & Control valve', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (234, N'RCM', N'Shutdown & Control valve', N'Test signal cable and instrument cable (IJB)', CAST(2.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (235, N'RCM', N'Solenoid Valve', N'Check cable Connection power & control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (236, N'RCM', N'Solenoid Valve', N'Check Solenoid Valve', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (237, N'RCM', N'Solenoid Valve', N'Cleaning Solenoid Valve', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (238, N'RCM', N'Solenoid Valve', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (239, N'RCM', N'Solenoid Valve', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (240, N'RCM', N'Solenoid Valve', N'Test signal cable and instrument cable (IJB)', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (241, N'RCM', N'Switchgear', N'Breaker Function test (if needed)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (242, N'RCM', N'Switchgear', N'Check & record volt, current, cos ? & power', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (243, N'RCM', N'Switchgear', N'Check all pilot lights, replace lamps and damaged lenses as necessary', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (244, N'RCM', N'Switchgear', N'Check cable Connection power & control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (245, N'RCM', N'Switchgear', N'Check grounding and bonding', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (246, N'RCM', N'Switchgear', N'Check locking or interlocking devices for proper working condition', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (247, N'RCM', N'Switchgear', N'Cleaning panel', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (248, N'RCM', N'Switchgear', N'Grounding & bonding measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (249, N'RCM', N'Switchgear', N'Insulation Resistance Measurement (if needed)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (250, N'RCM', N'Switchgear', N'Protective relay Functional test (if needed)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (251, N'RCM', N'Switchgear', N'Thermographic Measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (252, N'RCM', N'Transformer', N'Check & Record Oil Level', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (253, N'RCM', N'Transformer', N'Check & Record Transformer & Oil Temperature', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (254, N'RCM', N'Transformer', N'Check and Record LV & HV Voltage and Current ', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (255, N'RCM', N'Transformer', N'Check Cable Connection, Panel, Bushing & Tap Changer', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (256, N'RCM', N'Transformer', N'Check control system', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (257, N'RCM', N'Transformer', N'Check Grounding and Bonding', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (258, N'RCM', N'Transformer', N'Check Leaking (Leaking Monitor)', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (259, N'RCM', N'Transformer', N'Cleaning Transformer & Panel', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (260, N'RCM', N'Transformer', N'Function test (if needed)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (261, N'RCM', N'Transformer', N'Grounding & bonding measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (262, N'RCM', N'Transformer', N'Insulation Resistance Measurement (if needed)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (263, N'RCM', N'Transformer', N'Oil Analysis (if needed)', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (264, N'RCM', N'Transformer', N'PF & CAP (tangen delta) Measurement (if needed)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (265, N'RCM', N'Transformer', N'Polarization Index Measurement (if needed)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (266, N'RCM', N'Transformer', N'Winding Resistance Measurement (if needed)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (267, N'RCM', N'Transmitter', N'Calibration sensor or transmitter', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (268, N'RCM', N'Transmitter', N'Check connection signal cable and control panel', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (269, N'RCM', N'Transmitter', N'Check Transmitter', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (270, N'RCM', N'Transmitter', N'Cleaning Transmitter', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (271, N'RCM', N'Transmitter', N'Grounding & bonding measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (272, N'RCM', N'Transmitter', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (273, N'RCM', N'Transmitter', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(6.000 AS Decimal(12, 3)), CAST(12.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (274, N'RCM', N'Transmitter', N'Test & record signal cable result', CAST(2.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (275, N'RCM', N'UPS', N'Check and Record volt, ampere, temperature and all indicator UPS', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (276, N'RCM', N'UPS', N'Check connection cable, retorque and panel control', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (277, N'RCM', N'UPS', N'Check Grounding and Bonding', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (278, N'RCM', N'UPS', N'Check UPS', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (279, N'RCM', N'UPS', N'Cleaning UPS', CAST(1.000 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)), CAST(0.500 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (280, N'RCM', N'UPS', N'Function test (if needed)', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (281, N'RCM', N'UPS', N'Grounding & bonding measurement', CAST(1.000 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)), CAST(0.250 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (282, N'RCM', N'UPS', N'Measurement & record temperature main part ', CAST(2.000 AS Decimal(12, 3)), CAST(1.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (283, N'RCM', N'UPS', N'Replacement part', CAST(2.000 AS Decimal(12, 3)), CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)))
GO
INSERT [dbo].[ManHours] ([ID], [AssetType], [AssetSubType], [InspectionScope], [NumberOfCapacities], [Duration], [Work]) VALUES (284, N'RCM', N'UPS', N'Service', CAST(2.000 AS Decimal(12, 3)), CAST(4.000 AS Decimal(12, 3)), CAST(8.000 AS Decimal(12, 3)))
GO
SET IDENTITY_INSERT [dbo].[ManHours] OFF
GO
