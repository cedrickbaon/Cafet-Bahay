using System;
using System.Data;
using System.Data.SqlClient;
using BusinessLogic.Repository;

namespace BusinessLogic
{
    public static class SchemaInitializer
    {
        public static void EnsureSchema(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                return;

            EnsureDatabaseExists(connectionString);

            var db = new Database(connectionString);
            db.EnsureSchema();
        }

        private static void EnsureDatabaseExists(string connectionString)
        {
            var builder = new SqlConnectionStringBuilder(connectionString);
            string targetDb = string.IsNullOrWhiteSpace(builder.InitialCatalog)
                ? "CafetBahay"
                : builder.InitialCatalog;

            builder.InitialCatalog = "master";

            using (var connection = new SqlConnection(builder.ConnectionString))
            {
                connection.Open();
                string safeBracketName = targetDb.Replace("]", "]]");
                string escapedLiteral = targetDb.Replace("'", "''");
                string sql = $@"
IF DB_ID(N'{escapedLiteral}') IS NULL
BEGIN
    CREATE DATABASE [{safeBracketName}];
END;";
                using (var command = new SqlCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void AdjustStockAndLogMovement(
            string connectionString,
            int productId,
            string productName,
            decimal delta,
            string movementType,
            string quantityChange,
            string reason,
            string doneBy,
            DateTime movementDate)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Connection string is missing.");

            EnsureDatabaseExists(connectionString);

            var db = new Database(connectionString);
            db.EnsureSchema();

            using (SqlConnection connection = db.Open())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    int updated = Database.Execute(
                        connection,
                        transaction,
                        @"UPDATE dbo.tblProducts
                          SET StockQuantity = StockQuantity + @delta
                          WHERE ProductID = @id
                            AND StockQuantity + @delta >= 0;",
                        "@delta", delta,
                        "@id", productId);

                    if (updated != 1)
                        throw new InvalidOperationException("Could not update stock. Check that the product exists and stock will not go below 0.");

                    Database.Execute(
                        connection,
                        transaction,
                        @"INSERT INTO dbo.StockMovements
                              (MovementDate, ProductId, ProductName, MovementType, QuantityDelta, QuantityChange, Reason, DoneBy)
                          VALUES
                              (@date, @prodId, @prodName, @type, @delta, @change, @reason, @doneBy);",
                        "@date", movementDate,
                        "@prodId", productId,
                        "@prodName", productName ?? string.Empty,
                        "@type", movementType ?? string.Empty,
                        "@delta", delta,
                        "@change", quantityChange ?? string.Empty,
                        "@reason", reason ?? string.Empty,
                        "@doneBy", doneBy ?? "Admin");

                    transaction.Commit();
                }
                catch
                {
                    try { transaction.Rollback(); }
                    catch (SqlException) { }
                    catch (InvalidOperationException) { }
                    throw;
                }
            }
        }

