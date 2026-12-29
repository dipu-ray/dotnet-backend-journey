BEGIN TRANSACTION;
ALTER TABLE [Sales] ADD [CancellationReason] nvarchar(500) NULL;

ALTER TABLE [Sales] ADD [CancelledAt] datetime2 NULL;

ALTER TABLE [Sales] ADD [PaidAmount] decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE [Sales] ADD [Status] int NOT NULL DEFAULT 1;

CREATE TABLE [SalePayments] (
    [Id] int NOT NULL IDENTITY,
    [SaleId] int NOT NULL,
    [PaymentMethod] int NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [PaymentDate] datetime2 NOT NULL,
    [Notes] nvarchar(500) NULL,
    CONSTRAINT [PK_SalePayments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SalePayments_Sales_SaleId] FOREIGN KEY ([SaleId]) REFERENCES [Sales] ([Id])
);

CREATE TABLE [SaleReturns] (
    [Id] int NOT NULL IDENTITY,
    [SaleId] int NOT NULL,
    [ReturnDate] datetime2 NOT NULL,
    [TotalReturnAmount] decimal(18,2) NOT NULL,
    [PaymentMethod] int NOT NULL,
    [ReturnReason] nvarchar(500) NOT NULL,
    [Notes] nvarchar(max) NULL,
    CONSTRAINT [PK_SaleReturns] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SaleReturns_Sales_SaleId] FOREIGN KEY ([SaleId]) REFERENCES [Sales] ([Id])
);

CREATE TABLE [Suppliers] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NULL,
    [Address] nvarchar(max) NULL,
    [OpeningBalance] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Suppliers] PRIMARY KEY ([Id])
);

CREATE TABLE [CustomerCreditTransactions] (
    [Id] int NOT NULL IDENTITY,
    [CustomerId] int NOT NULL,
    [SaleReturnId] int NULL,
    [Amount] decimal(18,2) NOT NULL,
    [TransactionDate] datetime2 NOT NULL,
    [Description] nvarchar(500) NOT NULL,
    [TransactionType] int NOT NULL DEFAULT 1,
    CONSTRAINT [PK_CustomerCreditTransactions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CustomerCreditTransactions_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]),
    CONSTRAINT [FK_CustomerCreditTransactions_SaleReturns_SaleReturnId] FOREIGN KEY ([SaleReturnId]) REFERENCES [SaleReturns] ([Id])
);

CREATE TABLE [SaleReturnDetails] (
    [Id] int NOT NULL IDENTITY,
    [SaleReturnId] int NOT NULL,
    [SaleDetailId] int NOT NULL,
    [ProductId] int NOT NULL,
    [Quantity] decimal(18,2) NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [TotalPrice] decimal(18,2) NOT NULL,
    [Condition] int NOT NULL,
    CONSTRAINT [PK_SaleReturnDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SaleReturnDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]),
    CONSTRAINT [FK_SaleReturnDetails_SaleDetails_SaleDetailId] FOREIGN KEY ([SaleDetailId]) REFERENCES [SaleDetails] ([Id]),
    CONSTRAINT [FK_SaleReturnDetails_SaleReturns_SaleReturnId] FOREIGN KEY ([SaleReturnId]) REFERENCES [SaleReturns] ([Id])
);

CREATE TABLE [Purchases] (
    [Id] int NOT NULL IDENTITY,
    [InvoiceNumber] nvarchar(max) NOT NULL,
    [SupplierId] int NOT NULL,
    [PurchaseDate] datetime2 NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [Discount] decimal(18,2) NOT NULL,
    [NetAmount] decimal(18,2) NOT NULL,
    [PaidAmount] decimal(18,2) NOT NULL,
    [Notes] nvarchar(max) NULL,
    [Status] int NOT NULL DEFAULT 1,
    [CancellationReason] nvarchar(500) NULL,
    [CancelledAt] datetime2 NULL,
    CONSTRAINT [PK_Purchases] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Purchases_Suppliers_SupplierId] FOREIGN KEY ([SupplierId]) REFERENCES [Suppliers] ([Id])
);

