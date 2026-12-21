BEGIN TRANSACTION;
IF SCHEMA_ID(N'vehicles') IS NULL EXEC(N'CREATE SCHEMA [vehicles];');

CREATE TABLE [vehicles].[VehicleMakes] (
    [Id] uniqueidentifier NOT NULL,
    [NameAr] nvarchar(50) NOT NULL,
    [NameEn] nvarchar(50) NOT NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_VehicleMakes] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_VehicleMakes_NameAr_NotEmpty] CHECK (LEN(TRIM([NameAr])) > 0),
    CONSTRAINT [CK_VehicleMakes_NameEn_NotEmpty] CHECK (LEN(TRIM([NameEn])) > 0)
);

CREATE TABLE [vehicles].[VehicleModels] (
    [Id] uniqueidentifier NOT NULL,
    [MakeId] uniqueidentifier NOT NULL,
    [NameAr] nvarchar(50) NOT NULL,
    [NameEn] nvarchar(50) NOT NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_VehicleModels] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_VehicleModels_NameAr_NotEmpty] CHECK (LEN(TRIM([NameAr])) > 0),
    CONSTRAINT [CK_VehicleModels_NameEn_NotEmpty] CHECK (LEN(TRIM([NameEn])) > 0),
    CONSTRAINT [FK_VehicleModels_VehicleMakes_MakeId] FOREIGN KEY ([MakeId]) REFERENCES [vehicles].[VehicleMakes] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [vehicles].[Vehicles] (
    [Id] uniqueidentifier NOT NULL,
    [Status] varchar(50) NOT NULL CONSTRAINT [DF_Vehicles_Status] DEFAULT 'Active',
    [MarkedSoldAt] datetime2(3) NULL,
    [TransferCodeHash] varchar(128) NULL,
    [TransferCodeExpiresAt] datetime2(3) NULL,
    [SaleExpiredNoticeAt] datetime2(3) NULL,
    [MakeId] uniqueidentifier NULL,
    [MakeOtherName] nvarchar(50) NULL,
    [ModelId] uniqueidentifier NULL,
    [ModelOtherName] nvarchar(50) NULL,
    [ModelYear] smallint NOT NULL,
    [PlateLetters] nvarchar(3) COLLATE Arabic_100_BIN2 NOT NULL,
    [PlateDigits] varchar(4) NOT NULL,
    [Color] varchar(50) NULL,
    [ColorOtherName] nvarchar(30) NULL,
    [Nickname] nvarchar(30) NULL,
    [Vin] varchar(17) NULL,
    [OdometerKm] int NULL,
    [EngineType] varchar(50) NULL,
    [FuelGrade] varchar(50) NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_Vehicles] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Vehicles_Color] CHECK ([Color] IS NULL OR [Color] IN ('White','Black','Silver','Grey','Red','Blue','Green','Brown','Beige','Gold','Yellow','Orange','Other')),
    CONSTRAINT [CK_Vehicles_ColorOther_Consistent] CHECK (([Color] = 'Other' AND [ColorOtherName] IS NOT NULL) OR (([Color] IS NULL OR [Color] <> 'Other') AND [ColorOtherName] IS NULL)),
    CONSTRAINT [CK_Vehicles_ColorOtherName_Length] CHECK ([ColorOtherName] IS NULL OR LEN(TRIM([ColorOtherName])) >= 2),
    CONSTRAINT [CK_Vehicles_EngineType] CHECK ([EngineType] IS NULL OR [EngineType] IN ('Petrol','Diesel','Hybrid','Electric')),
    CONSTRAINT [CK_Vehicles_FuelGrade] CHECK ([FuelGrade] IS NULL OR [FuelGrade] IN ('Octane91','Octane95')),
    CONSTRAINT [CK_Vehicles_FuelGrade_RequiresPetrolOrHybrid] CHECK ([FuelGrade] IS NULL OR [EngineType] IN ('Petrol','Hybrid')),
    CONSTRAINT [CK_Vehicles_Make_OneOf] CHECK (([MakeId] IS NOT NULL AND [MakeOtherName] IS NULL) OR ([MakeId] IS NULL AND [MakeOtherName] IS NOT NULL)),
    CONSTRAINT [CK_Vehicles_MakeOtherName_Length] CHECK ([MakeOtherName] IS NULL OR LEN(TRIM([MakeOtherName])) >= 2),
    CONSTRAINT [CK_Vehicles_MarkedSoldAt_Consistent] CHECK (([Status] = 'Sold' AND [MarkedSoldAt] IS NOT NULL AND [TransferCodeHash] IS NOT NULL AND [TransferCodeExpiresAt] IS NOT NULL) OR ([Status] = 'Active' AND [MarkedSoldAt] IS NULL AND [TransferCodeHash] IS NULL AND [TransferCodeExpiresAt] IS NULL)),
    CONSTRAINT [CK_Vehicles_Model_OneOf] CHECK (([ModelId] IS NOT NULL AND [ModelOtherName] IS NULL) OR ([ModelId] IS NULL AND [ModelOtherName] IS NOT NULL)),
    CONSTRAINT [CK_Vehicles_ModelOtherName_NotEmpty] CHECK ([ModelOtherName] IS NULL OR LEN(TRIM([ModelOtherName])) >= 1),
    CONSTRAINT [CK_Vehicles_ModelYear_Range] CHECK ([ModelYear] >= 1950 AND [ModelYear] <= YEAR(SYSUTCDATETIME()) + 1),
    CONSTRAINT [CK_Vehicles_Nickname_NotEmpty] CHECK ([Nickname] IS NULL OR LEN(TRIM([Nickname])) >= 1),
    CONSTRAINT [CK_Vehicles_OdometerKm_Range] CHECK ([OdometerKm] IS NULL OR [OdometerKm] BETWEEN 0 AND 2000000),
    CONSTRAINT [CK_Vehicles_OtherMake_HasOtherModel] CHECK ([MakeOtherName] IS NULL OR [ModelId] IS NULL),
    CONSTRAINT [CK_Vehicles_PlateDigits_Format] CHECK (LEN([PlateDigits]) BETWEEN 1 AND 4 AND [PlateDigits] NOT LIKE '%[^0-9]%' AND [PlateDigits] NOT LIKE '0%'),
    CONSTRAINT [CK_Vehicles_PlateLetters_Format] CHECK (LEN([PlateLetters]) BETWEEN 1 AND 3 AND [PlateLetters] NOT LIKE N'%[^ابحدرسصطعقكلمنهوى]%'),
    CONSTRAINT [CK_Vehicles_SaleExpiredNotice_RequiresActive] CHECK ([SaleExpiredNoticeAt] IS NULL OR [Status] = 'Active'),
    CONSTRAINT [CK_Vehicles_Status] CHECK ([Status] IN ('Active','Sold')),
    CONSTRAINT [CK_Vehicles_TransferCodeExpiresAt_AfterMarkedSold] CHECK ([TransferCodeExpiresAt] IS NULL OR [TransferCodeExpiresAt] > [MarkedSoldAt]),
    CONSTRAINT [CK_Vehicles_Vin_Format] CHECK ([Vin] IS NULL OR (LEN([Vin]) = 17 AND [Vin] NOT LIKE '%[^A-HJ-NPR-Z0-9]%' COLLATE Latin1_General_BIN)),
    CONSTRAINT [FK_Vehicles_VehicleMakes_MakeId] FOREIGN KEY ([MakeId]) REFERENCES [vehicles].[VehicleMakes] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Vehicles_VehicleModels_ModelId] FOREIGN KEY ([ModelId]) REFERENCES [vehicles].[VehicleModels] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [vehicles].[TransferCodeFailedAttempts] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [VehicleId] uniqueidentifier NOT NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_TransferCodeFailedAttempts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TransferCodeFailedAttempts_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [users].[Users] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_TransferCodeFailedAttempts_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [vehicles].[Vehicles] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [vehicles].[VehicleOwnerships] (
    [Id] uniqueidentifier NOT NULL,
    [VehicleId] uniqueidentifier NOT NULL,
    [OwnerUserId] uniqueidentifier NOT NULL,
    [EndedAt] datetime2(3) NULL,
    [EndReason] varchar(50) NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_VehicleOwnerships] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_VehicleOwnerships_End_Consistent] CHECK (([EndedAt] IS NULL AND [EndReason] IS NULL) OR ([EndedAt] IS NOT NULL AND [EndReason] IS NOT NULL)),
    CONSTRAINT [CK_VehicleOwnerships_EndReason] CHECK ([EndReason] IS NULL OR [EndReason] IN ('Sold','Deleted')),
    CONSTRAINT [FK_VehicleOwnerships_Users_OwnerUserId] FOREIGN KEY ([OwnerUserId]) REFERENCES [users].[Users] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_VehicleOwnerships_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [vehicles].[Vehicles] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [vehicles].[SoldVehicleCopies] (
    [Id] uniqueidentifier NOT NULL,
    [VehicleOwnershipId] uniqueidentifier NOT NULL,
    [OwnerUserId] uniqueidentifier NOT NULL,
    [MarkedSoldAt] datetime2(3) NOT NULL,
    [MakeId] uniqueidentifier NULL,
    [MakeOtherName] nvarchar(50) NULL,
    [ModelId] uniqueidentifier NULL,
    [ModelOtherName] nvarchar(50) NULL,
    [ModelYear] smallint NOT NULL,
    [PlateLetters] nvarchar(3) COLLATE Arabic_100_BIN2 NOT NULL,
    [PlateDigits] varchar(4) NOT NULL,
    [Color] varchar(50) NULL,
    [ColorOtherName] nvarchar(30) NULL,
    [Nickname] nvarchar(30) NULL,
    [Vin] varchar(17) NULL,
    [OdometerKm] int NULL,
    [EngineType] varchar(50) NULL,
    [FuelGrade] varchar(50) NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_SoldVehicleCopies] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_SoldVehicleCopies_Color] CHECK ([Color] IS NULL OR [Color] IN ('White','Black','Silver','Grey','Red','Blue','Green','Brown','Beige','Gold','Yellow','Orange','Other')),
    CONSTRAINT [CK_SoldVehicleCopies_ColorOther_Consistent] CHECK (([Color] = 'Other' AND [ColorOtherName] IS NOT NULL) OR (([Color] IS NULL OR [Color] <> 'Other') AND [ColorOtherName] IS NULL)),
    CONSTRAINT [CK_SoldVehicleCopies_ColorOtherName_Length] CHECK ([ColorOtherName] IS NULL OR LEN(TRIM([ColorOtherName])) >= 2),
    CONSTRAINT [CK_SoldVehicleCopies_EngineType] CHECK ([EngineType] IS NULL OR [EngineType] IN ('Petrol','Diesel','Hybrid','Electric')),
    CONSTRAINT [CK_SoldVehicleCopies_FuelGrade] CHECK ([FuelGrade] IS NULL OR [FuelGrade] IN ('Octane91','Octane95')),
    CONSTRAINT [CK_SoldVehicleCopies_FuelGrade_RequiresPetrolOrHybrid] CHECK ([FuelGrade] IS NULL OR [EngineType] IN ('Petrol','Hybrid')),
    CONSTRAINT [CK_SoldVehicleCopies_Make_OneOf] CHECK (([MakeId] IS NOT NULL AND [MakeOtherName] IS NULL) OR ([MakeId] IS NULL AND [MakeOtherName] IS NOT NULL)),
    CONSTRAINT [CK_SoldVehicleCopies_MakeOtherName_Length] CHECK ([MakeOtherName] IS NULL OR LEN(TRIM([MakeOtherName])) >= 2),
    CONSTRAINT [CK_SoldVehicleCopies_Model_OneOf] CHECK (([ModelId] IS NOT NULL AND [ModelOtherName] IS NULL) OR ([ModelId] IS NULL AND [ModelOtherName] IS NOT NULL)),
    CONSTRAINT [CK_SoldVehicleCopies_ModelOtherName_NotEmpty] CHECK ([ModelOtherName] IS NULL OR LEN(TRIM([ModelOtherName])) >= 1),
    CONSTRAINT [CK_SoldVehicleCopies_ModelYear_Range] CHECK ([ModelYear] >= 1950),
    CONSTRAINT [CK_SoldVehicleCopies_Nickname_NotEmpty] CHECK ([Nickname] IS NULL OR LEN(TRIM([Nickname])) >= 1),
    CONSTRAINT [CK_SoldVehicleCopies_OdometerKm_Range] CHECK ([OdometerKm] IS NULL OR [OdometerKm] BETWEEN 0 AND 2000000),
    CONSTRAINT [CK_SoldVehicleCopies_OtherMake_HasOtherModel] CHECK ([MakeOtherName] IS NULL OR [ModelId] IS NULL),
    CONSTRAINT [CK_SoldVehicleCopies_PlateDigits_Format] CHECK (LEN([PlateDigits]) BETWEEN 1 AND 4 AND [PlateDigits] NOT LIKE '%[^0-9]%' AND [PlateDigits] NOT LIKE '0%'),
    CONSTRAINT [CK_SoldVehicleCopies_PlateLetters_Format] CHECK (LEN([PlateLetters]) BETWEEN 1 AND 3 AND [PlateLetters] NOT LIKE N'%[^ابحدرسصطعقكلمنهوى]%'),
    CONSTRAINT [CK_SoldVehicleCopies_Vin_Format] CHECK ([Vin] IS NULL OR (LEN([Vin]) = 17 AND [Vin] NOT LIKE '%[^A-HJ-NPR-Z0-9]%' COLLATE Latin1_General_BIN)),
    CONSTRAINT [FK_SoldVehicleCopies_Users_OwnerUserId] FOREIGN KEY ([OwnerUserId]) REFERENCES [users].[Users] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SoldVehicleCopies_VehicleMakes_MakeId] FOREIGN KEY ([MakeId]) REFERENCES [vehicles].[VehicleMakes] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SoldVehicleCopies_VehicleModels_ModelId] FOREIGN KEY ([ModelId]) REFERENCES [vehicles].[VehicleModels] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SoldVehicleCopies_VehicleOwnerships_VehicleOwnershipId] FOREIGN KEY ([VehicleOwnershipId]) REFERENCES [vehicles].[VehicleOwnerships] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_SoldVehicleCopies_MakeId] ON [vehicles].[SoldVehicleCopies] ([MakeId]);