        public static DataTable GetMovementLog(string connectionString)
        {
            var dt = new DataTable("MovementLog");
            dt.Columns.Add("Date", typeof(string));
            dt.Columns.Add("Product", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            dt.Columns.Add("QuantityChange", typeof(string));
            dt.Columns.Add("Reason", typeof(string));
            dt.Columns.Add("DoneBy", typeof(string));

            if (string.IsNullOrWhiteSpace(connectionString))
                return dt;

            EnsureDatabaseExists(connectionString);

            var db = new Database(connectionString);
            db.EnsureSchema();

            using (SqlConnection connection = db.Open())
            {
                DataTable rows = Database.Table(
                    connection,
                    null,
                    @"SELECT
                          CONVERT(varchar(16), MovementDate, 120) AS [Date],
                          ProductName AS [Product],
                          MovementType AS [Type],
                          QuantityChange AS [QuantityChange],
                          Reason AS [Reason],
                          DoneBy AS [DoneBy]
                      FROM dbo.StockMovements
                      ORDER BY MovementDate DESC, MovementId DESC;");

                foreach (DataRow r in rows.Rows)
                {
                    dt.Rows.Add(
                        Convert.ToString(r["Date"]),
                        Convert.ToString(r["Product"]),
                        Convert.ToString(r["Type"]),
                        Convert.ToString(r["QuantityChange"]),
                        Convert.ToString(r["Reason"]),
                        Convert.ToString(r["DoneBy"]));
                }
            }

            return dt;
        }
    }

    public sealed class SessionContext
    {
        internal int? UserId { get; set; }

        public void Logout()
        {
            UserId = null;
        }

        internal void Demand(
            SqlConnection connection,
            SqlTransaction transaction,
            bool adminOnly)
        {
            if (!UserId.HasValue)
                throw new UnauthorizedAccessException(
                    "Please log in.");

            DataTable table = Database.Table(
                connection,
                transaction,
                @"SELECT Role
                  FROM dbo.tblUser WITH (HOLDLOCK)
                  WHERE UserID = @id
                    AND IsLocked = 0",
                "@id", UserId.Value);

            if (table.Rows.Count != 1)
                throw new UnauthorizedAccessException(
                    "Account unavailable or locked.");

            string role =
                Convert.ToString(table.Rows[0]["Role"]);

            if (role != "Admin" && role != "Cashier")
                throw new UnauthorizedAccessException(
                    "Invalid saved role.");

            if (adminOnly && role != "Admin")
                throw new UnauthorizedAccessException(
                    "Only an Admin can perform this action.");
        }
    }
}

namespace BusinessLogic.Repository
{
    internal sealed class Database
    {
        private readonly string connectionString;

        internal Database(string connectionString)
        {
            this.connectionString = connectionString;
        }

