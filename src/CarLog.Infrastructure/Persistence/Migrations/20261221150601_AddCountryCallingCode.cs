using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLog.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCountryCallingCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CallingCode",
                schema: "locations",
                table: "Countries",
                type: "varchar(5)",
                unicode: false,
                maxLength: 5,
                nullable: true)
                .Annotation("Relational:ColumnOrder", 4);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Countries_CallingCode_Format",
                schema: "locations",
                table: "Countries",
                sql: "[CallingCode] IS NULL OR ([CallingCode] LIKE '+[1-9]%' AND [CallingCode] NOT LIKE '+%[^0-9]%' AND LEN([CallingCode]) BETWEEN 2 AND 5)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Countries_CallingCode_Format",
                schema: "locations",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "CallingCode",
                schema: "locations",
                table: "Countries");
        }
    }
}
