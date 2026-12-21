using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarLog.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedLegalDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Version 1 of each legal document from database/seed/legal-documents.csv (D-23); CreatedBy = NULL (system)
            migrationBuilder.Sql(
                "INSERT INTO [legal].[LegalDocuments] ([Id], [Kind], [Version], [Content], [PublishedAt], [CreatedAt]) " +
                "VALUES ('a75c986a-b216-4ee9-8e23-74bf86de56a4', 'Terms', 1, N'نسخة أولية غير رسمية. هذه ليست الشروط والأحكام الرسمية لـ CarLog، وسيُنشر النص الرسمي في إصدار لاحق.', '2026-12-21T00:00:00.000', SYSUTCDATETIME());");
            migrationBuilder.Sql(
                "INSERT INTO [legal].[LegalDocuments] ([Id], [Kind], [Version], [Content], [PublishedAt], [CreatedAt]) " +
                "VALUES ('d3eec34a-b2ee-4e1e-9fd4-387f354f7fba', 'Privacy', 1, N'نسخة أولية غير رسمية. هذه ليست سياسة الخصوصية الرسمية لـ CarLog، وسيُنشر النص الرسمي في إصدار لاحق.', '2026-12-21T00:00:00.000', SYSUTCDATETIME());");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove only the seeded rows
            migrationBuilder.Sql("DELETE FROM [legal].[LegalDocuments] WHERE [Id] IN ('a75c986a-b216-4ee9-8e23-74bf86de56a4', 'd3eec34a-b2ee-4e1e-9fd4-387f354f7fba');");
        }
    }
}
