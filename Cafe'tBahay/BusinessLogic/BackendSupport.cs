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

            var db = new Database(connectionString);
            db.EnsureSchema();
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

            var db = new Database(connectionString);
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
                        @"IF OBJECT_ID('dbo.StockMovements', 'U') IS NULL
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
                          END;

                          INSERT INTO dbo.StockMovements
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

            var db = new Database(connectionString);
            using (SqlConnection connection = db.Open())
            {
                DataTable rows = Database.Table(
                    connection,
                    null,
                    @"IF OBJECT_ID('dbo.StockMovements', 'U') IS NULL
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
                      END;

                      SELECT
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
                // 1. tblUser: FullName, Status column & check constraint
                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblUser', 'U') IS NOT NULL
BEGIN
    IF COL_LENGTH('dbo.tblUser', 'FullName') IS NULL
    BEGIN
        ALTER TABLE dbo.tblUser
            ADD [FullName] VARCHAR(150) NULL;
    END;

    IF COL_LENGTH('dbo.tblUser', 'Status') IS NULL
    BEGIN
        ALTER TABLE dbo.tblUser
            ADD [Status] VARCHAR(20) NOT NULL
                CONSTRAINT DF_tblUser_Status DEFAULT ('Active')
                WITH VALUES;
    END;

    IF OBJECT_ID('dbo.CK_tblUser_Status', 'C') IS NULL
    BEGIN
        ALTER TABLE dbo.tblUser
            ADD CONSTRAINT CK_tblUser_Status
                CHECK ([Status] IN ('Active', 'Inactive'));
    END;
END;");

                // 2. tblCategory: Status column & check constraint
                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblCategory', 'U') IS NOT NULL
BEGIN
    IF COL_LENGTH('dbo.tblCategory', 'Status') IS NULL
    BEGIN
        ALTER TABLE dbo.tblCategory
            ADD [Status] VARCHAR(20) NOT NULL
                CONSTRAINT DF_tblCategory_Status DEFAULT ('Active')
                WITH VALUES;
    END;

    UPDATE dbo.tblCategory
    SET [Status] = 'Active'
    WHERE [Status] IS NULL OR LTRIM(RTRIM([Status])) = '';

    IF OBJECT_ID('dbo.CK_tblCategory_Status', 'C') IS NULL
    BEGIN
        ALTER TABLE dbo.tblCategory
            ADD CONSTRAINT CK_tblCategory_Status
                CHECK ([Status] IN ('Active', 'Inactive'));
    END;
END;");

                // 3. tblSupplierTable: widen columns, default & check constraint on Status
                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblSupplierTable', 'U') IS NULL AND OBJECT_ID('dbo.tblSupplier', 'U') IS NOT NULL
BEGIN
    EXEC sp_rename 'dbo.tblSupplier', 'tblSupplierTable';
END;

IF OBJECT_ID('dbo.tblSupplierTable', 'U') IS NOT NULL
BEGIN
    IF COL_LENGTH('dbo.tblSupplierTable', 'SupplierName') IS NOT NULL
        ALTER TABLE dbo.tblSupplierTable ALTER COLUMN [SupplierName] VARCHAR(150) NOT NULL;

    IF COL_LENGTH('dbo.tblSupplierTable', 'ProductSupplied') IS NOT NULL
        ALTER TABLE dbo.tblSupplierTable ALTER COLUMN [ProductSupplied] VARCHAR(200) NULL;

    IF COL_LENGTH('dbo.tblSupplierTable', 'ContactPerson') IS NULL
        ALTER TABLE dbo.tblSupplierTable ALTER COLUMN [ContactPerson] VARCHAR(150) NULL;

    IF COL_LENGTH('dbo.tblSupplierTable', 'ContactNumber') IS NOT NULL
        ALTER TABLE dbo.tblSupplierTable ALTER COLUMN [ContactNumber] VARCHAR(30) NULL;

    IF COL_LENGTH('dbo.tblSupplierTable', 'EmailAddress') IS NOT NULL
        ALTER TABLE dbo.tblSupplierTable ALTER COLUMN [EmailAddress] VARCHAR(254) NULL;

    IF COL_LENGTH('dbo.tblSupplierTable', 'Address') IS NOT NULL
        ALTER TABLE dbo.tblSupplierTable ALTER COLUMN [Address] VARCHAR(500) NOT NULL;

    IF COL_LENGTH('dbo.tblSupplierTable', 'Notes/Remarks(Optional)') IS NOT NULL
        ALTER TABLE dbo.tblSupplierTable ALTER COLUMN [Notes/Remarks(Optional)] VARCHAR(1000) NULL;

    IF COL_LENGTH('dbo.tblSupplierTable', 'Status') IS NOT NULL
    BEGIN
        IF OBJECT_ID('dbo.DF_tblSupplierTable_Status', 'D') IS NULL
        BEGIN
            ALTER TABLE dbo.tblSupplierTable
                ADD CONSTRAINT DF_tblSupplierTable_Status DEFAULT ('Active') FOR [Status];
        END;

        UPDATE dbo.tblSupplierTable
        SET [Status] = 'Active'
        WHERE [Status] IS NULL OR LTRIM(RTRIM([Status])) = '';

        ALTER TABLE dbo.tblSupplierTable ALTER COLUMN [Status] VARCHAR(20) NOT NULL;

        IF OBJECT_ID('dbo.CK_tblSupplierTable_Status', 'C') IS NULL
        BEGIN
            ALTER TABLE dbo.tblSupplierTable
                ADD CONSTRAINT CK_tblSupplierTable_Status
                    CHECK ([Status] IN ('Active', 'Inactive'));
        END;
    END;
END;");

                // 4. tblProducts: new columns, backfill, column sizes, defaults & check constraints
                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblProducts', 'U') IS NOT NULL
BEGIN
    IF COL_LENGTH('dbo.tblProducts', 'Size') IS NULL
        ALTER TABLE dbo.tblProducts ADD [Size] VARCHAR(100) NULL;

    IF COL_LENGTH('dbo.tblProducts', 'Unit') IS NULL
        ALTER TABLE dbo.tblProducts ADD [Unit] VARCHAR(30) NULL;

    IF COL_LENGTH('dbo.tblProducts', 'PackSize') IS NULL
        ALTER TABLE dbo.tblProducts ADD [PackSize] VARCHAR(100) NULL;

    IF COL_LENGTH('dbo.tblProducts', 'ReorderLevel') IS NULL
        ALTER TABLE dbo.tblProducts
            ADD [ReorderLevel] DECIMAL(12,2) NOT NULL
                CONSTRAINT DF_tblProducts_ReorderLevel DEFAULT (0);

    IF COL_LENGTH('dbo.tblProducts', 'ProductName') IS NOT NULL
    BEGIN
        UPDATE dbo.tblProducts
        SET [ProductName] = 'Unnamed Product'
        WHERE [ProductName] IS NULL OR LTRIM(RTRIM([ProductName])) = '';

        ALTER TABLE dbo.tblProducts ALTER COLUMN [ProductName] VARCHAR(150) NOT NULL;
    END;

    IF COL_LENGTH('dbo.tblProducts', 'Price') IS NOT NULL
    BEGIN
        UPDATE dbo.tblProducts
        SET [Price] = 1.00
        WHERE [Price] IS NULL OR [Price] <= 0;

        ALTER TABLE dbo.tblProducts ALTER COLUMN [Price] DECIMAL(10,2) NOT NULL;

        IF OBJECT_ID('dbo.CK_tblProducts_Price', 'C') IS NULL
            ALTER TABLE dbo.tblProducts
                ADD CONSTRAINT CK_tblProducts_Price CHECK ([Price] > 0);
    END;

    IF COL_LENGTH('dbo.tblProducts', 'StockQuantity') IS NOT NULL
    BEGIN
        UPDATE dbo.tblProducts
        SET [StockQuantity] = 0
        WHERE [StockQuantity] IS NULL OR [StockQuantity] < 0;

        ALTER TABLE dbo.tblProducts ALTER COLUMN [StockQuantity] DECIMAL(12,2) NOT NULL;

        IF OBJECT_ID('dbo.DF_tblProducts_StockQuantity', 'D') IS NULL
            ALTER TABLE dbo.tblProducts
                ADD CONSTRAINT DF_tblProducts_StockQuantity DEFAULT (0) FOR [StockQuantity];

        IF OBJECT_ID('dbo.CK_tblProducts_StockQuantity', 'C') IS NULL
            ALTER TABLE dbo.tblProducts
                ADD CONSTRAINT CK_tblProducts_StockQuantity CHECK ([StockQuantity] >= 0);
    END;

    IF COL_LENGTH('dbo.tblProducts', 'ProductStatus') IS NOT NULL
    BEGIN
        UPDATE dbo.tblProducts
        SET [ProductStatus] = 'Active'
        WHERE [ProductStatus] IS NULL OR LTRIM(RTRIM([ProductStatus])) = '';

        ALTER TABLE dbo.tblProducts ALTER COLUMN [ProductStatus] VARCHAR(20) NOT NULL;

        IF OBJECT_ID('dbo.DF_tblProducts_ProductStatus', 'D') IS NULL
            ALTER TABLE dbo.tblProducts
                ADD CONSTRAINT DF_tblProducts_ProductStatus DEFAULT ('Active') FOR [ProductStatus];

        IF OBJECT_ID('dbo.CK_tblProducts_ProductStatus', 'C') IS NULL
            ALTER TABLE dbo.tblProducts
                ADD CONSTRAINT CK_tblProducts_ProductStatus
                    CHECK ([ProductStatus] IN ('Active', 'Inactive'));
    END;

    IF COL_LENGTH('dbo.tblProducts', 'ReorderLevel') IS NOT NULL
        AND OBJECT_ID('dbo.CK_tblProducts_ReorderLevel', 'C') IS NULL
    BEGIN
        ALTER TABLE dbo.tblProducts
            ADD CONSTRAINT CK_tblProducts_ReorderLevel CHECK ([ReorderLevel] >= 0);
    END;
END;");

                // 5a. Add CostPrice column on dbo.tblProducts in its own batch
                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblProducts', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblProducts', 'CostPrice') IS NULL
BEGIN
    ALTER TABLE dbo.tblProducts
        ADD [CostPrice] DECIMAL(10,2) NOT NULL
            CONSTRAINT DF_tblProducts_CostPrice DEFAULT (0)
            WITH VALUES;
END;");

                // 5b. Add check constraint on CostPrice after column exists
                Execute(connection, null, @"
IF OBJECT_ID('dbo.tblProducts', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.tblProducts', 'CostPrice') IS NOT NULL
   AND OBJECT_ID('dbo.CK_tblProducts_CostPrice', 'C') IS NULL
BEGIN
    ALTER TABLE dbo.tblProducts
        ADD CONSTRAINT CK_tblProducts_CostPrice CHECK ([CostPrice] >= 0);
END;");

                // 5c. Add UnitCost column on dbo.SaleItems in its own batch
                Execute(connection, null, @"
IF OBJECT_ID('dbo.SaleItems', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.SaleItems', 'UnitCost') IS NULL
BEGIN
    ALTER TABLE dbo.SaleItems
        ADD [UnitCost] DECIMAL(10,2) NOT NULL
            CONSTRAINT DF_SaleItems_UnitCost DEFAULT (0)
            WITH VALUES;
END;");

                // 5d. Add check constraint on UnitCost after column exists
                Execute(connection, null, @"
IF OBJECT_ID('dbo.SaleItems', 'U') IS NOT NULL
   AND COL_LENGTH('dbo.SaleItems', 'UnitCost') IS NOT NULL
   AND OBJECT_ID('dbo.CK_SaleItems_UnitCost', 'C') IS NULL
BEGIN
    ALTER TABLE dbo.SaleItems
        ADD CONSTRAINT CK_SaleItems_UnitCost CHECK ([UnitCost] >= 0);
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