CREATE TABLE [PurchaseDetails] (
    [Id] int NOT NULL IDENTITY,
    [PurchaseId] int NOT NULL,
    [ProductId] int NOT NULL,
    [Quantity] decimal(18,2) NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [TotalPrice] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_PurchaseDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PurchaseDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]),
    CONSTRAINT [FK_PurchaseDetails_Purchases_PurchaseId] FOREIGN KEY ([PurchaseId]) REFERENCES [Purchases] ([Id])
);

CREATE TABLE [PurchasePayments] (
    [Id] int NOT NULL IDENTITY,
    [PurchaseId] int NOT NULL,
    [PaymentMethod] int NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [PaymentDate] datetime2 NOT NULL,
    [Notes] nvarchar(500) NULL,
    CONSTRAINT [PK_PurchasePayments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PurchasePayments_Purchases_PurchaseId] FOREIGN KEY ([PurchaseId]) REFERENCES [Purchases] ([Id])
);

CREATE TABLE [SupplierCreditTransactions] (
    [Id] int NOT NULL IDENTITY,
    [SupplierId] int NOT NULL,
    [PurchaseId] int NULL,
    [Amount] decimal(18,2) NOT NULL,
    [TransactionType] int NOT NULL DEFAULT 1,
    [TransactionDate] datetime2 NOT NULL,
    [Description] nvarchar(500) NOT NULL,
    CONSTRAINT [PK_SupplierCreditTransactions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SupplierCreditTransactions_Purchases_PurchaseId] FOREIGN KEY ([PurchaseId]) REFERENCES [Purchases] ([Id]),
    CONSTRAINT [FK_SupplierCreditTransactions_Suppliers_SupplierId] FOREIGN KEY ([SupplierId]) REFERENCES [Suppliers] ([Id])
);

CREATE INDEX [IX_CustomerCreditTransactions_CustomerId] ON [CustomerCreditTransactions] ([CustomerId]);

CREATE INDEX [IX_CustomerCreditTransactions_SaleReturnId] ON [CustomerCreditTransactions] ([SaleReturnId]);

CREATE INDEX [IX_PurchaseDetails_ProductId] ON [PurchaseDetails] ([ProductId]);

CREATE INDEX [IX_PurchaseDetails_PurchaseId] ON [PurchaseDetails] ([PurchaseId]);

CREATE INDEX [IX_PurchasePayments_PurchaseId] ON [PurchasePayments] ([PurchaseId]);

CREATE INDEX [IX_Purchases_SupplierId] ON [Purchases] ([SupplierId]);

CREATE INDEX [IX_SalePayments_SaleId] ON [SalePayments] ([SaleId]);

CREATE INDEX [IX_SaleReturnDetails_ProductId] ON [SaleReturnDetails] ([ProductId]);

CREATE INDEX [IX_SaleReturnDetails_SaleDetailId] ON [SaleReturnDetails] ([SaleDetailId]);

CREATE INDEX [IX_SaleReturnDetails_SaleReturnId] ON [SaleReturnDetails] ([SaleReturnId]);

CREATE INDEX [IX_SaleReturns_SaleId] ON [SaleReturns] ([SaleId]);

CREATE INDEX [IX_SupplierCreditTransactions_PurchaseId] ON [SupplierCreditTransactions] ([PurchaseId]);

CREATE INDEX [IX_SupplierCreditTransactions_SupplierId] ON [SupplierCreditTransactions] ([SupplierId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261220055051_ReconstructedSchema', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [Categories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);

CREATE TABLE [Units] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [ShortName] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Units] PRIMARY KEY ([Id])
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'IsActive', N'Name') AND [object_id] = OBJECT_ID(N'[Categories]'))
    SET IDENTITY_INSERT [Categories] ON;
INSERT INTO [Categories] ([Id], [Description], [IsActive], [Name])
VALUES (1, N'Electronic devices and accessories', CAST(1 AS bit), N'Electronics');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'IsActive', N'Name') AND [object_id] = OBJECT_ID(N'[Categories]'))
    SET IDENTITY_INSERT [Categories] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsActive', N'Name', N'ShortName') AND [object_id] = OBJECT_ID(N'[Units]'))
    SET IDENTITY_INSERT [Units] ON;
INSERT INTO [Units] ([Id], [IsActive], [Name], [ShortName])
VALUES (1, CAST(1 AS bit), N'Piece', N'pcs');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsActive', N'Name', N'ShortName') AND [object_id] = OBJECT_ID(N'[Units]'))
    SET IDENTITY_INSERT [Units] OFF;