        internal SqlConnection Open()
        {
            var connection =
                new SqlConnection(connectionString);

            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        internal void EnsureSchema()
        {
            using (SqlConnection connection = Open())
            {
                // 0. Create core tables if missing on a fresh database
                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblUser', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblUser
    (
        UserID INT IDENTITY(1,1) PRIMARY KEY,
        Username VARCHAR(100) NOT NULL,
        Password VARCHAR(255) NOT NULL,
        Role VARCHAR(50) NOT NULL,
        IsLocked BIT NOT NULL DEFAULT (0),
        FailedAttempts INT NOT NULL DEFAULT (0),
        FullName VARCHAR(150) NULL,
        Status VARCHAR(20) NOT NULL DEFAULT ('Active')
    );
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblCategory', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblCategory
    (
        CategoryID INT IDENTITY(1,1) PRIMARY KEY,
        CategoryName VARCHAR(150) NOT NULL,
        [Description] VARCHAR(255) NULL,
        [Notes/Remarks(Optional)] VARCHAR(255) NULL,
        Status VARCHAR(20) NOT NULL DEFAULT ('Active')
    );
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblSupplierTable', 'U') IS NULL AND OBJECT_ID('dbo.tblSupplier', 'U') IS NOT NULL
BEGIN
    EXEC sp_rename 'dbo.tblSupplier', 'tblSupplierTable';
END;

IF OBJECT_ID('dbo.tblSupplierTable', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblSupplierTable
    (
        SupplierID INT IDENTITY(1,1) PRIMARY KEY,
        SupplierName VARCHAR(150) NOT NULL,
        ProductSupplied VARCHAR(200) NULL,
        ContactPerson VARCHAR(150) NULL,
        ContactNumber VARCHAR(30) NULL,
        EmailAddress VARCHAR(254) NULL,
        Address VARCHAR(500) NOT NULL,
        [Notes/Remarks(Optional)] VARCHAR(255) NULL,
        Status VARCHAR(20) NOT NULL DEFAULT ('Active')
    );
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblProducts', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblProducts
    (
        ProductID INT IDENTITY(1,1) PRIMARY KEY,
        ProductName VARCHAR(150) NOT NULL,
        CategoryID INT NULL,
        SupplierID INT NULL,
        Price DECIMAL(10,2) NOT NULL DEFAULT (1.00),
        CostPrice DECIMAL(10,2) NOT NULL DEFAULT (0),
        StockQuantity DECIMAL(12,2) NOT NULL DEFAULT (0),
        ReorderLevel DECIMAL(12,2) NOT NULL DEFAULT (0),
        Size VARCHAR(100) NULL,
        Unit VARCHAR(30) NULL,
        PackSize VARCHAR(100) NULL,
        ProductStatus VARCHAR(20) NOT NULL DEFAULT ('Active'),
        Status VARCHAR(20) NOT NULL DEFAULT ('Active'),
        RowVersion ROWVERSION NOT NULL
    );
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sales
    (
        SaleID INT IDENTITY(1,1) PRIMARY KEY,
        TransactionNumber VARCHAR(50) NULL,
        CustomerName VARCHAR(150) NULL,
        SoldAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        SaleDate DATETIME2 NOT NULL DEFAULT GETDATE(),
        SubTotal DECIMAL(12,2) NOT NULL DEFAULT (0),
        DiscountPercent DECIMAL(10,2) NOT NULL DEFAULT (0),
        DiscountAmount DECIMAL(12,2) NOT NULL DEFAULT (0),
        GrandTotal DECIMAL(12,2) NOT NULL DEFAULT (0),
        Total DECIMAL(12,2) NOT NULL DEFAULT (0),
        TotalAmount DECIMAL(12,2) NOT NULL DEFAULT (0),
        Payment DECIMAL(12,2) NOT NULL DEFAULT (0),
        [Change] DECIMAL(12,2) NOT NULL DEFAULT (0),
        PaymentMethod VARCHAR(50) NULL,
        CashierId INT NULL,
        UserID INT NULL,
        Status VARCHAR(20) NOT NULL DEFAULT ('Completed')
    );
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.SaleItems', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SaleItems
    (
        SaleItemID INT IDENTITY(1,1) PRIMARY KEY,
        SaleID INT NOT NULL,
        ProductID INT NOT NULL,
        Quantity DECIMAL(12,2) NOT NULL DEFAULT (1),
        UnitPrice DECIMAL(10,2) NOT NULL DEFAULT (0),
        UnitCost DECIMAL(10,2) NOT NULL DEFAULT (0),
        Subtotal DECIMAL(12,2) NOT NULL DEFAULT (0)
    );
END;");

                // 1. tblUser: FullName, FailedAttempts & Status
                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblUser', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblUser', 'FullName') IS NULL
BEGIN
    ALTER TABLE dbo.tblUser ADD [FullName] VARCHAR(150) NULL;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblUser', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblUser', 'FailedAttempts') IS NULL
BEGIN
    ALTER TABLE dbo.tblUser
        ADD [FailedAttempts] INT NOT NULL
            CONSTRAINT DF_tblUser_FailedAttempts DEFAULT (0)
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblUser', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblUser', 'Status') IS NULL
BEGIN
    ALTER TABLE dbo.tblUser
        ADD [Status] VARCHAR(20) NOT NULL
            CONSTRAINT DF_tblUser_Status DEFAULT ('Active')
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblUser', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblUser', 'Status') IS NOT NULL
   AND OBJECT_ID('dbo.CK_tblUser_Status', 'C') IS NULL
BEGIN
    ALTER TABLE dbo.tblUser
        ADD CONSTRAINT CK_tblUser_Status CHECK ([Status] IN ('Active', 'Inactive'));
END;");

                // 1b. Seed starter Admin and Cashier accounts using dynamic SQL so batch compilation never fails if tblUser is absent
                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblUser', 'U') IS NOT NULL
BEGIN
    EXEC(N'
        IF NOT EXISTS (SELECT 1 FROM dbo.tblUser WHERE Username = ''Admin'')
        BEGIN
            INSERT INTO dbo.tblUser ([Username], [Password], [Role], [IsLocked], [FailedAttempts], [FullName], [Status])
            VALUES (''Admin'', ''admin123'', ''Admin'', 0, 0, ''Administrator'', ''Active'');
        END;

        IF NOT EXISTS (SELECT 1 FROM dbo.tblUser WHERE Username = ''Cashier'')
        BEGIN
            INSERT INTO dbo.tblUser ([Username], [Password], [Role], [IsLocked], [FailedAttempts], [FullName], [Status])
            VALUES (''Cashier'', ''cashier123'', ''Cashier'', 0, 0, ''Cashier'', ''Active'');
        END;
    ');
END;");

                // 2. tblCategory: Description, Notes/Remarks(Optional) & Status
                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblCategory', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblCategory', 'Description') IS NULL
BEGIN
    ALTER TABLE dbo.tblCategory ADD [Description] VARCHAR(255) NULL;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblCategory', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblCategory', 'Notes/Remarks(Optional)') IS NULL
BEGIN
    ALTER TABLE dbo.tblCategory ADD [Notes/Remarks(Optional)] VARCHAR(255) NULL;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblCategory', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblCategory', 'Status') IS NULL
BEGIN
    ALTER TABLE dbo.tblCategory
        ADD [Status] VARCHAR(20) NOT NULL
            CONSTRAINT DF_tblCategory_Status DEFAULT ('Active')
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblCategory', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblCategory', 'Status') IS NOT NULL
BEGIN
    UPDATE dbo.tblCategory
    SET [Status] = 'Active'
    WHERE [Status] IS NULL OR LTRIM(RTRIM([Status])) = '';

