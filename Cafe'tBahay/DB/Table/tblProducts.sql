CREATE TABLE [dbo].[tblProducts]
(
    [ProductID] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [ProductName] VARCHAR(150) NOT NULL,
    [CategoryID] INT NOT NULL,
    [SupplierID] INT NOT NULL,
    [Size] VARCHAR(100) NULL,
    [Unit] VARCHAR(30) NULL,
    [PackSize] VARCHAR(100) NULL,
    [Price] DECIMAL(10,2) NOT NULL,
    [StockQuantity] DECIMAL(12,2) NOT NULL
        CONSTRAINT [DF_tblProducts_StockQuantity] DEFAULT (0),
    [ReorderLevel] DECIMAL(12,2) NOT NULL
        CONSTRAINT [DF_tblProducts_ReorderLevel] DEFAULT (0),
    [ProductStatus] VARCHAR(20) NOT NULL
        CONSTRAINT [DF_tblProducts_ProductStatus] DEFAULT ('Active'),
    [RowVersion] ROWVERSION NOT NULL,

    CONSTRAINT [FK_tblProducts_tblCategory]
        FOREIGN KEY ([CategoryID]) REFERENCES [dbo].[tblCategory]([CategoryID]),
    CONSTRAINT [FK_tblProducts_tblSupplierTable]
        FOREIGN KEY ([SupplierID]) REFERENCES [dbo].[tblSupplierTable]([SupplierID]),
    CONSTRAINT [CK_tblProducts_Price]
        CHECK ([Price] > 0),
    CONSTRAINT [CK_tblProducts_StockQuantity]
        CHECK ([StockQuantity] >= 0),
    CONSTRAINT [CK_tblProducts_ReorderLevel]
        CHECK ([ReorderLevel] >= 0),
    CONSTRAINT [CK_tblProducts_ProductStatus]
        CHECK ([ProductStatus] IN ('Active', 'Inactive'))
);