ALTER TABLE [Products] ADD [UnitId] int NULL;

UPDATE Products SET UnitId = 1 WHERE UnitId IS NULL;

DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Products]') AND [c].[name] = N'UnitId');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Products] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [Products] ALTER COLUMN [UnitId] int NOT NULL;

CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);

CREATE INDEX [IX_Products_UnitId] ON [Products] ([UnitId]);

ALTER TABLE [Products] ADD CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Products] ADD CONSTRAINT [FK_Products_Units_UnitId] FOREIGN KEY ([UnitId]) REFERENCES [Units] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261220060835_AddCategoryAndUnit', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [InventoryTransactions] (
    [Id] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [TransactionType] int NOT NULL,
    [QuantityChange] decimal(18,2) NOT NULL,
    [PreviousStock] decimal(18,2) NOT NULL,
    [NewStock] decimal(18,2) NOT NULL,
    [Remarks] nvarchar(500) NULL,
    [TransactionDate] datetime2 NOT NULL,
    CONSTRAINT [PK_InventoryTransactions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_InventoryTransactions_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_InventoryTransactions_ProductId] ON [InventoryTransactions] ([ProductId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261220094034_AddInventoryTransaction', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Purchases] ADD [SettlementType] int NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221061507_AddPurchaseSettlementType', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [SupplierLedgerAdjustments] (
    [Id] int NOT NULL IDENTITY,
    [SupplierId] int NOT NULL,
    [TransactionType] int NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [TransactionDate] datetime2 NOT NULL,
    [ReferenceNumber] nvarchar(100) NULL,
    [Description] nvarchar(500) NOT NULL,
    CONSTRAINT [PK_SupplierLedgerAdjustments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SupplierLedgerAdjustments_Suppliers_SupplierId] FOREIGN KEY ([SupplierId]) REFERENCES [Suppliers] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_SupplierLedgerAdjustments_SupplierId] ON [SupplierLedgerAdjustments] ([SupplierId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221071143_AddSupplierLedgerAdjustment', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [PurchaseReturns] (
    [Id] int NOT NULL IDENTITY,
    [PurchaseId] int NOT NULL,
    [ReturnDate] datetime2 NOT NULL,
    [TotalReturnAmount] decimal(18,2) NOT NULL,
    [SettlementType] int NOT NULL,
    [ReturnReason] nvarchar(500) NOT NULL,
    [Notes] nvarchar(500) NULL,
    CONSTRAINT [PK_PurchaseReturns] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PurchaseReturns_Purchases_PurchaseId] FOREIGN KEY ([PurchaseId]) REFERENCES [Purchases] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [PurchaseReturnDetails] (
    [Id] int NOT NULL IDENTITY,
    [PurchaseReturnId] int NOT NULL,
    [PurchaseDetailId] int NOT NULL,
    [ProductId] int NOT NULL,
    [Quantity] decimal(18,2) NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [TotalPrice] decimal(18,2) NOT NULL,
    [Condition] int NOT NULL,
    CONSTRAINT [PK_PurchaseReturnDetails] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PurchaseReturnDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseReturnDetails_PurchaseDetails_PurchaseDetailId] FOREIGN KEY ([PurchaseDetailId]) REFERENCES [PurchaseDetails] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PurchaseReturnDetails_PurchaseReturns_PurchaseReturnId] FOREIGN KEY ([PurchaseReturnId]) REFERENCES [PurchaseReturns] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_PurchaseReturnDetails_ProductId] ON [PurchaseReturnDetails] ([ProductId]);

CREATE INDEX [IX_PurchaseReturnDetails_PurchaseDetailId] ON [PurchaseReturnDetails] ([PurchaseDetailId]);

CREATE INDEX [IX_PurchaseReturnDetails_PurchaseReturnId] ON [PurchaseReturnDetails] ([PurchaseReturnId]);

CREATE INDEX [IX_PurchaseReturns_PurchaseId] ON [PurchaseReturns] ([PurchaseId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221073936_AddPurchaseReturn', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [Purchases] ADD [AdvanceAdjustedAmount] decimal(18,2) NOT NULL DEFAULT 0.0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221084207_AddPurchaseAdvanceAdjustment', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [CustomerCreditTransactions] DROP CONSTRAINT [FK_CustomerCreditTransactions_Customers_CustomerId];

ALTER TABLE [CustomerCreditTransactions] DROP CONSTRAINT [FK_CustomerCreditTransactions_SaleReturns_SaleReturnId];

ALTER TABLE [PurchaseDetails] DROP CONSTRAINT [FK_PurchaseDetails_Products_ProductId];

ALTER TABLE [PurchaseDetails] DROP CONSTRAINT [FK_PurchaseDetails_Purchases_PurchaseId];

ALTER TABLE [PurchasePayments] DROP CONSTRAINT [FK_PurchasePayments_Purchases_PurchaseId];

ALTER TABLE [PurchaseReturnDetails] DROP CONSTRAINT [FK_PurchaseReturnDetails_PurchaseReturns_PurchaseReturnId];

ALTER TABLE [Purchases] DROP CONSTRAINT [FK_Purchases_Suppliers_SupplierId];

ALTER TABLE [SaleDetails] DROP CONSTRAINT [FK_SaleDetails_Products_ProductId];

ALTER TABLE [SalePayments] DROP CONSTRAINT [FK_SalePayments_Sales_SaleId];

ALTER TABLE [SaleReturnDetails] DROP CONSTRAINT [FK_SaleReturnDetails_Products_ProductId];

ALTER TABLE [SaleReturnDetails] DROP CONSTRAINT [FK_SaleReturnDetails_SaleDetails_SaleDetailId];

ALTER TABLE [SaleReturnDetails] DROP CONSTRAINT [FK_SaleReturnDetails_SaleReturns_SaleReturnId];

ALTER TABLE [SaleReturns] DROP CONSTRAINT [FK_SaleReturns_Sales_SaleId];

ALTER TABLE [Sales] DROP CONSTRAINT [FK_Sales_Customers_CustomerId];

ALTER TABLE [SupplierCreditTransactions] DROP CONSTRAINT [FK_SupplierCreditTransactions_Purchases_PurchaseId];

ALTER TABLE [SupplierCreditTransactions] DROP CONSTRAINT [FK_SupplierCreditTransactions_Suppliers_SupplierId];

ALTER TABLE [CustomerCreditTransactions] ADD CONSTRAINT [FK_CustomerCreditTransactions_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [CustomerCreditTransactions] ADD CONSTRAINT [FK_CustomerCreditTransactions_SaleReturns_SaleReturnId] FOREIGN KEY ([SaleReturnId]) REFERENCES [SaleReturns] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [PurchaseDetails] ADD CONSTRAINT [FK_PurchaseDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [PurchaseDetails] ADD CONSTRAINT [FK_PurchaseDetails_Purchases_PurchaseId] FOREIGN KEY ([PurchaseId]) REFERENCES [Purchases] ([Id]) ON DELETE CASCADE;

ALTER TABLE [PurchasePayments] ADD CONSTRAINT [FK_PurchasePayments_Purchases_PurchaseId] FOREIGN KEY ([PurchaseId]) REFERENCES [Purchases] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [PurchaseReturnDetails] ADD CONSTRAINT [FK_PurchaseReturnDetails_PurchaseReturns_PurchaseReturnId] FOREIGN KEY ([PurchaseReturnId]) REFERENCES [PurchaseReturns] ([Id]) ON DELETE CASCADE;

ALTER TABLE [Purchases] ADD CONSTRAINT [FK_Purchases_Suppliers_SupplierId] FOREIGN KEY ([SupplierId]) REFERENCES [Suppliers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [SaleDetails] ADD CONSTRAINT [FK_SaleDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [SalePayments] ADD CONSTRAINT [FK_SalePayments_Sales_SaleId] FOREIGN KEY ([SaleId]) REFERENCES [Sales] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [SaleReturnDetails] ADD CONSTRAINT [FK_SaleReturnDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [SaleReturnDetails] ADD CONSTRAINT [FK_SaleReturnDetails_SaleDetails_SaleDetailId] FOREIGN KEY ([SaleDetailId]) REFERENCES [SaleDetails] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [SaleReturnDetails] ADD CONSTRAINT [FK_SaleReturnDetails_SaleReturns_SaleReturnId] FOREIGN KEY ([SaleReturnId]) REFERENCES [SaleReturns] ([Id]) ON DELETE CASCADE;

ALTER TABLE [SaleReturns] ADD CONSTRAINT [FK_SaleReturns_Sales_SaleId] FOREIGN KEY ([SaleId]) REFERENCES [Sales] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [Sales] ADD CONSTRAINT [FK_Sales_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [SupplierCreditTransactions] ADD CONSTRAINT [FK_SupplierCreditTransactions_Purchases_PurchaseId] FOREIGN KEY ([PurchaseId]) REFERENCES [Purchases] ([Id]) ON DELETE NO ACTION;

ALTER TABLE [SupplierCreditTransactions] ADD CONSTRAINT [FK_SupplierCreditTransactions_Suppliers_SupplierId] FOREIGN KEY ([SupplierId]) REFERENCES [Suppliers] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221102705_UpdateForeignKeyDeleteBehavior', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Sales]') AND [c].[name] = N'InvoiceNumber');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Sales] DROP CONSTRAINT ' + @var1 + ';');
ALTER TABLE [Sales] ALTER COLUMN [InvoiceNumber] nvarchar(50) NOT NULL;

DECLARE @var2 nvarchar(max);
SELECT @var2 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Purchases]') AND [c].[name] = N'InvoiceNumber');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Purchases] DROP CONSTRAINT ' + @var2 + ';');
ALTER TABLE [Purchases] ALTER COLUMN [InvoiceNumber] nvarchar(50) NOT NULL;

DECLARE @var3 nvarchar(max);
SELECT @var3 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Products]') AND [c].[name] = N'ProductCode');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Products] DROP CONSTRAINT ' + @var3 + ';');
ALTER TABLE [Products] ALTER COLUMN [ProductCode] nvarchar(50) NOT NULL;

CREATE UNIQUE INDEX [IX_Sales_InvoiceNumber] ON [Sales] ([InvoiceNumber]);

CREATE UNIQUE INDEX [IX_Purchases_InvoiceNumber] ON [Purchases] ([InvoiceNumber]);

CREATE UNIQUE INDEX [IX_Products_ProductCode] ON [Products] ([ProductCode]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221103129_AddUniqueIndexes', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var4 nvarchar(max);
SELECT @var4 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Units]') AND [c].[name] = N'ShortName');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Units] DROP CONSTRAINT ' + @var4 + ';');
ALTER TABLE [Units] ALTER COLUMN [ShortName] nvarchar(20) NOT NULL;

DECLARE @var5 nvarchar(max);
SELECT @var5 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Units]') AND [c].[name] = N'Name');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Units] DROP CONSTRAINT ' + @var5 + ';');
ALTER TABLE [Units] ALTER COLUMN [Name] nvarchar(100) NOT NULL;