    IF OBJECT_ID('dbo.CK_tblCategory_Status', 'C') IS NULL
    BEGIN
        ALTER TABLE dbo.tblCategory
            ADD CONSTRAINT CK_tblCategory_Status CHECK ([Status] IN ('Active', 'Inactive'));
    END;
END;");

                // 3. tblSupplierTable: rename if needed, ContactPerson, Notes/Remarks(Optional) & Status
                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblSupplierTable', 'U') IS NULL AND OBJECT_ID('dbo.tblSupplier', 'U') IS NOT NULL
BEGIN
    EXEC sp_rename 'dbo.tblSupplier', 'tblSupplierTable';
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblSupplierTable', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblSupplierTable', 'ContactPerson') IS NULL
BEGIN
    ALTER TABLE dbo.tblSupplierTable ADD [ContactPerson] VARCHAR(150) NULL;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblSupplierTable', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblSupplierTable', 'Notes/Remarks(Optional)') IS NULL
BEGIN
    ALTER TABLE dbo.tblSupplierTable ADD [Notes/Remarks(Optional)] VARCHAR(255) NULL;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblSupplierTable', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblSupplierTable', 'Status') IS NULL
BEGIN
    ALTER TABLE dbo.tblSupplierTable
        ADD [Status] VARCHAR(20) NOT NULL
            CONSTRAINT DF_tblSupplierTable_Status DEFAULT ('Active')
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblSupplierTable', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblSupplierTable', 'Status') IS NOT NULL
BEGIN
    UPDATE dbo.tblSupplierTable
    SET [Status] = 'Active'
    WHERE [Status] IS NULL OR LTRIM(RTRIM([Status])) = '';

    IF OBJECT_ID('dbo.CK_tblSupplierTable_Status', 'C') IS NULL
    BEGIN
        ALTER TABLE dbo.tblSupplierTable
            ADD CONSTRAINT CK_tblSupplierTable_Status CHECK ([Status] IN ('Active', 'Inactive'));
    END;
END;");

                // 4. tblProducts: Size, Unit, PackSize, ReorderLevel, CostPrice, Status & RowVersion
                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblProducts', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblProducts', 'Size') IS NULL
BEGIN
    ALTER TABLE dbo.tblProducts ADD [Size] VARCHAR(100) NULL;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblProducts', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblProducts', 'Unit') IS NULL
BEGIN
    ALTER TABLE dbo.tblProducts ADD [Unit] VARCHAR(30) NULL;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblProducts', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblProducts', 'PackSize') IS NULL
BEGIN
    ALTER TABLE dbo.tblProducts ADD [PackSize] VARCHAR(100) NULL;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblProducts', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblProducts', 'ReorderLevel') IS NULL
