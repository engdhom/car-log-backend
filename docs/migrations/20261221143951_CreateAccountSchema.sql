IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

IF CONVERT(nvarchar(128), DATABASEPROPERTYEX(DB_NAME(), 'Collation')) <> N'Arabic_100_CI_AS_SC_UTF8' EXEC(N'ALTER DATABASE CURRENT COLLATE Arabic_100_CI_AS_SC_UTF8');
GO

BEGIN TRANSACTION;
IF SCHEMA_ID(N'locations') IS NULL EXEC(N'CREATE SCHEMA [locations];');

IF SCHEMA_ID(N'users') IS NULL EXEC(N'CREATE SCHEMA [users];');

IF SCHEMA_ID(N'legal') IS NULL EXEC(N'CREATE SCHEMA [legal];');

CREATE TABLE [locations].[Countries] (
    [Id] uniqueidentifier NOT NULL,
    [IsoCode] char(2) NOT NULL,
    [NameAr] nvarchar(100) NOT NULL,
    [NameEn] nvarchar(100) NOT NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_Countries] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Countries_IsoCode_Format] CHECK ([IsoCode] LIKE '[A-Z][A-Z]' COLLATE Latin1_General_BIN),
    CONSTRAINT [CK_Countries_NameAr_NotEmpty] CHECK (LEN(TRIM([NameAr])) > 0),
    CONSTRAINT [CK_Countries_NameEn_NotEmpty] CHECK (LEN(TRIM([NameEn])) > 0)
);

CREATE TABLE [users].[FailedSignInAttempts] (
    [Id] uniqueidentifier NOT NULL,
    [Email] nvarchar(256) NOT NULL,
    [ClearedAt] datetime2(3) NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_FailedSignInAttempts] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_FailedSignInAttempts_Email_NotEmpty] CHECK (LEN([Email]) > 0)
);

CREATE TABLE [legal].[LegalDocuments] (
    [Id] uniqueidentifier NOT NULL,
    [Kind] varchar(50) NOT NULL,
    [Version] int NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [PublishedAt] datetime2(3) NOT NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_LegalDocuments] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_LegalDocuments_Content_NotEmpty] CHECK (LEN(TRIM([Content])) > 0),
    CONSTRAINT [CK_LegalDocuments_Kind] CHECK ([Kind] IN ('Terms','Privacy')),
    CONSTRAINT [CK_LegalDocuments_Version_Positive] CHECK ([Version] >= 1)
);

