BEGIN TRANSACTION;
CREATE TABLE [SaleCancellations] (
    [Id] int NOT NULL IDENTITY,
    [SaleId] int NOT NULL,
    [CustomerId] int NOT NULL,
    [SettlementType] int NOT NULL,
    [ExternalPaidAmount] decimal(18,2) NOT NULL,
    [RefundAmount] decimal(18,2) NOT NULL,
    [CancellationFee] decimal(18,2) NOT NULL,
    [CustomerCreditAmount] decimal(18,2) NOT NULL,
    [RestoredAdvanceAmount] decimal(18,2) NOT NULL,
    [VoidedDueAmount] decimal(18,2) NOT NULL,
    [Reason] nvarchar(500) NOT NULL,
    [CancelledAt] datetime2 NOT NULL,
    CONSTRAINT [PK_SaleCancellations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SaleCancellations_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SaleCancellations_Sales_SaleId] FOREIGN KEY ([SaleId]) REFERENCES [Sales] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [CustomerAdvanceTransactions] (
    [Id] int NOT NULL IDENTITY,
    [CustomerId] int NOT NULL,
    [TransactionType] int NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [PaymentMethod] int NULL,
    [TransactionDate] datetime2 NOT NULL,
    [ReferenceNumber] nvarchar(100) NULL,
    [Description] nvarchar(500) NOT NULL,
    [SaleId] int NULL,
    [SaleReturnId] int NULL,
    [SaleCancellationId] int NULL,
    CONSTRAINT [PK_CustomerAdvanceTransactions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CustomerAdvanceTransactions_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CustomerAdvanceTransactions_SaleCancellations_SaleCancellationId] FOREIGN KEY ([SaleCancellationId]) REFERENCES [SaleCancellations] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CustomerAdvanceTransactions_SaleReturns_SaleReturnId] FOREIGN KEY ([SaleReturnId]) REFERENCES [SaleReturns] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_CustomerAdvanceTransactions_Sales_SaleId] FOREIGN KEY ([SaleId]) REFERENCES [Sales] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [SaleAdvanceAdjustments] (
    [Id] int NOT NULL IDENTITY,
    [SaleId] int NOT NULL,
    [CustomerId] int NOT NULL,
    [CustomerAdvanceTransactionId] int NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_SaleAdvanceAdjustments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SaleAdvanceAdjustments_CustomerAdvanceTransactions_CustomerAdvanceTransactionId] FOREIGN KEY ([CustomerAdvanceTransactionId]) REFERENCES [CustomerAdvanceTransactions] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SaleAdvanceAdjustments_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_SaleAdvanceAdjustments_Sales_SaleId] FOREIGN KEY ([SaleId]) REFERENCES [Sales] ([Id]) ON DELETE NO ACTION
);

CREATE INDEX [IX_CustomerAdvanceTransactions_CustomerId_TransactionDate] ON [CustomerAdvanceTransactions] ([CustomerId], [TransactionDate]);

CREATE INDEX [IX_CustomerAdvanceTransactions_SaleCancellationId] ON [CustomerAdvanceTransactions] ([SaleCancellationId]);

CREATE INDEX [IX_CustomerAdvanceTransactions_SaleId] ON [CustomerAdvanceTransactions] ([SaleId]);

CREATE INDEX [IX_CustomerAdvanceTransactions_SaleReturnId] ON [CustomerAdvanceTransactions] ([SaleReturnId]);

CREATE INDEX [IX_SaleAdvanceAdjustments_CustomerAdvanceTransactionId] ON [SaleAdvanceAdjustments] ([CustomerAdvanceTransactionId]);

CREATE INDEX [IX_SaleAdvanceAdjustments_CustomerId] ON [SaleAdvanceAdjustments] ([CustomerId]);

CREATE UNIQUE INDEX [IX_SaleAdvanceAdjustments_SaleId_CustomerAdvanceTransactionId] ON [SaleAdvanceAdjustments] ([SaleId], [CustomerAdvanceTransactionId]);

CREATE INDEX [IX_SaleCancellations_CustomerId] ON [SaleCancellations] ([CustomerId]);

CREATE UNIQUE INDEX [IX_SaleCancellations_SaleId] ON [SaleCancellations] ([SaleId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261230120312_AddCustomerAdvanceWalletAndSaleCancellation', N'10.0.14');

COMMIT;
GO