BEGIN
    ALTER TABLE dbo.tblProducts
        ADD [ReorderLevel] DECIMAL(12,2) NOT NULL
            CONSTRAINT DF_tblProducts_ReorderLevel DEFAULT (0)
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblProducts', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblProducts', 'CostPrice') IS NULL
BEGIN
    ALTER TABLE dbo.tblProducts
        ADD [CostPrice] DECIMAL(10,2) NOT NULL
            CONSTRAINT DF_tblProducts_CostPrice DEFAULT (0)
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblProducts', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblProducts', 'Status') IS NULL
BEGIN
    ALTER TABLE dbo.tblProducts
        ADD [Status] VARCHAR(20) NOT NULL
            CONSTRAINT DF_tblProducts_Status DEFAULT ('Active')
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblProducts', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblProducts', 'ProductStatus') IS NOT NULL
BEGIN
    UPDATE dbo.tblProducts
    SET [ProductStatus] = 'Active'
    WHERE [ProductStatus] IS NULL OR LTRIM(RTRIM([ProductStatus])) = '';
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblProducts', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblProducts', 'RowVersion') IS NULL
BEGIN
    ALTER TABLE dbo.tblProducts ADD [RowVersion] ROWVERSION NOT NULL;
END;");

                // 4b. Sales: CashierId, TransactionNumber, CustomerName, SoldAtUtc, SaleDate, SubTotal, DiscountPercent, DiscountAmount, GrandTotal, Total, TotalAmount, Payment, Change
                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Sales', 'CashierId') IS NULL
BEGIN
    ALTER TABLE dbo.Sales ADD [CashierId] INT NULL;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Sales', 'TransactionNumber') IS NULL
BEGIN
    ALTER TABLE dbo.Sales ADD [TransactionNumber] VARCHAR(50) NULL;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Sales', 'CustomerName') IS NULL
BEGIN
    ALTER TABLE dbo.Sales ADD [CustomerName] VARCHAR(150) NULL;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Sales', 'SoldAtUtc') IS NULL
BEGIN
    ALTER TABLE dbo.Sales
        ADD [SoldAtUtc] DATETIME2 NOT NULL
            CONSTRAINT DF_Sales_SoldAtUtc DEFAULT (SYSUTCDATETIME())
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Sales', 'SaleDate') IS NULL
BEGIN
    ALTER TABLE dbo.Sales
        ADD [SaleDate] DATETIME2 NOT NULL
            CONSTRAINT DF_Sales_SaleDate DEFAULT (GETDATE())
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Sales', 'SubTotal') IS NULL
BEGIN
    ALTER TABLE dbo.Sales
        ADD [SubTotal] DECIMAL(12,2) NOT NULL
            CONSTRAINT DF_Sales_SubTotal DEFAULT (0)
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Sales', 'DiscountPercent') IS NULL
BEGIN
    ALTER TABLE dbo.Sales
        ADD [DiscountPercent] DECIMAL(10,2) NOT NULL
            CONSTRAINT DF_Sales_DiscountPercent DEFAULT (0)
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Sales', 'DiscountAmount') IS NULL
BEGIN
    ALTER TABLE dbo.Sales
        ADD [DiscountAmount] DECIMAL(12,2) NOT NULL
            CONSTRAINT DF_Sales_DiscountAmount DEFAULT (0)
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Sales', 'GrandTotal') IS NULL
BEGIN
    ALTER TABLE dbo.Sales
        ADD [GrandTotal] DECIMAL(12,2) NOT NULL
            CONSTRAINT DF_Sales_GrandTotal DEFAULT (0)
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Sales', 'Total') IS NULL
BEGIN
    ALTER TABLE dbo.Sales
        ADD [Total] DECIMAL(12,2) NOT NULL
            CONSTRAINT DF_Sales_Total DEFAULT (0)
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Sales', 'TotalAmount') IS NULL
BEGIN
    ALTER TABLE dbo.Sales
        ADD [TotalAmount] DECIMAL(12,2) NOT NULL
            CONSTRAINT DF_Sales_TotalAmount DEFAULT (0)
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Sales', 'Payment') IS NULL
BEGIN
    ALTER TABLE dbo.Sales
        ADD [Payment] DECIMAL(12,2) NOT NULL
            CONSTRAINT DF_Sales_Payment DEFAULT (0)
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.Sales', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.Sales', 'Change') IS NULL
BEGIN
    ALTER TABLE dbo.Sales
        ADD [Change] DECIMAL(12,2) NOT NULL
            CONSTRAINT DF_Sales_Change DEFAULT (0)
            WITH VALUES;
