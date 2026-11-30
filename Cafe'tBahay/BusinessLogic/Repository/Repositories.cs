using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BusinessLogic.Repository
{
    internal sealed class UserRepository : RepositoryBase
    {
        internal UserRepository(
            Database database,
            SessionContext session)
            : base(database, session)
        {
        }

        internal UserAccount Login(
            string username,
            string password)
        {
            Session.Logout();

            using (var connection = Db.Open())
            using (var transaction = connection.BeginTransaction(
                IsolationLevel.Serializable))
            {
                DataTable table = Database.Table(
                    connection,
                    transaction,
                    @"SELECT
                        UserID AS Id,
                        Username,
                        [Password],
                        Role,
                        ISNULL([Status], 'Active') AS Status,
                        IsLocked,
                        FailedAttempts
                      FROM dbo.tblUser WITH (UPDLOCK, HOLDLOCK)
                      WHERE Username = @username",
                    "@username", username);

                if (table.Rows.Count == 0)
                {
                    transaction.Commit();
                    throw new UnauthorizedAccessException(
                        "Username does not exist.");
                }

                DataRow row = table.Rows[0];
                int id = Convert.ToInt32(row["Id"]);

                if (Convert.ToBoolean(row["IsLocked"]))
                {
                    transaction.Commit();
                    throw new UnauthorizedAccessException(
                        "Account locked. Contact an Admin.");
                }

                string status = table.Columns.Contains("Status") && !row.IsNull("Status")
                    ? Convert.ToString(row["Status"])
                    : "Active";

                if (string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase))
                {
                    transaction.Commit();
                    throw new UnauthorizedAccessException(
                        "Account is inactive. Contact an Admin.");
                }

                string role = Convert.ToString(row["Role"]);

                if (role != "Admin" && role != "Cashier")
                {
                    transaction.Commit();
                    throw new UnauthorizedAccessException(
                        "Invalid saved role.");
                }

                string storedPassword = row.IsNull("Password") ? string.Empty : Convert.ToString(row["Password"]);
                bool validPassword = (password == storedPassword);

                if (!validPassword)
                {
                    int attempts = Convert.ToInt32(row["FailedAttempts"]) + 1;
                    bool locked = attempts >= 3;

                    Database.Execute(
                        connection,
                        transaction,
                        @"UPDATE dbo.tblUser
                          SET FailedAttempts = @attempts,
                              IsLocked = @locked
                          WHERE UserID = @id",
                        "@attempts", attempts,
                        "@locked", locked,
                        "@id", id);

                    transaction.Commit();

                    throw new UnauthorizedAccessException(
                        locked
                            ? "Account locked after three incorrect passwords."
                            : "Incorrect password.");
                }

                Database.Execute(
                    connection,
                    transaction,
                    @"UPDATE dbo.tblUser
                      SET FailedAttempts = 0
                      WHERE UserID = @id",
                    "@id", id);

                transaction.Commit();

                Session.UserId = id;

                return new UserAccount
                {
                    Id = id,
                    Username = Convert.ToString(row["Username"]),
                    Role = role,
                    FailedAttempts = 0,
                    IsLocked = false
                };
            }
        }

        internal DataTable GetAll()
        {
            return Run(true, (connection, transaction) =>
                Database.Table(
                    connection,
                    transaction,
                    @"SELECT
                        UserID AS Id,
                        ISNULL([FullName], '') AS FullName,
                        Username,
                        Role,
                        ISNULL([Status], 'Active') AS Status,
                        IsLocked,
                        FailedAttempts
                      FROM dbo.tblUser
                      ORDER BY Username"));
        }

        internal void SetStatus(int id, string status)
        {
            Run(true, (connection, transaction) =>
            {
                if (Session.UserId == id && status == "Inactive")
                    throw new InvalidOperationException(
                        "You cannot deactivate your signed-in account.");

                DataTable users = Database.Table(
                    connection,
                    transaction,
                    @"SELECT UserID AS Id, Role, ISNULL([Status], 'Active') AS Status
                      FROM dbo.tblUser WITH (UPDLOCK, HOLDLOCK)");

                DataRow[] target = users.Select("Id = " + id);
                if (target.Length != 1)
                    throw new InvalidOperationException("User not found.");

                bool isAdmin = Convert.ToString(target[0]["Role"]) == "Admin";
                if (isAdmin && status == "Inactive")
                {
                    int activeAdmins = 0;
                    foreach (DataRow r in users.Rows)
                    {
                        int rowId = Convert.ToInt32(r["Id"]);
                        string rowRole = Convert.ToString(r["Role"]);
                        string rowStatus = Convert.ToString(r["Status"]);
                        if (rowId != id && rowRole == "Admin" && rowStatus == "Active")
                            activeAdmins++;
                    }

                    if (activeAdmins < 1)
                        throw new InvalidOperationException(
                            "The last active Admin cannot be deactivated.");
                }

                Database.RequireRow(Database.Execute(
                    connection,
                    transaction,
                    @"UPDATE dbo.tblUser
                      SET [Status] = @status
                      WHERE UserID = @id",
                    "@status", status,
                    "@id", id));

                return 0;
            });
        }

        internal int Create(
             string username,
             string password,
             string role,
             string fullName = null)
        {
            return Run(true, (connection, transaction) =>
                Convert.ToInt32(Database.Scalar(
                    connection,
                    transaction,
                    @"INSERT INTO dbo.tblUser
                        (Username, [Password], Role, [FullName])
                      OUTPUT INSERTED.UserID
                      VALUES (@username, @password, @role, @fullName)",
                    "@username", username,
                    "@password", password,
                    "@role", role,
                    "@fullName", string.IsNullOrWhiteSpace(fullName) ? (object)DBNull.Value : fullName.Trim())));
        }

        internal void UpdateFullName(int id, string fullName)
        {
            Run(true, (connection, transaction) =>
            {
                Database.RequireRow(Database.Execute(
                    connection,
                    transaction,
                    @"UPDATE dbo.tblUser
                      SET [FullName] = @fullName
                      WHERE UserID = @id",
                    "@fullName", string.IsNullOrWhiteSpace(fullName) ? (object)DBNull.Value : fullName.Trim(),
                    "@id", id));

                return 0;
            });
        }

        internal void ChangeRole(int id, string role)
        {
            Run(true, (connection, transaction) =>
            {
                if (Session.UserId == id)
                    throw new InvalidOperationException(
                        "Use another Admin account to change this account.");

                DataTable users = Database.Table(
                    connection,
                    transaction,
                    @"SELECT UserID AS Id, Role
                      FROM dbo.tblUser WITH (UPDLOCK, HOLDLOCK)");

                DataRow[] target =
                    users.Select("Id = " + id);

                if (target.Length != 1)
                    throw new InvalidOperationException(
                        "User not found.");

                bool isAdmin =
                    Convert.ToString(target[0]["Role"])
                    == "Admin";

                if (isAdmin &&
                    role != "Admin" &&
                    users.Select("Role = 'Admin'").Length <= 1)
                {
                    throw new InvalidOperationException(
                        "The last Admin cannot be downgraded.");
                }

                Database.RequireRow(Database.Execute(
                    connection,
                    transaction,
                    @"UPDATE dbo.tblUser
                      SET Role = @role
                      WHERE UserID = @id",
                    "@role", role,
                    "@id", id));

                return 0;
            });
        }

        internal void Delete(int id)
        {
            Run(true, (connection, transaction) =>
            {
                if (Session.UserId == id)
                    throw new InvalidOperationException(
                        "You cannot delete your signed-in account.");

                DataTable users = Database.Table(
                    connection,
                    transaction,
                    @"SELECT UserID AS Id, Role
                      FROM dbo.tblUser WITH (UPDLOCK, HOLDLOCK)");

                DataRow[] target =
                    users.Select("Id = " + id);

                if (target.Length != 1)
                    throw new InvalidOperationException(
                        "User not found.");

                bool isAdmin =
                    Convert.ToString(target[0]["Role"])
                    == "Admin";

                if (isAdmin &&
                    users.Select("Role = 'Admin'").Length <= 1)
                {
                    throw new InvalidOperationException(
                        "The last Admin cannot be deleted.");
                }

                if (users.Rows.Count <= 2)
                    throw new InvalidOperationException(
                        "At least two accounts must remain.");

                Database.RequireRow(Database.Execute(
                    connection,
                    transaction,
                    @"DELETE FROM dbo.tblUser
                      WHERE UserID = @id",
                    "@id", id));

                return 0;
            });
        }

        internal void ResetPassword(
            int id,
            string plainPassword)
        {
            Run(true, (connection, transaction) =>
            {
                Database.RequireRow(Database.Execute(
                    connection,
                    transaction,
                    @"UPDATE dbo.tblUser
                      SET [Password] = @password,
                          FailedAttempts = 0,
                          IsLocked = 0
                      WHERE UserID = @id",
                    "@password", plainPassword,
                    "@id", id));

                return 0;
            });
        }

        internal void Bootstrap(
            string adminUsername,
            string adminPassword,
            string cashierUsername,
            string cashierPassword)
        {
            using (var connection = Db.Open())
            using (var transaction = connection.BeginTransaction(
                IsolationLevel.Serializable))
            {
                DataTable users = Database.Table(
                    connection,
                    transaction,
                    @"SELECT UserID, Username, [Password]
                      FROM dbo.tblUser WITH (UPDLOCK, HOLDLOCK)");

                foreach (DataRow row in users.Rows)
                {
                    if (!row.IsNull("Password"))
                        throw new InvalidOperationException(
                            "Initial setup is already closed. Log in as an Admin to reset passwords.");
                }

                const string sql = @"
                    IF EXISTS
                    (
                        SELECT 1
                        FROM dbo.tblUser
                        WHERE Username = @username
                    )
                    BEGIN
                        UPDATE dbo.tblUser
                        SET [Password] = @password,
                            Role = @role,
                            FailedAttempts = 0,
                            IsLocked = 0
                        WHERE Username = @username;
                    END
                    ELSE
                    BEGIN
                        INSERT INTO dbo.tblUser
                            (Username, [Password], Role)
                        VALUES (@username, @password, @role);
                    END;";

                Database.Execute(
                    connection,
                    transaction,
                    sql,
                    "@username", adminUsername,
                    "@password", adminPassword,
                    "@role", "Admin");

                Database.Execute(
                    connection,
                    transaction,
                    sql,
                    "@username", cashierUsername,
                    "@password", cashierPassword,
                    "@role", "Cashier");

                transaction.Commit();
            }
        }
    }

    internal sealed class SupplierRepository : RepositoryBase
    {
        internal SupplierRepository(
            Database database,
            SessionContext session)
            : base(database, session)
        {
        }

        internal DataTable GetAll()
        {
            return Run(true, (connection, transaction) =>
                Database.Table(
                    connection,
                    transaction,
                    @"SELECT
                        [SupplierID] AS Id,
                        [SupplierName] AS SupplierName,
                        [ProductSupplied] AS ProductsSupplied,
                        [ContactPerson] AS ContactPerson,
                        [ContactNumber] AS ContactNumber,
                        [EmailAddress] AS Email,
                        [Address] AS Address,
                        ISNULL([Status], 'Active') AS Status,
                        [Notes/Remarks(Optional)] AS Notes
                      FROM dbo.tblSupplierTable
                      ORDER BY [SupplierName]"));
        }

        internal DataTable Lookup()
        {
            return Run(false, (connection, transaction) =>
                Database.Table(
                    connection,
                    transaction,
                    @"SELECT
                        [SupplierID] AS Id,
                        [SupplierName] AS Name
                      FROM dbo.tblSupplierTable
                      WHERE ISNULL([Status], 'Active') = 'Active'
                      ORDER BY [SupplierName]"));
        }

        internal int Add(Supplier supplier)
        {
            string name = (supplier.SupplierName ?? supplier.Name ?? string.Empty).Trim();
            string productsSupplied = supplier.ProductsSupplied?.Trim();
            string contactPerson = supplier.ContactPerson?.Trim();
            string contactNumber = supplier.ContactNumber?.Trim();
            string email = (supplier.EmailAddress ?? supplier.Email ?? string.Empty).Trim();
            string address = (supplier.Address ?? string.Empty).Trim();
            string notes = supplier.Notes?.Trim();
            string status = NormalizeStatus(supplier.Status);

            return Run(true, (connection, transaction) =>
                Convert.ToInt32(Database.Scalar(
                    connection,
                    transaction,
                    @"INSERT INTO dbo.tblSupplierTable
                        ([SupplierName], [ProductSupplied], [ContactPerson],
                         [ContactNumber], [EmailAddress], [Address],
                         [Status], [Notes/Remarks(Optional)])
                      OUTPUT INSERTED.[SupplierID]
                      VALUES (@name, @products, @contactPerson,
                              @contactNumber, @email, @address,
                              @status, @notes)",
                    "@name", name,
                    "@products", (object)productsSupplied ?? DBNull.Value,
                    "@contactPerson", (object)contactPerson ?? DBNull.Value,
                    "@contactNumber", (object)contactNumber ?? DBNull.Value,
                    "@email", (object)email ?? DBNull.Value,
                    "@address", address,
                    "@status", status,
                    "@notes", (object)notes ?? DBNull.Value)));
        }

        internal void Update(Supplier supplier)
        {
            string name = (supplier.SupplierName ?? supplier.Name ?? string.Empty).Trim();
            string productsSupplied = supplier.ProductsSupplied?.Trim();
            string contactPerson = supplier.ContactPerson?.Trim();
            string contactNumber = supplier.ContactNumber?.Trim();
            string email = (supplier.EmailAddress ?? supplier.Email ?? string.Empty).Trim();
            string address = (supplier.Address ?? string.Empty).Trim();
            string notes = supplier.Notes?.Trim();
            string status = NormalizeStatus(supplier.Status);

            Run(true, (connection, transaction) =>
            {
                Database.RequireRow(Database.Execute(
                    connection,
                    transaction,
                    @"UPDATE dbo.tblSupplierTable
                      SET [SupplierName] = @name,
                          [ProductSupplied] = @products,
                          [ContactPerson] = @contactPerson,
                          [ContactNumber] = @contactNumber,
                          [EmailAddress] = @email,
                          [Address] = @address,
                          [Status] = @status,
                          [Notes/Remarks(Optional)] = @notes
                      WHERE [SupplierID] = @id",
                    "@name", name,
                    "@products", (object)productsSupplied ?? DBNull.Value,
                    "@contactPerson", (object)contactPerson ?? DBNull.Value,
                    "@contactNumber", (object)contactNumber ?? DBNull.Value,
                    "@email", (object)email ?? DBNull.Value,
                    "@address", address,
                    "@status", status,
                    "@notes", (object)notes ?? DBNull.Value,
                    "@id", supplier.Id));

                return 0;
            });
        }

        internal void Deactivate(int supplierId)
        {
            Run(true, (connection, transaction) =>
            {
                Database.RequireRow(Database.Execute(
                    connection,
                    transaction,
                    @"UPDATE dbo.tblSupplierTable
                      SET [Status] = 'Inactive'
                      WHERE [SupplierID] = @id",
                    "@id", supplierId));

                return 0;
            });
        }

        internal void Delete(int supplierId)
        {
            Run(true, (connection, transaction) =>
            {
                Database.RequireRow(Database.Execute(
                    connection,
                    transaction,
                    @"DELETE FROM dbo.tblSupplierTable
                      WHERE [SupplierID] = @id",
                    "@id", supplierId));

                return 0;
            });
        }

        private static string NormalizeStatus(string status)
        {
            return string.Equals(status?.Trim(), "Inactive", StringComparison.OrdinalIgnoreCase)
                ? "Inactive"
                : "Active";
        }
    }

    internal sealed class CategoryRepository : RepositoryBase
    {
        internal CategoryRepository(
            Database database,
            SessionContext session)
            : base(database, session)
        {
        }

        internal DataTable GetAll()
        {
            return Run(true, (connection, transaction) =>
                Database.Table(
                    connection,
                    transaction,
                    @"SELECT
                        [CategoryID] AS Id,
                        [CategoryName] AS Name,
                        [Description] AS Description,
                        [Notes/Remarks(Optional)] AS Notes,
                        ISNULL([Status], 'Active') AS Status
                      FROM dbo.tblCategory
                      ORDER BY [CategoryName]"));
        }

        internal DataTable Lookup()
        {
            return Run(false, (connection, transaction) =>
                Database.Table(
                    connection,
                    transaction,
                    @"SELECT
                        [CategoryID] AS Id,
                        [CategoryName] AS Name
                      FROM dbo.tblCategory
                      ORDER BY [CategoryName]"));
        }

        internal int Add(Category category)
        {
            string status = string.IsNullOrWhiteSpace(category.Status)
                ? "Active"
                : category.Status.Trim();

            return Run(true, (connection, transaction) =>
                Convert.ToInt32(Database.Scalar(
                    connection,
                    transaction,
                    @"INSERT INTO dbo.tblCategory
                        ([CategoryName], [Description],
                         [Notes/Remarks(Optional)], [Status])
                      OUTPUT INSERTED.[CategoryID]
                      VALUES (@name, @description, @notes, @status)",
                    "@name", category.Name,
                    "@description", category.Description,
                    "@notes", category.Notes,
                    "@status", status)));
        }

        internal void Update(Category category)
        {
            string status = string.IsNullOrWhiteSpace(category.Status)
                ? "Active"
                : category.Status.Trim();

            Run(true, (connection, transaction) =>
            {
                Database.RequireRow(Database.Execute(
                    connection,
                    transaction,
                    @"UPDATE dbo.tblCategory
                      SET [CategoryName] = @name,
                          [Description] = @description,
                          [Notes/Remarks(Optional)] = @notes,
                          [Status] = @status
                      WHERE [CategoryID] = @id",
                    "@name", category.Name,
                    "@description", category.Description,
                    "@notes", category.Notes,
                    "@status", status,
                    "@id", category.Id));

                return 0;
            });
        }
    }

    internal sealed class ProductRepository : RepositoryBase
    {
        internal ProductRepository(
            Database database,
            SessionContext session)
            : base(database, session)
        {
        }

        internal DataTable GetAll()
        {
            return Run(true, (connection, transaction) =>
                Database.Table(
                    connection,
                    transaction,
                    @"SELECT
                        p.[ProductID] AS Id,
                        p.[ProductName] AS Name,
                        p.[CategoryID] AS CategoryId,
                        c.[CategoryName] AS CategoryName,
                        p.[SupplierID] AS SupplierId,
                        s.[SupplierName] AS SupplierName,
                        ISNULL(p.[Size], '') AS Size,
                        ISNULL(p.[Unit], '') AS Unit,
                        ISNULL(p.[PackSize], '') AS PackSize,
                        ISNULL(p.[CostPrice], 0) AS CostPrice,
                        p.Price,
                        p.[StockQuantity] AS StockQuantity,
                        ISNULL(p.[ReorderLevel], 0) AS ReorderLevel,
                        ISNULL(p.[ProductStatus], 'Active') AS Status,
                        p.RowVersion
                      FROM dbo.tblProducts p
                      LEFT JOIN dbo.tblCategory c
                        ON c.[CategoryID] = p.[CategoryID]
                      LEFT JOIN dbo.tblSupplierTable s
                        ON s.[SupplierID] = p.[SupplierID]
                      ORDER BY p.[ProductName], p.[Size]"));
        }

        internal int Add(Product product)
        {
            string name = (product.ProductName ?? product.Name ?? string.Empty).Trim();
            string size = product.Size?.Trim();
            string unit = product.Unit?.Trim();
            string packSize = product.PackSize?.Trim();
            string status = NormalizeStatus(product.Status);

            return Run(true, (connection, transaction) =>
                Convert.ToInt32(Database.Scalar(
                    connection,
                    transaction,
                    @"INSERT INTO dbo.tblProducts
                        ([ProductName], [CategoryID], [SupplierID],
                         [Size], [Unit], [PackSize],
                         [CostPrice], Price, [StockQuantity], [ReorderLevel], [ProductStatus])
                      OUTPUT INSERTED.[ProductID]
                      VALUES
                        (@name, @category, @supplier,
                         @size, @unit, @packSize,
                         @costPrice, @price, @stock, @reorder, @status)",
                    "@name", name,
                    "@category", product.CategoryId,
                    "@supplier", product.SupplierId,
                    "@size", (object)size ?? DBNull.Value,
                    "@unit", (object)unit ?? DBNull.Value,
                    "@packSize", (object)packSize ?? DBNull.Value,
                    "@costPrice", product.CostPrice,
                    "@price", product.Price,
                    "@stock", product.StockQuantity,
                    "@reorder", product.ReorderLevel,
                    "@status", status)));
        }

        internal void Update(Product product)
        {
            string name = (product.ProductName ?? product.Name ?? string.Empty).Trim();
            string size = product.Size?.Trim();
            string unit = product.Unit?.Trim();
            string packSize = product.PackSize?.Trim();
            string status = NormalizeStatus(product.Status);

            Run(true, (connection, transaction) =>
            {
                Database.RequireRow(Database.Execute(
                    connection,
                    transaction,
                    @"UPDATE dbo.tblProducts
                      SET [ProductName] = @name,
                          [CategoryID] = @category,
                          [SupplierID] = @supplier,
                          [Size] = @size,
                          [Unit] = @unit,
                          [PackSize] = @packSize,
                          [CostPrice] = @costPrice,
                          Price = @price,
                          [StockQuantity] = @stock,
                          [ReorderLevel] = @reorder,
                          [ProductStatus] = @status
                      WHERE [ProductID] = @id
                        AND RowVersion = @version",
                    "@name", name,
                    "@category", product.CategoryId,
                    "@supplier", product.SupplierId,
                    "@size", (object)size ?? DBNull.Value,
                    "@unit", (object)unit ?? DBNull.Value,
                    "@packSize", (object)packSize ?? DBNull.Value,
                    "@costPrice", product.CostPrice,
                    "@price", product.Price,
                    "@stock", product.StockQuantity,
                    "@reorder", product.ReorderLevel,
                    "@status", status,
                    "@id", product.Id,
                    "@version", product.RowVersion));

                return 0;
            });
        }

        internal void Deactivate(int id)
        {
            Run(true, (connection, transaction) =>
            {
                Database.RequireRow(Database.Execute(
                    connection,
                    transaction,
                    @"UPDATE dbo.tblProducts
                      SET [ProductStatus] = 'Inactive'
                      WHERE [ProductID] = @id",
                    "@id", id));

                return 0;
            });
        }

        internal DataTable Search(
            string keyword,
            int? categoryId)
        {
            return Run(false, (connection, transaction) =>
            {
                if (categoryId.HasValue)
                {
                    int count = Convert.ToInt32(
                        Database.Scalar(
                            connection,
                            transaction,
                            @"SELECT COUNT(*)
                              FROM dbo.tblCategory
                              WHERE [CategoryID] = @id",
                            "@id", categoryId.Value));

                    if (count == 0)
                        throw new ArgumentException(
                            "Category not found.");
                }

                string role = Convert.ToString(
                    Database.Scalar(
                        connection,
                        transaction,
                        @"SELECT Role
                          FROM dbo.tblUser
                          WHERE UserID = @id",
                        "@id", Session.UserId.Value));

                string escapedKeyword = keyword
                    .Replace("~", "~~")
                    .Replace("%", "~%")
                    .Replace("_", "~_")
                    .Replace("[", "~[");

                return Database.Table(
                    connection,
                    transaction,
                    @"SELECT
                        p.[ProductID] AS Id,
                        p.[ProductName] AS Name,
                        p.[CategoryID] AS CategoryId,
                        c.[CategoryName] AS Category,
                        p.[SupplierID] AS SupplierId,
                        s.[SupplierName] AS SupplierName,
                        ISNULL(p.[Size], '') AS Size,
                        ISNULL(p.[Unit], '') AS Unit,
                        ISNULL(p.[CostPrice], 0) AS CostPrice,
                        p.Price,
                        p.[StockQuantity] AS StockQuantity,
                        p.[ProductStatus] AS Status,
                        p.RowVersion,

                        CASE
                            WHEN p.[StockQuantity] <= 0
                                THEN 'Out of Stock'
                            WHEN p.[StockQuantity] <= ISNULL(p.[ReorderLevel], 0)
                                THEN 'Low Stock'
                            ELSE 'In Stock'
                        END AS StockStatus

                      FROM dbo.tblProducts p

                      INNER JOIN dbo.tblCategory c
                        ON c.[CategoryID] = p.[CategoryID]

                      LEFT JOIN dbo.tblSupplierTable s
                        ON s.[SupplierID] = p.[SupplierID]

                      WHERE
                        p.[ProductName]
                            COLLATE Latin1_General_100_CI_AS
                            LIKE @keyword ESCAPE '~'

                        AND (@category IS NULL
                             OR p.[CategoryID] = @category)

                        AND (@admin = 1
                             OR p.[ProductStatus] = 'Active')

                      ORDER BY p.[ProductName]",
                    "@keyword", "%" + escapedKeyword + "%",
                    "@category", categoryId.HasValue
                        ? (object)categoryId.Value
                        : null,
                    "@admin", role == "Admin");
            });
        }

        internal int CountActive()
        {
            return Run(true, (connection, transaction) =>
                Convert.ToInt32(Database.Scalar(
                    connection,
                    transaction,
                    @"SELECT COUNT(*)
                      FROM dbo.tblProducts
                      WHERE [ProductStatus] = 'Active'")));
        }

        private static string NormalizeStatus(string status)
        {
            return string.Equals(status?.Trim(), "Inactive", StringComparison.OrdinalIgnoreCase)
                ? "Inactive"
                : "Active";
        }
    }

    internal sealed class SalesRepository : RepositoryBase
    {
        internal SalesRepository(
            Database database,
            SessionContext session)
            : base(database, session)
        {
        }

        internal Receipt Complete(
            List<CartItem> items,
            decimal payment)
        {
            return Run(false, (connection, transaction) =>
            {
                DateTime philippineDate = DateTime.UtcNow.AddHours(8);

                string prefix = "CB-" +
                    philippineDate.ToString("yyyyMMdd") + "-";

                int lastNumber = Convert.ToInt32(
                    Database.Scalar(
                        connection,
                        transaction,
                        @"SELECT ISNULL(
                MAX(TRY_CONVERT(INT, RIGHT(TransactionNumber, 4))),
                0)
              FROM dbo.Sales WITH (TABLOCKX, HOLDLOCK)
              WHERE TransactionNumber LIKE
                @prefix + '[0-9][0-9][0-9][0-9]'",
                        "@prefix", prefix));

                if (lastNumber >= 9999)
                    throw new InvalidOperationException(
                        "Daily transaction limit reached.");

                string newTransactionNumber =
                    prefix + (lastNumber + 1).ToString("D4");

                var receipt = new Receipt
                {
                    TransactionNumber = newTransactionNumber,
                    SoldAtUtc = DateTime.UtcNow,
                    CashierId = Session.UserId.Value,
                    Payment = payment
                };

                foreach (CartItem item in
                    items.OrderBy(x => x.ProductId))
                {
                    DataTable table = Database.Table(
                        connection,
                        transaction,
                        @"SELECT
                            [ProductName] AS Name,
                            Price,
                            ISNULL([CostPrice], 0) AS CostPrice,
                            [StockQuantity] AS StockQuantity,
                            [ProductStatus] AS Status
                          FROM dbo.tblProducts
                            WITH (UPDLOCK, HOLDLOCK)
                          WHERE [ProductID] = @id",
                        "@id", item.ProductId);

                    if (table.Rows.Count != 1)
                        throw new InvalidOperationException(
                            "Product not found: " +
                            item.ProductId);

                    DataRow product = table.Rows[0];

                    if (Convert.ToString(product["Status"])
                        != "Active")
                    {
                        throw new InvalidOperationException(
                            "Inactive product: " +
                            product["Name"]);
                    }

                    if (Convert.ToDecimal(
                        product["StockQuantity"])
                        < item.Quantity)
                    {
                        throw new InvalidOperationException(
                            "Insufficient stock: " +
                            product["Name"]);
                    }

                    var line = new ReceiptLine
                    {
                        ProductId = item.ProductId,
                        ProductName =
                            Convert.ToString(product["Name"]),
                        Quantity = item.Quantity,
                        UnitPrice =
                            Convert.ToDecimal(product["Price"]),
                        UnitCost =
                            Convert.ToDecimal(product["CostPrice"])
                    };

                    receipt.Lines.Add(line);
                    receipt.Total += line.Subtotal;
                    receipt.TotalCost += line.LineCost;
                }

                if (payment < receipt.Total)
                    throw new ArgumentException(
                        "Payment is insufficient.");

                receipt.SaleId = Convert.ToInt64(
                    Database.Scalar(
                        connection,
                        transaction,
                        @"INSERT INTO dbo.Sales
                          (TransactionNumber, SoldAtUtc,
                           CashierId, Total, Payment, [Change])
                         OUTPUT INSERTED.SaleId
                         VALUES
                         (@number, @date,
                         @cashier, @total, @payment, @change)",
                        "@number", receipt.TransactionNumber,
                        "@date", receipt.SoldAtUtc,
                        "@cashier", receipt.CashierId,
                        "@total", receipt.Total,
                        "@payment", payment,
                        "@change", payment - receipt.Total));

                foreach (ReceiptLine line in receipt.Lines)
                {
                    Database.Execute(
                        connection,
                        transaction,
                        @"INSERT INTO dbo.SaleItems
                         (SaleId, ProductId, Quantity, UnitPrice, UnitCost, Subtotal)
                        VALUES
                         (@sale, @product, @quantity, @price, @cost, @subtotal)",
                        "@sale", receipt.SaleId,
                        "@product", line.ProductId,
                        "@quantity", line.Quantity,
                        "@price", line.UnitPrice,
                        "@cost", line.UnitCost,
                        "@subtotal", line.Subtotal);

                    Database.RequireRow(Database.Execute(
                        connection,
                        transaction,
                        @"UPDATE dbo.tblProducts
                          SET [StockQuantity] =
                              [StockQuantity] - @quantity
                          WHERE [ProductID] = @id
                            AND [StockQuantity] >= @quantity",
                        "@quantity", line.Quantity,
                        "@id", line.ProductId));
                }

                return receipt;
            });
        }
    }

    internal sealed class ReportRepository : RepositoryBase
    {
        internal ReportRepository(
            Database database,
            SessionContext session)
            : base(database, session)
        {
        }

        internal DataTable Inventory(
            int? categoryId,
            string stockStatus)
        {
            return Run(true, (connection, transaction) =>
            {
                if (categoryId.HasValue)
                {
                    int count = Convert.ToInt32(
                        Database.Scalar(
                            connection,
                            transaction,
                            @"SELECT COUNT(*)
                              FROM dbo.tblCategory
                              WHERE [CategoryID] = @id",
                            "@id", categoryId.Value));

                    if (count == 0)
                        throw new ArgumentException(
                            "Category not found.");
                }

                return Database.Table(
                    connection,
                    transaction,
                    @"SELECT * FROM
                      (
                        SELECT
                            p.[ProductID] AS Id,
                            p.[ProductName] AS Name,
                            p.[CategoryID] AS CategoryId,
                            c.[CategoryName] AS CategoryName,
                            ISNULL(p.[Size], '') AS Size,
                            ISNULL(p.[Unit], '') AS Unit,
                            ISNULL(p.[CostPrice], 0) AS CostPrice,
                            p.Price AS SellingPrice,
                            p.[StockQuantity] AS StockQuantity,
                            ISNULL(p.[ReorderLevel], 0) AS ReorderLevel,
                            ISNULL(p.[ProductStatus], 'Active') AS Status,
                            CASE
                                WHEN p.[StockQuantity] <= 0
                                    THEN 'Out of Stock'
                                WHEN p.[StockQuantity] <= ISNULL(p.[ReorderLevel], 0)
                                    THEN 'Low Stock'
                                ELSE 'In Stock'
                            END AS StockStatus
                        FROM dbo.tblProducts p
                        INNER JOIN dbo.tblCategory c
                            ON c.[CategoryID] = p.[CategoryID]
                      ) AS inventory
                      WHERE (@category IS NULL OR CategoryId = @category)
                        AND (@status IS NULL OR StockStatus = @status)
                      ORDER BY Name",
                    "@category", categoryId.HasValue
                        ? (object)categoryId.Value
                        : null,
                    "@status", stockStatus);
            });
        }

        internal DataTable Sales(
            DateTime fromUtc,
            DateTime toExclusiveUtc)
        {
            return Run(true, (connection, transaction) =>
                Database.Table(
                    connection,
                    transaction,
                    @"SELECT
                        s.SaleId AS Id,
                        s.SaleId AS SaleId,
                        s.TransactionNumber AS ReceiptNo,
                        CONVERT(VARCHAR(19), DATEADD(HOUR, 8, s.SoldAtUtc), 120) AS [Date],
                        COALESCE(NULLIF(LTRIM(RTRIM(u.[FullName])), ''), u.Username) AS Cashier,
                        s.Total,
                        ISNULL(itemCosts.TotalCost, 0) AS TotalCost,
                        s.Total - ISNULL(itemCosts.TotalCost, 0) AS Profit,
                        s.Payment,
                        s.Payment - s.Total AS [Change],
                        'Completed' AS [Status]

                      FROM dbo.Sales s

                      INNER JOIN dbo.tblUser u
                        ON u.UserID = s.CashierId

                      LEFT JOIN (
                          SELECT
                              si.SaleId,
                              SUM(si.Quantity * ISNULL(si.UnitCost, 0)) AS TotalCost
                          FROM dbo.SaleItems si
                          GROUP BY si.SaleId
                      ) AS itemCosts
                        ON itemCosts.SaleId = s.SaleId

                      WHERE s.SoldAtUtc >= @from
                        AND s.SoldAtUtc < @to

                      ORDER BY s.SoldAtUtc DESC, s.SaleId DESC",
                    "@from", fromUtc,
                    "@to", toExclusiveUtc));
        }

        internal DataTable TopSellingProducts(
            DateTime fromUtc,
            DateTime toExclusiveUtc)
        {
            return Run(true, (connection, transaction) =>
                Database.Table(
                    connection,
                    transaction,
                    @"SELECT TOP 10
                        p.[ProductName] AS Product,
                        SUM(si.Quantity) AS Sold,
                        SUM(si.Subtotal) AS Revenue,
                        SUM(si.Quantity * ISNULL(si.UnitCost, 0)) AS TotalCost,
                        SUM(si.Subtotal - (si.Quantity * ISNULL(si.UnitCost, 0))) AS Profit

                      FROM dbo.SaleItems si

                      INNER JOIN dbo.Sales s
                        ON s.SaleId = si.SaleId

                      INNER JOIN dbo.tblProducts p
                        ON p.[ProductID] = si.ProductId

                      WHERE s.SoldAtUtc >= @from
                        AND s.SoldAtUtc < @to

                      GROUP BY p.[ProductID], p.[ProductName]

                      ORDER BY Sold DESC, Revenue DESC",
                    "@from", fromUtc,
                    "@to", toExclusiveUtc));
        }
    }
}