DECLARE @var6 nvarchar(max);
SELECT @var6 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Products]') AND [c].[name] = N'Name');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [Products] DROP CONSTRAINT ' + @var6 + ';');
ALTER TABLE [Products] ALTER COLUMN [Name] nvarchar(150) NOT NULL;

DECLARE @var7 nvarchar(max);
SELECT @var7 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Products]') AND [c].[name] = N'Description');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [Products] DROP CONSTRAINT ' + @var7 + ';');
ALTER TABLE [Products] ALTER COLUMN [Description] nvarchar(500) NULL;

DECLARE @var8 nvarchar(max);
SELECT @var8 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Categories]') AND [c].[name] = N'Name');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [Categories] DROP CONSTRAINT ' + @var8 + ';');
ALTER TABLE [Categories] ALTER COLUMN [Name] nvarchar(100) NOT NULL;

DECLARE @var9 nvarchar(max);
SELECT @var9 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Categories]') AND [c].[name] = N'Description');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [Categories] DROP CONSTRAINT ' + @var9 + ';');
ALTER TABLE [Categories] ALTER COLUMN [Description] nvarchar(500) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221103728_AddEntityStringLengthConstraints', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var10 nvarchar(max);
SELECT @var10 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Customers]') AND [c].[name] = N'Phone');
IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [Customers] DROP CONSTRAINT ' + @var10 + ';');
ALTER TABLE [Customers] ALTER COLUMN [Phone] nvarchar(20) NOT NULL;