END;");

                // 5. SaleItems: UnitCost & Subtotal
                Execute(connection, null, @"
IF OBJECT_ID('dbo.SaleItems', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.SaleItems', 'UnitCost') IS NULL
BEGIN
    ALTER TABLE dbo.SaleItems
        ADD [UnitCost] DECIMAL(10,2) NOT NULL
            CONSTRAINT DF_SaleItems_UnitCost DEFAULT (0)
            WITH VALUES;
END;");

                Execute(connection, null, @"
IF OBJECT_ID('dbo.SaleItems', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.SaleItems', 'Subtotal') IS NULL
BEGIN
    ALTER TABLE dbo.SaleItems
        ADD [Subtotal] DECIMAL(12,2) NOT NULL
            CONSTRAINT DF_SaleItems_Subtotal DEFAULT (0)
            WITH VALUES;
END;");

                // 6. StockMovements table for persistent stock-in and adjustment history
                Execute(connection, null, @"
IF OBJECT_ID('dbo.StockMovements', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.StockMovements
    (
        MovementId INT IDENTITY(1,1) PRIMARY KEY,
        MovementDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        ProductId INT NOT NULL,
        ProductName NVARCHAR(150) NOT NULL,
        MovementType NVARCHAR(50) NOT NULL,
        QuantityDelta DECIMAL(18,2) NOT NULL,
        QuantityChange NVARCHAR(50) NOT NULL,
        Reason NVARCHAR(200) NOT NULL,
        DoneBy NVARCHAR(100) NOT NULL
    );
END;");
            }
        }

        internal static SqlCommand Command(
            SqlConnection connection,
            SqlTransaction transaction,
            string sql,
            params object[] parameters)
        {
            var command =
                new SqlCommand(sql, connection, transaction);

            for (int i = 0; i < parameters.Length; i += 2)
            {
                string name = (string)parameters[i];

                object value =
                    parameters[i + 1] ?? DBNull.Value;

                SqlParameter parameter =
                    command.Parameters.AddWithValue(
                        name, value);

                if (value is decimal)
                {
                    parameter.SqlDbType = SqlDbType.Decimal;
                    parameter.Precision = 18;
                    parameter.Scale = 2;
                }
            }

            return command;
        }

        internal static DataTable Table(
            SqlConnection connection,
            SqlTransaction transaction,
            string sql,
            params object[] parameters)
        {
            using (SqlCommand command = Command(
                connection, transaction, sql, parameters))
            using (SqlDataReader reader =
                command.ExecuteReader())
            {
                var table = new DataTable();
                table.Load(reader);
                return table;
            }
        }

        internal static object Scalar(
            SqlConnection connection,
            SqlTransaction transaction,
            string sql,
            params object[] parameters)
        {
            using (SqlCommand command = Command(
                connection, transaction, sql, parameters))
            {
                return command.ExecuteScalar();
            }
        }

        internal static int Execute(
            SqlConnection connection,
            SqlTransaction transaction,
            string sql,
            params object[] parameters)
        {
            using (SqlCommand command = Command(
                connection, transaction, sql, parameters))
            {
                return command.ExecuteNonQuery();
            }
        }

        internal static void RequireRow(int count)
        {
            if (count != 1)
                throw new InvalidOperationException(
                    "Record not found or changed. Refresh and try again.");
        }
    }

    internal abstract class RepositoryBase
    {
        protected readonly Database Db;
        protected readonly SessionContext Session;

        protected RepositoryBase(
            Database database,
            SessionContext session)
        {
            Db = database;
            Session = session;
        }

        protected T Run<T>(
            bool adminOnly,
            Func<SqlConnection, SqlTransaction, T> operation)
        {
            using (SqlConnection connection = Db.Open())
            using (SqlTransaction transaction =
                connection.BeginTransaction(
                    IsolationLevel.Serializable))
            {
                try
                {
                    Session.Demand(
                        connection, transaction, adminOnly);

                    T result =
                        operation(connection, transaction);

                    transaction.Commit();
                    return result;
                }
                catch
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (SqlException)
                    {
                    }
                    catch (InvalidOperationException)
                    {
                    }

                    throw;
                }
            }
        }
    }
}