CREATE INDEX [IX_SoldVehicleCopies_ModelId] ON [vehicles].[SoldVehicleCopies] ([ModelId]);

CREATE INDEX [IX_SoldVehicleCopies_OwnerUserId_MarkedSoldAt] ON [vehicles].[SoldVehicleCopies] ([OwnerUserId], [MarkedSoldAt] DESC) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_SoldVehicleCopies_VehicleOwnershipId] ON [vehicles].[SoldVehicleCopies] ([VehicleOwnershipId]);

CREATE INDEX [IX_TransferCodeFailedAttempts_UserId_VehicleId_CreatedAt] ON [vehicles].[TransferCodeFailedAttempts] ([UserId], [VehicleId], [CreatedAt] DESC) WHERE [DeletedAt] IS NULL;

CREATE INDEX [IX_TransferCodeFailedAttempts_VehicleId] ON [vehicles].[TransferCodeFailedAttempts] ([VehicleId]);

CREATE UNIQUE INDEX [UX_VehicleMakes_NameAr] ON [vehicles].[VehicleMakes] ([NameAr]) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_VehicleMakes_NameEn] ON [vehicles].[VehicleMakes] ([NameEn]) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_VehicleModels_MakeId_NameAr] ON [vehicles].[VehicleModels] ([MakeId], [NameAr]) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_VehicleModels_MakeId_NameEn] ON [vehicles].[VehicleModels] ([MakeId], [NameEn]) WHERE [DeletedAt] IS NULL;