DECLARE @var11 nvarchar(max);
SELECT @var11 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Customers]') AND [c].[name] = N'Name');
IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [Customers] DROP CONSTRAINT ' + @var11 + ';');
ALTER TABLE [Customers] ALTER COLUMN [Name] nvarchar(150) NOT NULL;

DECLARE @var12 nvarchar(max);
SELECT @var12 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Customers]') AND [c].[name] = N'Email');
IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [Customers] DROP CONSTRAINT ' + @var12 + ';');
ALTER TABLE [Customers] ALTER COLUMN [Email] nvarchar(150) NULL;

DECLARE @var13 nvarchar(max);
SELECT @var13 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Customers]') AND [c].[name] = N'Address');
IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [Customers] DROP CONSTRAINT ' + @var13 + ';');
ALTER TABLE [Customers] ALTER COLUMN [Address] nvarchar(500) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221104206_AddCustomerStringLengthConstraints', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var14 nvarchar(max);
SELECT @var14 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Suppliers]') AND [c].[name] = N'Phone');
IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [Suppliers] DROP CONSTRAINT ' + @var14 + ';');
ALTER TABLE [Suppliers] ALTER COLUMN [Phone] nvarchar(20) NOT NULL;

DECLARE @var15 nvarchar(max);
SELECT @var15 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Suppliers]') AND [c].[name] = N'Name');
IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [Suppliers] DROP CONSTRAINT ' + @var15 + ';');
ALTER TABLE [Suppliers] ALTER COLUMN [Name] nvarchar(150) NOT NULL;