CREATE TABLE [locations].[Regions] (
    [Id] uniqueidentifier NOT NULL,
    [CountryId] uniqueidentifier NOT NULL,
    [NameAr] nvarchar(100) NOT NULL,
    [NameEn] nvarchar(100) NOT NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_Regions] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Regions_NameAr_NotEmpty] CHECK (LEN(TRIM([NameAr])) > 0),
    CONSTRAINT [CK_Regions_NameEn_NotEmpty] CHECK (LEN(TRIM([NameEn])) > 0),
    CONSTRAINT [FK_Regions_Countries_CountryId] FOREIGN KEY ([CountryId]) REFERENCES [locations].[Countries] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [locations].[Cities] (
    [Id] uniqueidentifier NOT NULL,
    [RegionId] uniqueidentifier NOT NULL,
    [NameAr] nvarchar(100) NOT NULL,
    [NameEn] nvarchar(100) NOT NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_Cities] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Cities_NameAr_NotEmpty] CHECK (LEN(TRIM([NameAr])) > 0),
    CONSTRAINT [CK_Cities_NameEn_NotEmpty] CHECK (LEN(TRIM([NameEn])) > 0),
    CONSTRAINT [FK_Cities_Regions_RegionId] FOREIGN KEY ([RegionId]) REFERENCES [locations].[Regions] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [users].[Users] (
    [Id] uniqueidentifier NOT NULL,
    [FullName] nvarchar(100) NOT NULL,
    [Email] nvarchar(256) NOT NULL,
    [EmailConfirmedAt] datetime2(3) NULL,
    [PasswordHash] varchar(256) NOT NULL,
    [PhoneNumber] varchar(20) NULL,
    [Gender] varchar(50) NULL,
    [CountryId] uniqueidentifier NULL,
    [RegionId] uniqueidentifier NULL,
    [CityId] uniqueidentifier NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Users_City_RequiresRegion] CHECK ([CityId] IS NULL OR [RegionId] IS NOT NULL),
    CONSTRAINT [CK_Users_Email_Format] CHECK ([Email] LIKE '%_@_%._%' AND [Email] NOT LIKE '% %'),
    CONSTRAINT [CK_Users_FullName_Length] CHECK (LEN(TRIM([FullName])) >= 2),
    CONSTRAINT [CK_Users_Gender] CHECK ([Gender] IS NULL OR [Gender] IN ('Male','Female')),
    CONSTRAINT [CK_Users_PasswordHash_NotEmpty] CHECK (LEN([PasswordHash]) > 0),
    CONSTRAINT [CK_Users_PhoneNumber_Format] CHECK ([PhoneNumber] IS NULL OR ([PhoneNumber] LIKE '+[1-9]%' AND [PhoneNumber] NOT LIKE '+%[^0-9]%' AND LEN([PhoneNumber]) BETWEEN 8 AND 16)),
    CONSTRAINT [CK_Users_Region_RequiresCountry] CHECK ([RegionId] IS NULL OR [CountryId] IS NOT NULL),
    CONSTRAINT [FK_Users_Cities_CityId] FOREIGN KEY ([CityId]) REFERENCES [locations].[Cities] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Users_Countries_CountryId] FOREIGN KEY ([CountryId]) REFERENCES [locations].[Countries] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Users_Regions_RegionId] FOREIGN KEY ([RegionId]) REFERENCES [locations].[Regions] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [legal].[LegalDocumentAcceptances] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [LegalDocumentId] uniqueidentifier NOT NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_LegalDocumentAcceptances] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_LegalDocumentAcceptances_LegalDocuments_LegalDocumentId] FOREIGN KEY ([LegalDocumentId]) REFERENCES [legal].[LegalDocuments] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_LegalDocumentAcceptances_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [users].[Users] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [users].[OneTimeCodes] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [Purpose] varchar(50) NOT NULL,
    [CodeHash] varchar(128) NOT NULL,
    [ExpiresAt] datetime2(3) NOT NULL,
    [SentAt] datetime2(3) NULL,
    [FailedAttemptCount] int NOT NULL CONSTRAINT [DF_OneTimeCodes_FailedAttemptCount] DEFAULT 0,
    [ConsumedAt] datetime2(3) NULL,
    [RevokedAt] datetime2(3) NULL,
    [RevocationReason] varchar(50) NULL,
    [RowVersion] rowversion NOT NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_OneTimeCodes] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_OneTimeCodes_CodeHash_NotEmpty] CHECK (LEN([CodeHash]) > 0),
    CONSTRAINT [CK_OneTimeCodes_ConsumedOrRevoked] CHECK ([ConsumedAt] IS NULL OR [RevokedAt] IS NULL),
    CONSTRAINT [CK_OneTimeCodes_ExpiresAt_AfterCreatedAt] CHECK ([ExpiresAt] > [CreatedAt]),
    CONSTRAINT [CK_OneTimeCodes_FailedAttemptCount_Range] CHECK ([FailedAttemptCount] BETWEEN 0 AND 5),
    CONSTRAINT [CK_OneTimeCodes_Purpose] CHECK ([Purpose] IN ('EmailConfirmation','PasswordReset')),
    CONSTRAINT [CK_OneTimeCodes_Revocation_Consistent] CHECK (([RevokedAt] IS NULL AND [RevocationReason] IS NULL) OR ([RevokedAt] IS NOT NULL AND [RevocationReason] IS NOT NULL)),
    CONSTRAINT [CK_OneTimeCodes_RevocationReason] CHECK ([RevocationReason] IS NULL OR [RevocationReason] IN ('ReplacedByNewCode','TooManyAttempts')),
    CONSTRAINT [FK_OneTimeCodes_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [users].[Users] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [users].[RefreshTokens] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [FamilyId] uniqueidentifier NOT NULL,
    [TokenHash] varchar(128) NOT NULL,
    [ExpiresAt] datetime2(3) NOT NULL,
    [ReplacedByTokenId] uniqueidentifier NULL,
    [RevokedAt] datetime2(3) NULL,
    [RevocationReason] varchar(50) NULL,
    [RowVersion] rowversion NOT NULL,
    [CreatedAt] datetime2(3) NOT NULL,
    [CreatedBy] uniqueidentifier NULL,
    [UpdatedAt] datetime2(3) NULL,
    [UpdatedBy] uniqueidentifier NULL,
    [DeletedAt] datetime2(3) NULL,
    [DeletedBy] uniqueidentifier NULL,
    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_RefreshTokens_ExpiresAt_AfterCreatedAt] CHECK ([ExpiresAt] > [CreatedAt]),
    CONSTRAINT [CK_RefreshTokens_Replacement_Consistent] CHECK ([ReplacedByTokenId] IS NULL OR [RevocationReason] = 'Rotated'),
    CONSTRAINT [CK_RefreshTokens_Revocation_Consistent] CHECK (([RevokedAt] IS NULL AND [RevocationReason] IS NULL) OR ([RevokedAt] IS NOT NULL AND [RevocationReason] IS NOT NULL)),
    CONSTRAINT [CK_RefreshTokens_RevocationReason] CHECK ([RevocationReason] IS NULL OR [RevocationReason] IN ('Rotated','SignedOut','PasswordReset','ReuseDetected')),
    CONSTRAINT [CK_RefreshTokens_TokenHash_NotEmpty] CHECK (LEN([TokenHash]) > 0),
    CONSTRAINT [FK_RefreshTokens_RefreshTokens_ReplacedByTokenId] FOREIGN KEY ([ReplacedByTokenId]) REFERENCES [users].[RefreshTokens] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_RefreshTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [users].[Users] ([Id]) ON DELETE NO ACTION
);