CREATE INDEX [IX_VehicleOwnerships_OwnerUserId_Current] ON [vehicles].[VehicleOwnerships] ([OwnerUserId], [CreatedAt] DESC) WHERE [EndedAt] IS NULL AND [DeletedAt] IS NULL;

CREATE INDEX [IX_VehicleOwnerships_VehicleId] ON [vehicles].[VehicleOwnerships] ([VehicleId], [CreatedAt]) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_VehicleOwnerships_VehicleId_Current] ON [vehicles].[VehicleOwnerships] ([VehicleId]) WHERE [EndedAt] IS NULL AND [DeletedAt] IS NULL;

CREATE INDEX [IX_Vehicles_MakeId] ON [vehicles].[Vehicles] ([MakeId]);

CREATE INDEX [IX_Vehicles_ModelId] ON [vehicles].[Vehicles] ([ModelId]);

CREATE UNIQUE INDEX [UX_Vehicles_Plate] ON [vehicles].[Vehicles] ([PlateLetters], [PlateDigits]) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_Vehicles_TransferCodeHash] ON [vehicles].[Vehicles] ([TransferCodeHash]) WHERE [TransferCodeHash] IS NOT NULL AND [DeletedAt] IS NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221152616_CreateVehiclesSchema', N'10.0.16');

COMMIT;
GO

