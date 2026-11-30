CREATE TABLE [dbo].[tblCategory]
(
    [CategoryID] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [CategoryName] VARCHAR(100) NULL,
    [Description] VARCHAR(255) NULL,
    [Notes/Remarks(Optional)] VARCHAR(255) NULL,
    [Status] VARCHAR(20) NOT NULL
        CONSTRAINT [DF_tblCategory_Status] DEFAULT ('Active'),
    CONSTRAINT [CK_tblCategory_Status] CHECK ([Status] IN ('Active', 'Inactive'))
);