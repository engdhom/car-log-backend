BEGIN TRANSACTION;
ALTER TABLE [locations].[Countries] ADD [CallingCode] varchar(5) NULL;

ALTER TABLE [locations].[Countries] ADD CONSTRAINT [CK_Countries_CallingCode_Format] CHECK ([CallingCode] IS NULL OR ([CallingCode] LIKE '+[1-9]%' AND [CallingCode] NOT LIKE '+%[^0-9]%' AND LEN([CallingCode]) BETWEEN 2 AND 5));

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221150601_AddCountryCallingCode', N'10.0.16');

COMMIT;
GO

