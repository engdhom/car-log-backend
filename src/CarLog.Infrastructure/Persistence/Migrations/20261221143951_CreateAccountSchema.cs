using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLog.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateAccountSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Database collation (standards 9.2); ALTER DATABASE cannot run inside the migration transaction
            migrationBuilder.Sql(
                "IF CONVERT(nvarchar(128), DATABASEPROPERTYEX(DB_NAME(), 'Collation')) <> N'Arabic_100_CI_AS_SC_UTF8' " +
                "EXEC(N'ALTER DATABASE CURRENT COLLATE Arabic_100_CI_AS_SC_UTF8');",
                suppressTransaction: true);

            migrationBuilder.EnsureSchema(
                name: "locations");

            migrationBuilder.EnsureSchema(
                name: "users");

            migrationBuilder.EnsureSchema(
                name: "legal");

            migrationBuilder.CreateTable(
                name: "Countries",
                schema: "locations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsoCode = table.Column<string>(type: "char(2)", unicode: false, fixedLength: true, maxLength: 2, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                    table.CheckConstraint("CK_Countries_IsoCode_Format", "[IsoCode] LIKE '[A-Z][A-Z]' COLLATE Latin1_General_BIN");
                    table.CheckConstraint("CK_Countries_NameAr_NotEmpty", "LEN(TRIM([NameAr])) > 0");
                    table.CheckConstraint("CK_Countries_NameEn_NotEmpty", "LEN(TRIM([NameEn])) > 0");
                });

            migrationBuilder.CreateTable(
                name: "FailedSignInAttempts",
                schema: "users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ClearedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FailedSignInAttempts", x => x.Id);
                    table.CheckConstraint("CK_FailedSignInAttempts_Email_NotEmpty", "LEN([Email]) > 0");
                });

            migrationBuilder.CreateTable(
                name: "LegalDocuments",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LegalDocuments", x => x.Id);
                    table.CheckConstraint("CK_LegalDocuments_Content_NotEmpty", "LEN(TRIM([Content])) > 0");
                    table.CheckConstraint("CK_LegalDocuments_Kind", "[Kind] IN ('Terms','Privacy')");
                    table.CheckConstraint("CK_LegalDocuments_Version_Positive", "[Version] >= 1");
                });

            migrationBuilder.CreateTable(
                name: "Regions",
                schema: "locations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Regions", x => x.Id);
                    table.CheckConstraint("CK_Regions_NameAr_NotEmpty", "LEN(TRIM([NameAr])) > 0");
                    table.CheckConstraint("CK_Regions_NameEn_NotEmpty", "LEN(TRIM([NameEn])) > 0");
                    table.ForeignKey(
                        name: "FK_Regions_Countries_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "locations",
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                schema: "locations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RegionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                    table.CheckConstraint("CK_Cities_NameAr_NotEmpty", "LEN(TRIM([NameAr])) > 0");
                    table.CheckConstraint("CK_Cities_NameEn_NotEmpty", "LEN(TRIM([NameEn])) > 0");
                    table.ForeignKey(
                        name: "FK_Cities_Regions_RegionId",
                        column: x => x.RegionId,
                        principalSchema: "locations",
                        principalTable: "Regions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    EmailConfirmedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    PasswordHash = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: false),
                    PhoneNumber = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    Gender = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    CountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RegionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CityId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.CheckConstraint("CK_Users_City_RequiresRegion", "[CityId] IS NULL OR [RegionId] IS NOT NULL");
                    table.CheckConstraint("CK_Users_Email_Format", "[Email] LIKE '%_@_%._%' AND [Email] NOT LIKE '% %'");
                    table.CheckConstraint("CK_Users_FullName_Length", "LEN(TRIM([FullName])) >= 2");
                    table.CheckConstraint("CK_Users_Gender", "[Gender] IS NULL OR [Gender] IN ('Male','Female')");
                    table.CheckConstraint("CK_Users_PasswordHash_NotEmpty", "LEN([PasswordHash]) > 0");
                    table.CheckConstraint("CK_Users_PhoneNumber_Format", "[PhoneNumber] IS NULL OR ([PhoneNumber] LIKE '+[1-9]%' AND [PhoneNumber] NOT LIKE '+%[^0-9]%' AND LEN([PhoneNumber]) BETWEEN 8 AND 16)");
                    table.CheckConstraint("CK_Users_Region_RequiresCountry", "[RegionId] IS NULL OR [CountryId] IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_Users_Cities_CityId",
                        column: x => x.CityId,
                        principalSchema: "locations",
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Users_Countries_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "locations",
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Users_Regions_RegionId",
                        column: x => x.RegionId,
                        principalSchema: "locations",
                        principalTable: "Regions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LegalDocumentAcceptances",
                schema: "legal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LegalDocumentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LegalDocumentAcceptances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LegalDocumentAcceptances_LegalDocuments_LegalDocumentId",
                        column: x => x.LegalDocumentId,
                        principalSchema: "legal",
                        principalTable: "LegalDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LegalDocumentAcceptances_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "users",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OneTimeCodes",
                schema: "users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Purpose = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    CodeHash = table.Column<string>(type: "varchar(128)", unicode: false, maxLength: 128, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    FailedAttemptCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                        .Annotation("Relational:DefaultConstraintName", "DF_OneTimeCodes_FailedAttemptCount"),
                    ConsumedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    RevokedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    RevocationReason = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OneTimeCodes", x => x.Id);
                    table.CheckConstraint("CK_OneTimeCodes_CodeHash_NotEmpty", "LEN([CodeHash]) > 0");
                    table.CheckConstraint("CK_OneTimeCodes_ConsumedOrRevoked", "[ConsumedAt] IS NULL OR [RevokedAt] IS NULL");
                    table.CheckConstraint("CK_OneTimeCodes_ExpiresAt_AfterCreatedAt", "[ExpiresAt] > [CreatedAt]");
                    table.CheckConstraint("CK_OneTimeCodes_FailedAttemptCount_Range", "[FailedAttemptCount] BETWEEN 0 AND 5");
                    table.CheckConstraint("CK_OneTimeCodes_Purpose", "[Purpose] IN ('EmailConfirmation','PasswordReset')");
                    table.CheckConstraint("CK_OneTimeCodes_Revocation_Consistent", "([RevokedAt] IS NULL AND [RevocationReason] IS NULL) OR ([RevokedAt] IS NOT NULL AND [RevocationReason] IS NOT NULL)");
                    table.CheckConstraint("CK_OneTimeCodes_RevocationReason", "[RevocationReason] IS NULL OR [RevocationReason] IN ('ReplacedByNewCode','TooManyAttempts')");
                    table.ForeignKey(
                        name: "FK_OneTimeCodes_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "users",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                schema: "users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FamilyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TokenHash = table.Column<string>(type: "varchar(128)", unicode: false, maxLength: 128, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    ReplacedByTokenId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RevokedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    RevocationReason = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.CheckConstraint("CK_RefreshTokens_ExpiresAt_AfterCreatedAt", "[ExpiresAt] > [CreatedAt]");
                    table.CheckConstraint("CK_RefreshTokens_Replacement_Consistent", "[ReplacedByTokenId] IS NULL OR [RevocationReason] = 'Rotated'");
                    table.CheckConstraint("CK_RefreshTokens_Revocation_Consistent", "([RevokedAt] IS NULL AND [RevocationReason] IS NULL) OR ([RevokedAt] IS NOT NULL AND [RevocationReason] IS NOT NULL)");
                    table.CheckConstraint("CK_RefreshTokens_RevocationReason", "[RevocationReason] IS NULL OR [RevocationReason] IN ('Rotated','SignedOut','PasswordReset','ReuseDetected')");
                    table.CheckConstraint("CK_RefreshTokens_TokenHash_NotEmpty", "LEN([TokenHash]) > 0");
                    table.ForeignKey(
                        name: "FK_RefreshTokens_RefreshTokens_ReplacedByTokenId",
                        column: x => x.ReplacedByTokenId,
                        principalSchema: "users",
                        principalTable: "RefreshTokens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "users",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "UX_Cities_RegionId_NameAr",
                schema: "locations",
                table: "Cities",
                columns: new[] { "RegionId", "NameAr" },
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Cities_RegionId_NameEn",
                schema: "locations",
                table: "Cities",
                columns: new[] { "RegionId", "NameEn" },
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Countries_IsoCode",
                schema: "locations",
                table: "Countries",
                column: "IsoCode",
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Countries_NameAr",
                schema: "locations",
                table: "Countries",
                column: "NameAr",
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Countries_NameEn",
                schema: "locations",
                table: "Countries",
                column: "NameEn",
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FailedSignInAttempts_Email_CreatedAt",
                schema: "users",
                table: "FailedSignInAttempts",
                columns: new[] { "Email", "CreatedAt" },
                descending: new[] { false, true },
                filter: "[ClearedAt] IS NULL AND [DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LegalDocumentAcceptances_LegalDocumentId",
                schema: "legal",
                table: "LegalDocumentAcceptances",
                column: "LegalDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_LegalDocumentAcceptances_UserId_LegalDocumentId",
                schema: "legal",
                table: "LegalDocumentAcceptances",
                columns: new[] { "UserId", "LegalDocumentId" },
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LegalDocuments_Kind_PublishedAt",
                schema: "legal",
                table: "LegalDocuments",
                columns: new[] { "Kind", "PublishedAt" },
                descending: new[] { false, true },
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_LegalDocuments_Kind_Version",
                schema: "legal",
                table: "LegalDocuments",
                columns: new[] { "Kind", "Version" },
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OneTimeCodes_UserId_Purpose_CreatedAt",
                schema: "users",
                table: "OneTimeCodes",
                columns: new[] { "UserId", "Purpose", "CreatedAt" },
                descending: new[] { false, false, true },
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_OneTimeCodes_UserId_Purpose_Active",
                schema: "users",
                table: "OneTimeCodes",
                columns: new[] { "UserId", "Purpose" },
                unique: true,
                filter: "[ConsumedAt] IS NULL AND [RevokedAt] IS NULL AND [DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_FamilyId_Active",
                schema: "users",
                table: "RefreshTokens",
                column: "FamilyId",
                filter: "[RevokedAt] IS NULL AND [DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId_Active",
                schema: "users",
                table: "RefreshTokens",
                column: "UserId",
                filter: "[RevokedAt] IS NULL AND [DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_RefreshTokens_ReplacedByTokenId",
                schema: "users",
                table: "RefreshTokens",
                column: "ReplacedByTokenId",
                unique: true,
                filter: "[ReplacedByTokenId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_RefreshTokens_TokenHash",
                schema: "users",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Regions_CountryId_NameAr",
                schema: "locations",
                table: "Regions",
                columns: new[] { "CountryId", "NameAr" },
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Regions_CountryId_NameEn",
                schema: "locations",
                table: "Regions",
                columns: new[] { "CountryId", "NameEn" },
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CityId",
                schema: "users",
                table: "Users",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CountryId",
                schema: "users",
                table: "Users",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RegionId",
                schema: "users",
                table: "Users",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "UX_Users_Email",
                schema: "users",
                table: "Users",
                column: "Email",
                unique: true,
                filter: "[DeletedAt] IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FailedSignInAttempts",
                schema: "users");

            migrationBuilder.DropTable(
                name: "LegalDocumentAcceptances",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "OneTimeCodes",
                schema: "users");

            migrationBuilder.DropTable(
                name: "RefreshTokens",
                schema: "users");

            migrationBuilder.DropTable(
                name: "LegalDocuments",
                schema: "legal");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "users");

            migrationBuilder.DropTable(
                name: "Cities",
                schema: "locations");

            migrationBuilder.DropTable(
                name: "Regions",
                schema: "locations");

            migrationBuilder.DropTable(
                name: "Countries",
                schema: "locations");
        }
    }
}
