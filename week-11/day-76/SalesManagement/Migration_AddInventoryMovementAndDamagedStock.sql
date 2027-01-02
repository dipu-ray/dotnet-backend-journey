BEGIN TRANSACTION;
ALTER TABLE [Products] ADD [DamagedStockQuantity] decimal(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE [InventoryTransactions] ADD [InventoryMovementId] int NULL;

ALTER TABLE [InventoryTransactions] ADD [StockType] int NOT NULL DEFAULT 1;

CREATE TABLE [InventoryMovements] (
    [Id] int NOT NULL IDENTITY,
    [MovementType] int NOT NULL,
    [MovementDate] datetime2 NOT NULL,
    [Reason] nvarchar(200) NOT NULL,
    [Notes] nvarchar(500) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_InventoryMovements] PRIMARY KEY ([Id])
);

CREATE INDEX [IX_InventoryTransactions_InventoryMovementId] ON [InventoryTransactions] ([InventoryMovementId]);

CREATE INDEX [IX_InventoryMovements_MovementType_MovementDate] ON [InventoryMovements] ([MovementType], [MovementDate]);

ALTER TABLE [InventoryTransactions] ADD CONSTRAINT [FK_InventoryTransactions_InventoryMovements_InventoryMovementId] FOREIGN KEY ([InventoryMovementId]) REFERENCES [InventoryMovements] ([Id]) ON DELETE NO ACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20270102053909_AddInventoryMovementAndDamagedStock', N'10.0.14');

COMMIT;
GO

