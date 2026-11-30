CREATE TABLE [dbo].[tblSupplierTable]
(
    [SupplierID] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [SupplierName] VARCHAR(150) NOT NULL,
    [ProductSupplied] VARCHAR(200) NULL,
    [ContactPerson] VARCHAR(150) NULL,
    [ContactNumber] VARCHAR(30) NULL,
    [EmailAddress] VARCHAR(254) NULL,
    [Address] VARCHAR(500) NOT NULL,
    [Status] VARCHAR(20) NOT NULL
        CONSTRAINT [DF_tblSupplierTable_Status] DEFAULT ('Active'),
    [Notes/Remarks(Optional)] VARCHAR(1000) NULL,
    CONSTRAINT [CK_tblSupplierTable_Status]
        CHECK ([Status] IN ('Active', 'Inactive'))
);