CREATE UNIQUE INDEX [UX_Cities_RegionId_NameAr] ON [locations].[Cities] ([RegionId], [NameAr]) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_Cities_RegionId_NameEn] ON [locations].[Cities] ([RegionId], [NameEn]) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_Countries_IsoCode] ON [locations].[Countries] ([IsoCode]) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_Countries_NameAr] ON [locations].[Countries] ([NameAr]) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_Countries_NameEn] ON [locations].[Countries] ([NameEn]) WHERE [DeletedAt] IS NULL;

CREATE INDEX [IX_FailedSignInAttempts_Email_CreatedAt] ON [users].[FailedSignInAttempts] ([Email], [CreatedAt] DESC) WHERE [ClearedAt] IS NULL AND [DeletedAt] IS NULL;

CREATE INDEX [IX_LegalDocumentAcceptances_LegalDocumentId] ON [legal].[LegalDocumentAcceptances] ([LegalDocumentId]);

CREATE INDEX [IX_LegalDocumentAcceptances_UserId_LegalDocumentId] ON [legal].[LegalDocumentAcceptances] ([UserId], [LegalDocumentId]) WHERE [DeletedAt] IS NULL;

CREATE INDEX [IX_LegalDocuments_Kind_PublishedAt] ON [legal].[LegalDocuments] ([Kind], [PublishedAt] DESC) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_LegalDocuments_Kind_Version] ON [legal].[LegalDocuments] ([Kind], [Version]) WHERE [DeletedAt] IS NULL;

CREATE INDEX [IX_OneTimeCodes_UserId_Purpose_CreatedAt] ON [users].[OneTimeCodes] ([UserId], [Purpose], [CreatedAt] DESC) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_OneTimeCodes_UserId_Purpose_Active] ON [users].[OneTimeCodes] ([UserId], [Purpose]) WHERE [ConsumedAt] IS NULL AND [RevokedAt] IS NULL AND [DeletedAt] IS NULL;

CREATE INDEX [IX_RefreshTokens_FamilyId_Active] ON [users].[RefreshTokens] ([FamilyId]) WHERE [RevokedAt] IS NULL AND [DeletedAt] IS NULL;

CREATE INDEX [IX_RefreshTokens_UserId_Active] ON [users].[RefreshTokens] ([UserId]) WHERE [RevokedAt] IS NULL AND [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_RefreshTokens_ReplacedByTokenId] ON [users].[RefreshTokens] ([ReplacedByTokenId]) WHERE [ReplacedByTokenId] IS NOT NULL;

CREATE UNIQUE INDEX [UX_RefreshTokens_TokenHash] ON [users].[RefreshTokens] ([TokenHash]) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_Regions_CountryId_NameAr] ON [locations].[Regions] ([CountryId], [NameAr]) WHERE [DeletedAt] IS NULL;

CREATE UNIQUE INDEX [UX_Regions_CountryId_NameEn] ON [locations].[Regions] ([CountryId], [NameEn]) WHERE [DeletedAt] IS NULL;

CREATE INDEX [IX_Users_CityId] ON [users].[Users] ([CityId]);

CREATE INDEX [IX_Users_CountryId] ON [users].[Users] ([CountryId]);

CREATE INDEX [IX_Users_RegionId] ON [users].[Users] ([RegionId]);

CREATE UNIQUE INDEX [UX_Users_Email] ON [users].[Users] ([Email]) WHERE [DeletedAt] IS NULL;

COMMIT;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221143951_CreateAccountSchema', N'10.0.16');
GO

