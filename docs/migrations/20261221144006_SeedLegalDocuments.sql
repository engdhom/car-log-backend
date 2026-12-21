BEGIN TRANSACTION;
INSERT INTO [legal].[LegalDocuments] ([Id], [Kind], [Version], [Content], [PublishedAt], [CreatedAt]) VALUES ('a75c986a-b216-4ee9-8e23-74bf86de56a4', 'Terms', 1, N'نسخة أولية غير رسمية. هذه ليست الشروط والأحكام الرسمية لـ CarLog، وسيُنشر النص الرسمي في إصدار لاحق.', '2026-12-21T00:00:00.000', SYSUTCDATETIME());

INSERT INTO [legal].[LegalDocuments] ([Id], [Kind], [Version], [Content], [PublishedAt], [CreatedAt]) VALUES ('d3eec34a-b2ee-4e1e-9fd4-387f354f7fba', 'Privacy', 1, N'نسخة أولية غير رسمية. هذه ليست سياسة الخصوصية الرسمية لـ CarLog، وسيُنشر النص الرسمي في إصدار لاحق.', '2026-12-21T00:00:00.000', SYSUTCDATETIME());

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221144006_SeedLegalDocuments', N'10.0.16');

COMMIT;
GO

