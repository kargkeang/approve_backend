IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625084852_InitialCreate'
)
BEGIN
    CREATE TABLE [Documents] (
        [Id] int NOT NULL IDENTITY,
        [DocumentName] nvarchar(200) NOT NULL,
        [DocumentCode] nvarchar(50) NOT NULL,
        [Status] int NOT NULL,
        [Reason] nvarchar(500) NULL,
        [UpdatedBy] nvarchar(100) NULL,
        [UpdatedAt] datetime2 NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Documents] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625084852_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DocumentCode', N'DocumentName', N'Reason', N'Status', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Documents]'))
        SET IDENTITY_INSERT [Documents] ON;
    EXEC(N'INSERT INTO [Documents] ([Id], [DocumentCode], [DocumentName], [Reason], [Status], [UpdatedAt], [UpdatedBy])
    VALUES (1, N''xxxxx'', N''รายการที่ 1'', NULL, 0, NULL, NULL),
    (2, N''xxxxx'', N''รายการที่ 2'', NULL, 0, NULL, NULL),
    (3, N''xxxxx'', N''รายการที่ 3'', NULL, 0, NULL, NULL),
    (4, N''xxxxx'', N''รายการที่ 4'', NULL, 0, NULL, NULL),
    (5, N''xxxxx'', N''รายการที่ 5'', NULL, 0, NULL, NULL),
    (6, N''xxxxx'', N''รายการที่ 6'', NULL, 0, NULL, NULL),
    (7, N''xxxxx'', N''รายการที่ 7'', NULL, 0, NULL, NULL),
    (8, N''xxxxx'', N''รายการที่ 8'', NULL, 0, NULL, NULL),
    (9, N''xxxxx'', N''รายการที่ 9'', NULL, 0, NULL, NULL),
    (10, N''xxxxx'', N''รายการที่ 10'', NULL, 0, NULL, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'DocumentCode', N'DocumentName', N'Reason', N'Status', N'UpdatedAt', N'UpdatedBy') AND [object_id] = OBJECT_ID(N'[Documents]'))
        SET IDENTITY_INSERT [Documents] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260625084852_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260625084852_InitialCreate', N'10.0.9');
END;

COMMIT;
GO