DECLARE @var16 nvarchar(max);
SELECT @var16 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Suppliers]') AND [c].[name] = N'Email');
IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [Suppliers] DROP CONSTRAINT ' + @var16 + ';');
ALTER TABLE [Suppliers] ALTER COLUMN [Email] nvarchar(150) NULL;

DECLARE @var17 nvarchar(max);
SELECT @var17 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Suppliers]') AND [c].[name] = N'Address');
IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [Suppliers] DROP CONSTRAINT ' + @var17 + ';');
ALTER TABLE [Suppliers] ALTER COLUMN [Address] nvarchar(500) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221110935_AddSupplierStringLengthConstraints', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var18 nvarchar(max);
SELECT @var18 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Sales]') AND [c].[name] = N'Notes');
IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [Sales] DROP CONSTRAINT ' + @var18 + ';');
ALTER TABLE [Sales] ALTER COLUMN [Notes] nvarchar(500) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221111241_AddSaleNotesLengthConstraint', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var19 nvarchar(max);
SELECT @var19 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Purchases]') AND [c].[name] = N'Notes');
IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [Purchases] DROP CONSTRAINT ' + @var19 + ';');
ALTER TABLE [Purchases] ALTER COLUMN [Notes] nvarchar(500) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221111538_AddPurchaseNotesLengthConstraint', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var20 nvarchar(max);
SELECT @var20 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SaleReturns]') AND [c].[name] = N'Notes');
IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [SaleReturns] DROP CONSTRAINT ' + @var20 + ';');
ALTER TABLE [SaleReturns] ALTER COLUMN [Notes] nvarchar(500) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261221113624_AddSaleReturnNotesLengthConstraint', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE UNIQUE INDEX [IX_Units_Name] ON [Units] ([Name]);

CREATE UNIQUE INDEX [IX_Units_ShortName] ON [Units] ([ShortName]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261223100851_AddUnitUniqueIndexes', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [PurchaseReturns] ADD [DueAdjustedAmount] decimal(18,2) NOT NULL DEFAULT 0.0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261224053413_AddPurchaseReturnDueAdjustedAmount', N'10.0.14');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [CustomerFinancialTransactions] (
    [Id] int NOT NULL IDENTITY,
    [CustomerId] int NOT NULL,
    [TransactionType] int NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [PaymentMethod] int NULL,
    [TransactionDate] datetime2 NOT NULL,
    [ReferenceNumber] nvarchar(100) NULL,
    [Description] nvarchar(500) NOT NULL,
    CONSTRAINT [PK_CustomerFinancialTransactions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CustomerFinancialTransactions_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_CustomerFinancialTransactions_CustomerId] ON [CustomerFinancialTransactions] ([CustomerId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261227104458_AddCustomerFinancialTransaction', N'10.0.14');

COMMIT;
GO

