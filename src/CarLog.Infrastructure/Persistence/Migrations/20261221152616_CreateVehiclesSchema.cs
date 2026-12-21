using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLog.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateVehiclesSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "vehicles");

            migrationBuilder.CreateTable(
                name: "VehicleMakes",
                schema: "vehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleMakes", x => x.Id);
                    table.CheckConstraint("CK_VehicleMakes_NameAr_NotEmpty", "LEN(TRIM([NameAr])) > 0");
                    table.CheckConstraint("CK_VehicleMakes_NameEn_NotEmpty", "LEN(TRIM([NameEn])) > 0");
                });

            migrationBuilder.CreateTable(
                name: "VehicleModels",
                schema: "vehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MakeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleModels", x => x.Id);
                    table.CheckConstraint("CK_VehicleModels_NameAr_NotEmpty", "LEN(TRIM([NameAr])) > 0");
                    table.CheckConstraint("CK_VehicleModels_NameEn_NotEmpty", "LEN(TRIM([NameEn])) > 0");
                    table.ForeignKey(
                        name: "FK_VehicleModels_VehicleMakes_MakeId",
                        column: x => x.MakeId,
                        principalSchema: "vehicles",
                        principalTable: "VehicleMakes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                schema: "vehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false, defaultValue: "Active")
                        .Annotation("Relational:DefaultConstraintName", "DF_Vehicles_Status"),
                    MarkedSoldAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    TransferCodeHash = table.Column<string>(type: "varchar(128)", unicode: false, maxLength: 128, nullable: true),
                    TransferCodeExpiresAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    SaleExpiredNoticeAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    MakeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MakeOtherName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModelOtherName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModelYear = table.Column<short>(type: "smallint", nullable: false),
                    PlateLetters = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false, collation: "Arabic_100_BIN2"),
                    PlateDigits = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: false),
                    Color = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    ColorOtherName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Nickname = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Vin = table.Column<string>(type: "varchar(17)", unicode: false, maxLength: 17, nullable: true),
                    OdometerKm = table.Column<int>(type: "int", nullable: true),
                    EngineType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    FuelGrade = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                    table.CheckConstraint("CK_Vehicles_Color", "[Color] IS NULL OR [Color] IN ('White','Black','Silver','Grey','Red','Blue','Green','Brown','Beige','Gold','Yellow','Orange','Other')");
                    table.CheckConstraint("CK_Vehicles_ColorOther_Consistent", "([Color] = 'Other' AND [ColorOtherName] IS NOT NULL) OR (([Color] IS NULL OR [Color] <> 'Other') AND [ColorOtherName] IS NULL)");
                    table.CheckConstraint("CK_Vehicles_ColorOtherName_Length", "[ColorOtherName] IS NULL OR LEN(TRIM([ColorOtherName])) >= 2");
                    table.CheckConstraint("CK_Vehicles_EngineType", "[EngineType] IS NULL OR [EngineType] IN ('Petrol','Diesel','Hybrid','Electric')");
                    table.CheckConstraint("CK_Vehicles_FuelGrade", "[FuelGrade] IS NULL OR [FuelGrade] IN ('Octane91','Octane95')");
                    table.CheckConstraint("CK_Vehicles_FuelGrade_RequiresPetrolOrHybrid", "[FuelGrade] IS NULL OR [EngineType] IN ('Petrol','Hybrid')");
                    table.CheckConstraint("CK_Vehicles_Make_OneOf", "([MakeId] IS NOT NULL AND [MakeOtherName] IS NULL) OR ([MakeId] IS NULL AND [MakeOtherName] IS NOT NULL)");
                    table.CheckConstraint("CK_Vehicles_MakeOtherName_Length", "[MakeOtherName] IS NULL OR LEN(TRIM([MakeOtherName])) >= 2");
                    table.CheckConstraint("CK_Vehicles_MarkedSoldAt_Consistent", "([Status] = 'Sold' AND [MarkedSoldAt] IS NOT NULL AND [TransferCodeHash] IS NOT NULL AND [TransferCodeExpiresAt] IS NOT NULL) OR ([Status] = 'Active' AND [MarkedSoldAt] IS NULL AND [TransferCodeHash] IS NULL AND [TransferCodeExpiresAt] IS NULL)");
                    table.CheckConstraint("CK_Vehicles_Model_OneOf", "([ModelId] IS NOT NULL AND [ModelOtherName] IS NULL) OR ([ModelId] IS NULL AND [ModelOtherName] IS NOT NULL)");
                    table.CheckConstraint("CK_Vehicles_ModelOtherName_NotEmpty", "[ModelOtherName] IS NULL OR LEN(TRIM([ModelOtherName])) >= 1");
                    table.CheckConstraint("CK_Vehicles_ModelYear_Range", "[ModelYear] >= 1950 AND [ModelYear] <= YEAR(SYSUTCDATETIME()) + 1");
                    table.CheckConstraint("CK_Vehicles_Nickname_NotEmpty", "[Nickname] IS NULL OR LEN(TRIM([Nickname])) >= 1");
                    table.CheckConstraint("CK_Vehicles_OdometerKm_Range", "[OdometerKm] IS NULL OR [OdometerKm] BETWEEN 0 AND 2000000");
                    table.CheckConstraint("CK_Vehicles_OtherMake_HasOtherModel", "[MakeOtherName] IS NULL OR [ModelId] IS NULL");
                    table.CheckConstraint("CK_Vehicles_PlateDigits_Format", "LEN([PlateDigits]) BETWEEN 1 AND 4 AND [PlateDigits] NOT LIKE '%[^0-9]%' AND [PlateDigits] NOT LIKE '0%'");
                    table.CheckConstraint("CK_Vehicles_PlateLetters_Format", "LEN([PlateLetters]) BETWEEN 1 AND 3 AND [PlateLetters] NOT LIKE N'%[^ابحدرسصطعقكلمنهوى]%'");
                    table.CheckConstraint("CK_Vehicles_SaleExpiredNotice_RequiresActive", "[SaleExpiredNoticeAt] IS NULL OR [Status] = 'Active'");
                    table.CheckConstraint("CK_Vehicles_Status", "[Status] IN ('Active','Sold')");
                    table.CheckConstraint("CK_Vehicles_TransferCodeExpiresAt_AfterMarkedSold", "[TransferCodeExpiresAt] IS NULL OR [TransferCodeExpiresAt] > [MarkedSoldAt]");
                    table.CheckConstraint("CK_Vehicles_Vin_Format", "[Vin] IS NULL OR (LEN([Vin]) = 17 AND [Vin] NOT LIKE '%[^A-HJ-NPR-Z0-9]%' COLLATE Latin1_General_BIN)");
                    table.ForeignKey(
                        name: "FK_Vehicles_VehicleMakes_MakeId",
                        column: x => x.MakeId,
                        principalSchema: "vehicles",
                        principalTable: "VehicleMakes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Vehicles_VehicleModels_ModelId",
                        column: x => x.ModelId,
                        principalSchema: "vehicles",
                        principalTable: "VehicleModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TransferCodeFailedAttempts",
                schema: "vehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransferCodeFailedAttempts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransferCodeFailedAttempts_Users_UserId",
                        column: x => x.UserId,
                        principalSchema: "users",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransferCodeFailedAttempts_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "vehicles",
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VehicleOwnerships",
                schema: "vehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    EndReason = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleOwnerships", x => x.Id);
                    table.CheckConstraint("CK_VehicleOwnerships_End_Consistent", "([EndedAt] IS NULL AND [EndReason] IS NULL) OR ([EndedAt] IS NOT NULL AND [EndReason] IS NOT NULL)");
                    table.CheckConstraint("CK_VehicleOwnerships_EndReason", "[EndReason] IS NULL OR [EndReason] IN ('Sold','Deleted')");
                    table.ForeignKey(
                        name: "FK_VehicleOwnerships_Users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "users",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VehicleOwnerships_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "vehicles",
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SoldVehicleCopies",
                schema: "vehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleOwnershipId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MarkedSoldAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    MakeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MakeOtherName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModelId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModelOtherName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModelYear = table.Column<short>(type: "smallint", nullable: false),
                    PlateLetters = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false, collation: "Arabic_100_BIN2"),
                    PlateDigits = table.Column<string>(type: "varchar(4)", unicode: false, maxLength: 4, nullable: false),
                    Color = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    ColorOtherName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Nickname = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Vin = table.Column<string>(type: "varchar(17)", unicode: false, maxLength: 17, nullable: true),
                    OdometerKm = table.Column<int>(type: "int", nullable: true),
                    EngineType = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    FuelGrade = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoldVehicleCopies", x => x.Id);
                    table.CheckConstraint("CK_SoldVehicleCopies_Color", "[Color] IS NULL OR [Color] IN ('White','Black','Silver','Grey','Red','Blue','Green','Brown','Beige','Gold','Yellow','Orange','Other')");
                    table.CheckConstraint("CK_SoldVehicleCopies_ColorOther_Consistent", "([Color] = 'Other' AND [ColorOtherName] IS NOT NULL) OR (([Color] IS NULL OR [Color] <> 'Other') AND [ColorOtherName] IS NULL)");
                    table.CheckConstraint("CK_SoldVehicleCopies_ColorOtherName_Length", "[ColorOtherName] IS NULL OR LEN(TRIM([ColorOtherName])) >= 2");
                    table.CheckConstraint("CK_SoldVehicleCopies_EngineType", "[EngineType] IS NULL OR [EngineType] IN ('Petrol','Diesel','Hybrid','Electric')");
                    table.CheckConstraint("CK_SoldVehicleCopies_FuelGrade", "[FuelGrade] IS NULL OR [FuelGrade] IN ('Octane91','Octane95')");
                    table.CheckConstraint("CK_SoldVehicleCopies_FuelGrade_RequiresPetrolOrHybrid", "[FuelGrade] IS NULL OR [EngineType] IN ('Petrol','Hybrid')");
                    table.CheckConstraint("CK_SoldVehicleCopies_Make_OneOf", "([MakeId] IS NOT NULL AND [MakeOtherName] IS NULL) OR ([MakeId] IS NULL AND [MakeOtherName] IS NOT NULL)");
                    table.CheckConstraint("CK_SoldVehicleCopies_MakeOtherName_Length", "[MakeOtherName] IS NULL OR LEN(TRIM([MakeOtherName])) >= 2");
                    table.CheckConstraint("CK_SoldVehicleCopies_Model_OneOf", "([ModelId] IS NOT NULL AND [ModelOtherName] IS NULL) OR ([ModelId] IS NULL AND [ModelOtherName] IS NOT NULL)");
                    table.CheckConstraint("CK_SoldVehicleCopies_ModelOtherName_NotEmpty", "[ModelOtherName] IS NULL OR LEN(TRIM([ModelOtherName])) >= 1");
                    table.CheckConstraint("CK_SoldVehicleCopies_ModelYear_Range", "[ModelYear] >= 1950");
                    table.CheckConstraint("CK_SoldVehicleCopies_Nickname_NotEmpty", "[Nickname] IS NULL OR LEN(TRIM([Nickname])) >= 1");
                    table.CheckConstraint("CK_SoldVehicleCopies_OdometerKm_Range", "[OdometerKm] IS NULL OR [OdometerKm] BETWEEN 0 AND 2000000");
                    table.CheckConstraint("CK_SoldVehicleCopies_OtherMake_HasOtherModel", "[MakeOtherName] IS NULL OR [ModelId] IS NULL");
                    table.CheckConstraint("CK_SoldVehicleCopies_PlateDigits_Format", "LEN([PlateDigits]) BETWEEN 1 AND 4 AND [PlateDigits] NOT LIKE '%[^0-9]%' AND [PlateDigits] NOT LIKE '0%'");
                    table.CheckConstraint("CK_SoldVehicleCopies_PlateLetters_Format", "LEN([PlateLetters]) BETWEEN 1 AND 3 AND [PlateLetters] NOT LIKE N'%[^ابحدرسصطعقكلمنهوى]%'");
                    table.CheckConstraint("CK_SoldVehicleCopies_Vin_Format", "[Vin] IS NULL OR (LEN([Vin]) = 17 AND [Vin] NOT LIKE '%[^A-HJ-NPR-Z0-9]%' COLLATE Latin1_General_BIN)");
                    table.ForeignKey(
                        name: "FK_SoldVehicleCopies_Users_OwnerUserId",
                        column: x => x.OwnerUserId,
                        principalSchema: "users",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SoldVehicleCopies_VehicleMakes_MakeId",
                        column: x => x.MakeId,
                        principalSchema: "vehicles",
                        principalTable: "VehicleMakes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SoldVehicleCopies_VehicleModels_ModelId",
                        column: x => x.ModelId,
                        principalSchema: "vehicles",
                        principalTable: "VehicleModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SoldVehicleCopies_VehicleOwnerships_VehicleOwnershipId",
                        column: x => x.VehicleOwnershipId,
                        principalSchema: "vehicles",
                        principalTable: "VehicleOwnerships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SoldVehicleCopies_MakeId",
                schema: "vehicles",
                table: "SoldVehicleCopies",
                column: "MakeId");

            migrationBuilder.CreateIndex(
                name: "IX_SoldVehicleCopies_ModelId",
                schema: "vehicles",
                table: "SoldVehicleCopies",
                column: "ModelId");

            migrationBuilder.CreateIndex(
                name: "IX_SoldVehicleCopies_OwnerUserId_MarkedSoldAt",
                schema: "vehicles",
                table: "SoldVehicleCopies",
                columns: new[] { "OwnerUserId", "MarkedSoldAt" },
                descending: new[] { false, true },
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_SoldVehicleCopies_VehicleOwnershipId",
                schema: "vehicles",
                table: "SoldVehicleCopies",
                column: "VehicleOwnershipId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransferCodeFailedAttempts_UserId_VehicleId_CreatedAt",
                schema: "vehicles",
                table: "TransferCodeFailedAttempts",
                columns: new[] { "UserId", "VehicleId", "CreatedAt" },
                descending: new[] { false, false, true },
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TransferCodeFailedAttempts_VehicleId",
                schema: "vehicles",
                table: "TransferCodeFailedAttempts",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "UX_VehicleMakes_NameAr",
                schema: "vehicles",
                table: "VehicleMakes",
                column: "NameAr",
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_VehicleMakes_NameEn",
                schema: "vehicles",
                table: "VehicleMakes",
                column: "NameEn",
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_VehicleModels_MakeId_NameAr",
                schema: "vehicles",
                table: "VehicleModels",
                columns: new[] { "MakeId", "NameAr" },
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_VehicleModels_MakeId_NameEn",
                schema: "vehicles",
                table: "VehicleModels",
                columns: new[] { "MakeId", "NameEn" },
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnerships_OwnerUserId_Current",
                schema: "vehicles",
                table: "VehicleOwnerships",
                columns: new[] { "OwnerUserId", "CreatedAt" },
                descending: new[] { false, true },
                filter: "[EndedAt] IS NULL AND [DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleOwnerships_VehicleId",
                schema: "vehicles",
                table: "VehicleOwnerships",
                columns: new[] { "VehicleId", "CreatedAt" },
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_VehicleOwnerships_VehicleId_Current",
                schema: "vehicles",
                table: "VehicleOwnerships",
                column: "VehicleId",
                unique: true,
                filter: "[EndedAt] IS NULL AND [DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_MakeId",
                schema: "vehicles",
                table: "Vehicles",
                column: "MakeId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_ModelId",
                schema: "vehicles",
                table: "Vehicles",
                column: "ModelId");

            migrationBuilder.CreateIndex(
                name: "UX_Vehicles_Plate",
                schema: "vehicles",
                table: "Vehicles",
                columns: new[] { "PlateLetters", "PlateDigits" },
                unique: true,
                filter: "[DeletedAt] IS NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Vehicles_TransferCodeHash",
                schema: "vehicles",
                table: "Vehicles",
                column: "TransferCodeHash",
                unique: true,
                filter: "[TransferCodeHash] IS NOT NULL AND [DeletedAt] IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SoldVehicleCopies",
                schema: "vehicles");

            migrationBuilder.DropTable(
                name: "TransferCodeFailedAttempts",
                schema: "vehicles");

            migrationBuilder.DropTable(
                name: "VehicleOwnerships",
                schema: "vehicles");

            migrationBuilder.DropTable(
                name: "Vehicles",
                schema: "vehicles");

            migrationBuilder.DropTable(
                name: "VehicleModels",
                schema: "vehicles");

            migrationBuilder.DropTable(
                name: "VehicleMakes",
                schema: "vehicles");
        }
    }
}
