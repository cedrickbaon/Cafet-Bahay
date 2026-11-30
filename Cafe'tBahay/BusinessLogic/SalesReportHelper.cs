using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BusinessLogic
{
    public sealed class SalesReportRowModel
    {
        public int SaleId { get; set; }
        public string ReceiptNo { get; set; }
        public DateTime Date { get; set; }
        public string Cashier { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; }
    }

    public sealed class TopSellingReportRowModel
    {
        public string Product { get; set; }
        public decimal Sold { get; set; }
        public decimal Revenue { get; set; }
        public decimal Cost { get; set; }
        public decimal NetProfit { get; set; }
    }

    public sealed class SalesReportSummaryModel
    {
        public decimal TotalCompletedSales { get; set; }
        public int CompletedReceipts { get; set; }
        public decimal TotalNetProfit { get; set; }
        public List<SalesReportRowModel> Transactions { get; set; } = new List<SalesReportRowModel>();
        public List<TopSellingReportRowModel> TopSellingProducts { get; set; } = new List<TopSellingReportRowModel>();
    }

    public sealed class ReceiptPrintDataModel
    {
        public int SaleId { get; set; }
        public string ReceiptNo { get; set; }
        public DateTime SoldAt { get; set; }
        public string CashierName { get; set; }
        public string CustomerName { get; set; }
        public string PaymentMethod { get; set; }
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal Payment { get; set; }
        public decimal Change { get; set; }
        public DataTable Items { get; set; } = new DataTable("ReceiptItems");
    }

    public static class SalesReportHelper
    {
        private static HashSet<string> GetSalesColumns(SqlConnection connection)
        {
            var cols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var cmd = new SqlCommand(@"
                SELECT c.name
                FROM sys.columns c
                WHERE c.object_id = OBJECT_ID(N'dbo.Sales');", connection))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (!reader.IsDBNull(0))
                        cols.Add(reader.GetString(0));
                }
            }
            return cols;
        }

        private static string BuildDateExpr(HashSet<string> salesCols)
        {
            bool hasSaleDate = salesCols.Contains("SaleDate");
            bool hasSoldAtUtc = salesCols.Contains("SoldAtUtc");

            string localSoldAtUtc = "DATEADD(minute, DATEDIFF(minute, GETUTCDATE(), GETDATE()), s.SoldAtUtc)";

            if (hasSoldAtUtc && hasSaleDate)
                return $"COALESCE({localSoldAtUtc}, s.SaleDate)";
            if (hasSoldAtUtc)
                return localSoldAtUtc;
            if (hasSaleDate)
                return "s.SaleDate";
            return "GETDATE()";
        }

        private static string BuildTotalExpr(HashSet<string> salesCols)
        {
            var parts = new List<string>();
            if (salesCols.Contains("Total")) parts.Add("NULLIF(s.Total, 0)");
            if (salesCols.Contains("GrandTotal")) parts.Add("NULLIF(s.GrandTotal, 0)");
            if (salesCols.Contains("TotalAmount")) parts.Add("NULLIF(s.TotalAmount, 0)");
            if (salesCols.Contains("Total")) parts.Add("s.Total");
            if (salesCols.Contains("GrandTotal")) parts.Add("s.GrandTotal");
            if (salesCols.Contains("TotalAmount")) parts.Add("s.TotalAmount");
            parts.Add("CAST(0 AS DECIMAL(12,2))");
            return $"COALESCE({string.Join(", ", parts)})";
        }

        private static string BuildStatusFilter(HashSet<string> salesCols)
        {
            if (salesCols.Contains("Status"))
                return " AND COALESCE(s.Status, 'Completed') <> 'Voided'";
            return string.Empty;
        }

        private static string BuildStatusSelect(HashSet<string> salesCols)
        {
            if (salesCols.Contains("Status"))
                return "COALESCE(NULLIF(LTRIM(RTRIM(s.Status)), ''), 'Completed') AS SaleStatus";
            return "'Completed' AS SaleStatus";
        }

        private static string BuildCashierJoinAndSelect(HashSet<string> salesCols)
        {
            bool hasCashierId = salesCols.Contains("CashierId");
            bool hasUserId = salesCols.Contains("UserID");

            if (hasCashierId && hasUserId)
                return "LEFT JOIN dbo.tblUser u ON u.UserID = COALESCE(s.CashierId, s.UserID)|COALESCE(NULLIF(LTRIM(RTRIM(u.FullName)), ''), NULLIF(LTRIM(RTRIM(u.Username)), ''), 'Cashier') AS CashierName";
            if (hasCashierId)
                return "LEFT JOIN dbo.tblUser u ON u.UserID = s.CashierId|COALESCE(NULLIF(LTRIM(RTRIM(u.FullName)), ''), NULLIF(LTRIM(RTRIM(u.Username)), ''), 'Cashier') AS CashierName";
            if (hasUserId)
                return "LEFT JOIN dbo.tblUser u ON u.UserID = s.UserID|COALESCE(NULLIF(LTRIM(RTRIM(u.FullName)), ''), NULLIF(LTRIM(RTRIM(u.Username)), ''), 'Cashier') AS CashierName";
            return "|'Cashier' AS CashierName";
        }

        public static SalesReportSummaryModel LoadReport(
            string connectionString,
            DateTime fromDateLocal,
            DateTime toDateLocal)
        {
            var result = new SalesReportSummaryModel();
            if (string.IsNullOrWhiteSpace(connectionString))
                return result;

            SchemaInitializer.EnsureSchema(connectionString);

            DateTime startLocal = fromDateLocal.Date;
            DateTime endLocalExclusive = toDateLocal.Date.AddDays(1);

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                HashSet<string> salesCols = GetSalesColumns(connection);
                string dateExpr = BuildDateExpr(salesCols);
                string totalExpr = BuildTotalExpr(salesCols);
                string statusFilter = BuildStatusFilter(salesCols);
                string statusSelect = BuildStatusSelect(salesCols);
                string receiptExpr = salesCols.Contains("TransactionNumber")
                    ? $"COALESCE(NULLIF(LTRIM(RTRIM(s.TransactionNumber)), ''), CONCAT('CB-', FORMAT({dateExpr}, 'yyyyMMdd'), '-', RIGHT('0000' + CAST(s.SaleID AS VARCHAR(10)), 4)))"
                    : $"CONCAT('CB-', FORMAT({dateExpr}, 'yyyyMMdd'), '-', RIGHT('0000' + CAST(s.SaleID AS VARCHAR(10)), 4))";

                string[] cashierParts = BuildCashierJoinAndSelect(salesCols).Split('|');
                string cashierJoin = cashierParts[0];
                string cashierSelect = cashierParts[1];

                using (var cmd = new SqlCommand($@"
                    SELECT
                        s.SaleID,
                        {receiptExpr} AS ReceiptNo,
                        {dateExpr} AS SaleLocalDate,
                        {cashierSelect},
                        {totalExpr} AS SaleTotal,
                        {statusSelect}
                    FROM dbo.Sales s
                    {cashierJoin}
                    WHERE {dateExpr} >= @startLocal
                      AND {dateExpr} < @endLocalExclusive
                      {statusFilter}
                    ORDER BY SaleLocalDate DESC, s.SaleID DESC;", connection))
                {
                    cmd.Parameters.Add("@startLocal", SqlDbType.DateTime2).Value = startLocal;
                    cmd.Parameters.Add("@endLocalExclusive", SqlDbType.DateTime2).Value = endLocalExclusive;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var row = new SalesReportRowModel
                            {
                                SaleId = reader["SaleID"] != DBNull.Value ? Convert.ToInt32(reader["SaleID"]) : 0,
                                ReceiptNo = reader["ReceiptNo"] != DBNull.Value ? Convert.ToString(reader["ReceiptNo"]) : string.Empty,
                                Date = reader["SaleLocalDate"] != DBNull.Value ? Convert.ToDateTime(reader["SaleLocalDate"]) : DateTime.MinValue,
                                Cashier = reader["CashierName"] != DBNull.Value ? Convert.ToString(reader["CashierName"]) : string.Empty,
                                Total = reader["SaleTotal"] != DBNull.Value ? Convert.ToDecimal(reader["SaleTotal"]) : 0m,
                                Status = reader["SaleStatus"] != DBNull.Value ? Convert.ToString(reader["SaleStatus"]) : "Completed"
                            };

                            result.Transactions.Add(row);
                            result.TotalCompletedSales += row.Total;
                            result.CompletedReceipts++;
                        }
                    }
                }

                using (var cmd = new SqlCommand($@"
                    SELECT
                        COALESCE(NULLIF(LTRIM(RTRIM(p.ProductName)), ''), CONCAT('Product #', si.ProductID)) AS ProductName,
                        COALESCE(SUM(si.Quantity), 0) AS UnitsSold,
                        COALESCE(SUM(COALESCE(NULLIF(si.Subtotal, 0), si.Quantity * si.UnitPrice, 0)), 0) AS Revenue,
                        COALESCE(SUM(COALESCE(si.Quantity, 0) * COALESCE(NULLIF(si.UnitCost, 0), p.CostPrice, 0)), 0) AS TotalCost
                    FROM dbo.SaleItems si
                    INNER JOIN dbo.Sales s
                        ON s.SaleID = si.SaleID
                    LEFT JOIN dbo.tblProducts p
                        ON p.ProductID = si.ProductID
                    WHERE {dateExpr} >= @startLocal
                      AND {dateExpr} < @endLocalExclusive
                      {statusFilter}
                    GROUP BY
                        si.ProductID,
                        p.ProductName
                    ORDER BY
                        Revenue DESC,
                        UnitsSold DESC,
                        ProductName ASC;", connection))
                {
                    cmd.Parameters.Add("@startLocal", SqlDbType.DateTime2).Value = startLocal;
                    cmd.Parameters.Add("@endLocalExclusive", SqlDbType.DateTime2).Value = endLocalExclusive;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            decimal revenue = reader["Revenue"] != DBNull.Value ? Convert.ToDecimal(reader["Revenue"]) : 0m;
                            decimal cost = reader["TotalCost"] != DBNull.Value ? Convert.ToDecimal(reader["TotalCost"]) : 0m;
                            decimal netProfit = revenue - cost;

                            result.TopSellingProducts.Add(new TopSellingReportRowModel
                            {
                                Product = reader["ProductName"] != DBNull.Value ? Convert.ToString(reader["ProductName"]) : string.Empty,
                                Sold = reader["UnitsSold"] != DBNull.Value ? Convert.ToDecimal(reader["UnitsSold"]) : 0m,
                                Revenue = revenue,
                                Cost = cost,
                                NetProfit = netProfit
                            });

                            result.TotalNetProfit += netProfit;
                        }
                    }
                }
            }

            return result;
        }

        public static ReceiptPrintDataModel GetReceiptForSale(string connectionString, int saleId)
        {
            if (string.IsNullOrWhiteSpace(connectionString) || saleId <= 0)
                return null;

            SchemaInitializer.EnsureSchema(connectionString);

            var receipt = new ReceiptPrintDataModel { SaleId = saleId };
            receipt.Items.Columns.Add("Product", typeof(string));
            receipt.Items.Columns.Add("Qty", typeof(decimal));
            receipt.Items.Columns.Add("UnitPrice", typeof(decimal));
            receipt.Items.Columns.Add("LineTotal", typeof(decimal));

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                HashSet<string> salesCols = GetSalesColumns(connection);
                string dateExpr = BuildDateExpr(salesCols);
                string totalExpr = BuildTotalExpr(salesCols);
                string receiptExpr = salesCols.Contains("TransactionNumber")
                    ? $"COALESCE(NULLIF(LTRIM(RTRIM(s.TransactionNumber)), ''), CONCAT('CB-', FORMAT({dateExpr}, 'yyyyMMdd'), '-', RIGHT('0000' + CAST(s.SaleID AS VARCHAR(10)), 4)))"
                    : $"CONCAT('CB-', FORMAT({dateExpr}, 'yyyyMMdd'), '-', RIGHT('0000' + CAST(s.SaleID AS VARCHAR(10)), 4))";

                string[] cashierParts = BuildCashierJoinAndSelect(salesCols).Split('|');
                string cashierJoin = cashierParts[0];
                string cashierSelect = cashierParts[1];

                string customerSelect = salesCols.Contains("CustomerName")
                    ? "COALESCE(NULLIF(LTRIM(RTRIM(s.CustomerName)), ''), 'Walk-In Customer') AS CustomerName"
                    : "'Walk-In Customer' AS CustomerName";

                string paymentMethodSelect = salesCols.Contains("PaymentMethod")
                    ? "COALESCE(NULLIF(LTRIM(RTRIM(s.PaymentMethod)), ''), 'Cash') AS PaymentMethod"
                    : "'Cash' AS PaymentMethod";

                string subTotalSelect = salesCols.Contains("SubTotal")
                    ? $"COALESCE(NULLIF(s.SubTotal, 0), {totalExpr}, 0) AS SubTotal"
                    : $"{totalExpr} AS SubTotal";

                string discountSelect = salesCols.Contains("DiscountAmount")
                    ? "COALESCE(s.DiscountAmount, 0) AS DiscountAmount"
                    : "CAST(0 AS DECIMAL(12,2)) AS DiscountAmount";

                string paymentSelect = salesCols.Contains("Payment")
                    ? "COALESCE(s.Payment, 0) AS Payment"
                    : "CAST(0 AS DECIMAL(12,2)) AS Payment";

                string changeSelect = salesCols.Contains("Change")
                    ? "COALESCE(s.[Change], 0) AS ChangeAmount"
                    : "CAST(0 AS DECIMAL(12,2)) AS ChangeAmount";

                using (var cmd = new SqlCommand($@"
                    SELECT TOP 1
                        s.SaleID,
                        {receiptExpr} AS ReceiptNo,
                        {dateExpr} AS SoldAt,
                        {cashierSelect},
                        {customerSelect},
                        {paymentMethodSelect},
                        {subTotalSelect},
                        {discountSelect},
                        {totalExpr} AS GrandTotal,
                        {paymentSelect},
                        {changeSelect}
                    FROM dbo.Sales s
                    {cashierJoin}
                    WHERE s.SaleID = @saleId;", connection))
                {
                    cmd.Parameters.Add("@saleId", SqlDbType.Int).Value = saleId;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        receipt.ReceiptNo = Convert.ToString(reader["ReceiptNo"]);
                        receipt.SoldAt = reader["SoldAt"] != DBNull.Value ? Convert.ToDateTime(reader["SoldAt"]) : DateTime.Now;
                        receipt.CashierName = Convert.ToString(reader["CashierName"]);
                        receipt.CustomerName = Convert.ToString(reader["CustomerName"]);
                        receipt.PaymentMethod = Convert.ToString(reader["PaymentMethod"]);
                        receipt.SubTotal = reader["SubTotal"] != DBNull.Value ? Convert.ToDecimal(reader["SubTotal"]) : 0m;
                        receipt.DiscountAmount = reader["DiscountAmount"] != DBNull.Value ? Convert.ToDecimal(reader["DiscountAmount"]) : 0m;
                        receipt.GrandTotal = reader["GrandTotal"] != DBNull.Value ? Convert.ToDecimal(reader["GrandTotal"]) : 0m;
                        receipt.Payment = reader["Payment"] != DBNull.Value ? Convert.ToDecimal(reader["Payment"]) : 0m;
                        receipt.Change = reader["ChangeAmount"] != DBNull.Value ? Convert.ToDecimal(reader["ChangeAmount"]) : 0m;
                    }
                }

                using (var itemCmd = new SqlCommand(@"
                    SELECT
                        COALESCE(NULLIF(LTRIM(RTRIM(p.ProductName)), ''), CONCAT('Product #', si.ProductID)) AS ProductName,
                        COALESCE(si.Quantity, 0) AS Qty,
                        COALESCE(si.UnitPrice, 0) AS UnitPrice,
                        COALESCE(NULLIF(si.Subtotal, 0), si.Quantity * si.UnitPrice, 0) AS LineTotal
                    FROM dbo.SaleItems si
                    LEFT JOIN dbo.tblProducts p
                        ON p.ProductID = si.ProductID
                    WHERE si.SaleID = @saleId
                    ORDER BY si.SaleItemID;", connection))
                {
                    itemCmd.Parameters.Add("@saleId", SqlDbType.Int).Value = saleId;

                    using (SqlDataReader reader = itemCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            receipt.Items.Rows.Add(
                                Convert.ToString(reader["ProductName"]),
                                reader["Qty"] != DBNull.Value ? Convert.ToDecimal(reader["Qty"]) : 0m,
                                reader["UnitPrice"] != DBNull.Value ? Convert.ToDecimal(reader["UnitPrice"]) : 0m,
                                reader["LineTotal"] != DBNull.Value ? Convert.ToDecimal(reader["LineTotal"]) : 0m);
                        }
                    }
                }
            }

            return receipt;
        }
    }
}