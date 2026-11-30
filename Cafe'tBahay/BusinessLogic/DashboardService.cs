using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;

namespace BusinessLogic
{
    public sealed class DashboardPeriodMetricsModel
    {
        public decimal TotalSales { get; set; }
        public int TransactionCount { get; set; }
        public decimal Profit { get; set; }
    }

    public class DashboardService
    {
        private readonly string _connectionString;

        public DashboardService()
            : this(ResolveConnectionString())
        {
        }

        public DashboardService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DashboardSummaryModel GetDashboardSummary()
        {
            var summary = new DashboardSummaryModel();
            string connStr = RequireConnectionString();

            GetUtcDayRange(0, out DateTime todayStartUtc, out DateTime todayEndUtc);
            GetUtcDayRange(-1, out DateTime yesterdayStartUtc, out DateTime yesterdayEndUtc);

            using (var connection = new SqlConnection(connStr))
            {
                connection.Open();

                using (var cmd = new SqlCommand(@"
                    SELECT
                        ISNULL(SUM(CASE WHEN s.SoldAtUtc >= @todayStart AND s.SoldAtUtc < @todayEnd THEN s.Total ELSE 0 END), 0) AS TodaySales,
                        ISNULL(SUM(CASE WHEN s.SoldAtUtc >= @yesterdayStart AND s.SoldAtUtc < @yesterdayEnd THEN s.Total ELSE 0 END), 0) AS YesterdaySales,
                        ISNULL(SUM(CASE WHEN s.SoldAtUtc >= @todayStart AND s.SoldAtUtc < @todayEnd THEN s.Total - ISNULL(sc.SaleCost, 0) ELSE 0 END), 0) AS TodayProfit,
                        ISNULL(SUM(CASE WHEN s.SoldAtUtc >= @yesterdayStart AND s.SoldAtUtc < @yesterdayEnd THEN s.Total - ISNULL(sc.SaleCost, 0) ELSE 0 END), 0) AS YesterdayProfit,
                        ISNULL(SUM(s.Total - ISNULL(sc.SaleCost, 0)), 0) AS AllTimeProfit,
                        COUNT(CASE WHEN s.SoldAtUtc >= @todayStart AND s.SoldAtUtc < @todayEnd THEN 1 END) AS TransactionsToday
                    FROM dbo.Sales s
                    LEFT JOIN (
                        SELECT
                            si.SaleId,
                            SUM(si.Quantity * ISNULL(si.UnitCost, 0)) AS SaleCost
                        FROM dbo.SaleItems si
                        GROUP BY si.SaleId
                    ) sc
                        ON sc.SaleId = s.SaleId;", connection))
                {
                    cmd.Parameters.Add("@todayStart", SqlDbType.DateTime2).Value = todayStartUtc;
                    cmd.Parameters.Add("@todayEnd", SqlDbType.DateTime2).Value = todayEndUtc;
                    cmd.Parameters.Add("@yesterdayStart", SqlDbType.DateTime2).Value = yesterdayStartUtc;
                    cmd.Parameters.Add("@yesterdayEnd", SqlDbType.DateTime2).Value = yesterdayEndUtc;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            summary.TodaySales = reader["TodaySales"] != DBNull.Value ? Convert.ToDecimal(reader["TodaySales"]) : 0m;
                            summary.YesterdaySales = reader["YesterdaySales"] != DBNull.Value ? Convert.ToDecimal(reader["YesterdaySales"]) : 0m;
                            summary.TodayProfit = reader["TodayProfit"] != DBNull.Value ? Convert.ToDecimal(reader["TodayProfit"]) : 0m;
                            summary.YesterdayProfit = reader["YesterdayProfit"] != DBNull.Value ? Convert.ToDecimal(reader["YesterdayProfit"]) : 0m;
                            summary.TransactionsToday = reader["TransactionsToday"] != DBNull.Value ? Convert.ToInt32(reader["TransactionsToday"]) : 0;
                            summary.CompletedOrders = summary.TransactionsToday;
                            summary.PendingOrders = 0;

                            decimal allTimeProfit = reader["AllTimeProfit"] != DBNull.Value ? Convert.ToDecimal(reader["AllTimeProfit"]) : 0m;
                            SetProperty(summary, "AllTimeProfit", allTimeProfit);
                            SetProperty(summary, "TotalProfit", allTimeProfit);
                        }
                    }
                }

                List<LowStockAlertModel> alerts = GetLowStockAlerts(false);
                summary.LowStockCount = alerts.Count;
                summary.CriticalStockCount = alerts.Count(a =>
                    GetBoolProperty(a, "IsCritical") ||
                    IsCritical(GetDoubleProperty(a, "CurrentStock"), GetDoubleProperty(a, "ReorderLevel")));
            }

            return summary;
        }

        public DashboardPeriodMetricsModel GetPeriodMetrics(string periodFilter)
        {
            var metrics = new DashboardPeriodMetricsModel();
            string connStr = RequireConnectionString();
            string normalized = string.IsNullOrWhiteSpace(periodFilter) ? "Today" : periodFilter.Trim();

            GetUtcPeriodRange(normalized, out DateTime? startUtc, out DateTime? endUtc);

            using (var connection = new SqlConnection(connStr))
            {
                connection.Open();

                using (var cmd = new SqlCommand(@"
                    SELECT
                        ISNULL(SUM(s.Total), 0) AS TotalSales,
                        COUNT(s.SaleId) AS TransactionCount,
                        ISNULL(SUM(s.Total - ISNULL(sc.SaleCost, 0)), 0) AS NetProfit
                    FROM dbo.Sales s
                    LEFT JOIN (
                        SELECT
                            si.SaleId,
                            SUM(si.Quantity * ISNULL(si.UnitCost, 0)) AS SaleCost
                        FROM dbo.SaleItems si
                        GROUP BY si.SaleId
                    ) sc
                        ON sc.SaleId = s.SaleId
                    WHERE (@startUtc IS NULL OR s.SoldAtUtc >= @startUtc)
                      AND (@endUtc IS NULL OR s.SoldAtUtc < @endUtc);", connection))
                {
                    cmd.Parameters.Add("@startUtc", SqlDbType.DateTime2).Value = startUtc.HasValue ? (object)startUtc.Value : DBNull.Value;
                    cmd.Parameters.Add("@endUtc", SqlDbType.DateTime2).Value = endUtc.HasValue ? (object)endUtc.Value : DBNull.Value;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            metrics.TotalSales = reader["TotalSales"] != DBNull.Value ? Convert.ToDecimal(reader["TotalSales"]) : 0m;
                            metrics.TransactionCount = reader["TransactionCount"] != DBNull.Value ? Convert.ToInt32(reader["TransactionCount"]) : 0;
                            metrics.Profit = reader["NetProfit"] != DBNull.Value ? Convert.ToDecimal(reader["NetProfit"]) : 0m;
                        }
                    }
                }
            }

            return metrics;
        }

        public decimal GetProfitForPeriod(string periodFilter)
        {
            return GetPeriodMetrics(periodFilter).Profit;
        }

        public List<LowStockAlertModel> GetLowStockAlerts(bool criticalOnly = false)
        {
            var result = new List<LowStockAlertModel>();
            string connStr = RequireConnectionString();

            using (var connection = new SqlConnection(connStr))
            {
                connection.Open();

                using (var cmd = new SqlCommand(@"
                    SELECT
                        p.[ProductID] AS ProductId,
                        p.[ProductName] AS ProductName,
                        ISNULL(c.[CategoryName], '') AS CategoryName,
                        ISNULL(p.[Size], '') AS SizeVariant,
                        ISNULL(p.[Unit], '') AS Unit,
                        ISNULL(p.[StockQuantity], 0) AS StockQuantity,
                        ISNULL(p.[ReorderLevel], 0) AS ReorderLevel
                    FROM dbo.tblProducts p
                    LEFT JOIN dbo.tblCategory c
                        ON c.[CategoryID] = p.[CategoryID]
                    WHERE ISNULL(p.[ProductStatus], 'Active') = 'Active'
                      AND (
                            ISNULL(p.[StockQuantity], 0) <= 0
                            OR ISNULL(p.[StockQuantity], 0) <= ISNULL(p.[ReorderLevel], 0)
                          )
                    ORDER BY p.[StockQuantity] ASC, p.[ProductName] ASC;", connection))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        double currentStock = reader["StockQuantity"] != DBNull.Value ? Convert.ToDouble(reader["StockQuantity"]) : 0d;
                        double reorderLevel = reader["ReorderLevel"] != DBNull.Value ? Convert.ToDouble(reader["ReorderLevel"]) : 0d;
                        bool isCritical = currentStock <= 0d || IsCritical(currentStock, reorderLevel);

                        if (criticalOnly && !isCritical)
                            continue;

                        int productId = reader["ProductId"] != DBNull.Value ? Convert.ToInt32(reader["ProductId"]) : 0;
                        string productName = reader["ProductName"] != DBNull.Value ? Convert.ToString(reader["ProductName"]) : string.Empty;
                        string categoryName = reader["CategoryName"] != DBNull.Value ? Convert.ToString(reader["CategoryName"]) : string.Empty;
                        string sizeVariant = reader["SizeVariant"] != DBNull.Value ? Convert.ToString(reader["SizeVariant"]) : string.Empty;
                        string unit = reader["Unit"] != DBNull.Value ? Convert.ToString(reader["Unit"]) : string.Empty;

                        var alert = new LowStockAlertModel();
                        SetProperty(alert, "ProductId", productId);
                        SetProperty(alert, "Id", productId);
                        SetProperty(alert, "ProductName", productName);
                        SetProperty(alert, "Name", productName);
                        SetProperty(alert, "CategoryName", categoryName);
                        SetProperty(alert, "Category", categoryName);
                        SetProperty(alert, "SizeVariant", sizeVariant);
                        SetProperty(alert, "Size", sizeVariant);
                        SetProperty(alert, "UnitOfMeasure", unit);
                        SetProperty(alert, "Unit", unit);
                        SetProperty(alert, "IsCritical", isCritical);
                        SetProperty(alert, "Critical", isCritical);
                        SetProperty(alert, "CurrentStock", currentStock);
                        SetProperty(alert, "StockQuantity", currentStock);
                        SetProperty(alert, "ReorderLevel", reorderLevel);

                        result.Add(alert);
                    }
                }
            }

            return result;
        }

        public List<TopSellingProductModel> GetTopSellingProducts(string category = "All Categories")
        {
            var result = new List<TopSellingProductModel>();
            string connStr = RequireConnectionString();

            GetUtcDayRange(0, out DateTime todayStartUtc, out DateTime todayEndUtc);
            bool filterByCategory = !string.IsNullOrWhiteSpace(category) &&
                                    !string.Equals(category.Trim(), "All Categories", StringComparison.OrdinalIgnoreCase);

            using (var connection = new SqlConnection(connStr))
            {
                connection.Open();

                using (var cmd = new SqlCommand(@"
                    SELECT
                        p.[ProductID] AS ProductId,
                        p.[ProductName] AS ProductName,
                        ISNULL(c.[CategoryName], '') AS CategoryName,
                        ISNULL(p.[Size], '') AS SizeVariant,
                        ISNULL(SUM(si.Quantity), 0) AS UnitsSold,
                        ISNULL(SUM(si.Subtotal), 0) AS TotalRevenue,
                        ISNULL(SUM(si.Quantity * ISNULL(si.UnitCost, 0)), 0) AS TotalCost,
                        ISNULL(SUM(si.Subtotal - (si.Quantity * ISNULL(si.UnitCost, 0))), 0) AS TotalProfit
                    FROM dbo.SaleItems si
                    INNER JOIN dbo.Sales s
                        ON s.SaleId = si.SaleId
                    INNER JOIN dbo.tblProducts p
                        ON p.[ProductID] = si.ProductId
                    LEFT JOIN dbo.tblCategory c
                        ON c.[CategoryID] = p.[CategoryID]
                    WHERE s.SoldAtUtc >= @startUtc
                      AND s.SoldAtUtc < @endUtc
                      AND (@category IS NULL OR c.[CategoryName] = @category)
                    GROUP BY
                        p.[ProductID],
                        p.[ProductName],
                        c.[CategoryName],
                        p.[Size]
                    ORDER BY
                        TotalRevenue DESC,
                        UnitsSold DESC,
                        p.[ProductName] ASC;", connection))
                {
                    cmd.Parameters.Add("@startUtc", SqlDbType.DateTime2).Value = todayStartUtc;
                    cmd.Parameters.Add("@endUtc", SqlDbType.DateTime2).Value = todayEndUtc;
                    cmd.Parameters.Add("@category", SqlDbType.NVarChar, 100).Value = filterByCategory ? (object)category.Trim() : DBNull.Value;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int productId = reader["ProductId"] != DBNull.Value ? Convert.ToInt32(reader["ProductId"]) : 0;
                            string productName = reader["ProductName"] != DBNull.Value ? Convert.ToString(reader["ProductName"]) : string.Empty;
                            string categoryName = reader["CategoryName"] != DBNull.Value ? Convert.ToString(reader["CategoryName"]) : string.Empty;
                            string sizeVariant = reader["SizeVariant"] != DBNull.Value ? Convert.ToString(reader["SizeVariant"]) : string.Empty;
                            double unitsSold = reader["UnitsSold"] != DBNull.Value ? Convert.ToDouble(reader["UnitsSold"]) : 0d;
                            decimal totalRevenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0m;
                            decimal totalCost = reader["TotalCost"] != DBNull.Value ? Convert.ToDecimal(reader["TotalCost"]) : 0m;
                            decimal totalProfit = reader["TotalProfit"] != DBNull.Value ? Convert.ToDecimal(reader["TotalProfit"]) : 0m;

                            var item = new TopSellingProductModel();
                            SetProperty(item, "ProductId", productId);
                            SetProperty(item, "Id", productId);
                            SetProperty(item, "ProductName", productName);
                            SetProperty(item, "Name", productName);
                            SetProperty(item, "CategoryName", categoryName);
                            SetProperty(item, "Category", categoryName);
                            SetProperty(item, "SizeVariant", sizeVariant);
                            SetProperty(item, "Size", sizeVariant);
                            SetProperty(item, "UnitsSold", unitsSold);
                            SetProperty(item, "Sold", unitsSold);
                            SetProperty(item, "TotalRevenue", totalRevenue);
                            SetProperty(item, "Revenue", totalRevenue);
                            SetProperty(item, "TotalCost", totalCost);
                            SetProperty(item, "Cost", totalCost);
                            SetProperty(item, "TotalProfit", totalProfit);
                            SetProperty(item, "Profit", totalProfit);

                            result.Add(item);
                        }
                    }
                }
            }

            return result;
        }

        public static bool IsCritical(double currentStock, double reorderLevel)
        {
            return currentStock <= 0d || (reorderLevel > 0d && currentStock <= (reorderLevel / 2.0));
        }

        private string RequireConnectionString()
        {
            string connStr = !string.IsNullOrWhiteSpace(_connectionString)
                ? _connectionString
                : ResolveConnectionString();

            if (string.IsNullOrWhiteSpace(connStr))
            {
                throw new InvalidOperationException(
                    "Could not find a SQL Server connection string automatically. Pass it to new DashboardService(connectionString) or share Program.cs / AppServices.cs.");
            }

            return connStr;
        }

        private static bool GetBoolProperty(object target, string propertyName)
        {
            if (target == null) return false;
            PropertyInfo prop = target.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            if (prop == null) return false;
            object val = prop.GetValue(target);
            return val != null && Convert.ToBoolean(val);
        }

        private static double GetDoubleProperty(object target, string propertyName)
        {
            if (target == null) return 0d;
            PropertyInfo prop = target.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            if (prop == null) return 0d;
            object val = prop.GetValue(target);
            return val != null && val != DBNull.Value ? Convert.ToDouble(val) : 0d;
        }

        private static void SetProperty(object target, string propertyName, object value)
        {
            if (target == null || value == null) return;
            PropertyInfo prop = target.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            if (prop == null || !prop.CanWrite) return;

            try
            {
                Type targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                if (targetType == typeof(string))
                    prop.SetValue(target, Convert.ToString(value));
                else if (targetType == typeof(bool))
                    prop.SetValue(target, Convert.ToBoolean(value));
                else if (targetType == typeof(int))
                    prop.SetValue(target, Convert.ToInt32(Math.Round(Convert.ToDouble(value))));
                else if (targetType == typeof(long))
                    prop.SetValue(target, Convert.ToInt64(Math.Round(Convert.ToDouble(value))));
                else if (targetType == typeof(double))
                    prop.SetValue(target, Convert.ToDouble(value));
                else if (targetType == typeof(decimal))
                    prop.SetValue(target, Convert.ToDecimal(value));
                else if (targetType == typeof(float))
                    prop.SetValue(target, Convert.ToSingle(value));
            }
            catch
            {
                // Skip if a property has an incompatible custom type
            }
        }

        private static TimeZoneInfo GetStoreTimeZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");
            }
            catch (TimeZoneNotFoundException)
            {
                return TimeZoneInfo.Local;
            }
        }

        private static void GetUtcDayRange(int dayOffset, out DateTime startUtc, out DateTime endUtc)
        {
            TimeZoneInfo tz = GetStoreTimeZone();
            DateTime localNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);
            DateTime targetLocalDay = localNow.Date.AddDays(dayOffset);

            startUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(targetLocalDay, DateTimeKind.Unspecified), tz);
            endUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(targetLocalDay.AddDays(1), DateTimeKind.Unspecified), tz);
        }

        private static void GetUtcPeriodRange(string periodFilter, out DateTime? startUtc, out DateTime? endUtc)
        {
            TimeZoneInfo tz = GetStoreTimeZone();
            DateTime localToday = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz).Date;

            DateTime? localStart = null;
            DateTime? localEnd = null;

            switch (periodFilter)
            {
                case "Today":
                    localStart = localToday;
                    localEnd = localToday.AddDays(1);
                    break;

                case "This Week":
                    int diffFromMonday = ((int)localToday.DayOfWeek + 6) % 7;
                    localStart = localToday.AddDays(-diffFromMonday);
                    localEnd = localStart.Value.AddDays(7);
                    break;

                case "This Month":
                    localStart = new DateTime(localToday.Year, localToday.Month, 1);
                    localEnd = localStart.Value.AddMonths(1);
                    break;

                case "This Year":
                    localStart = new DateTime(localToday.Year, 1, 1);
                    localEnd = localStart.Value.AddYears(1);
                    break;

                case "All Time":
                default:
                    localStart = null;
                    localEnd = null;
                    break;
            }

            startUtc = localStart.HasValue
                ? (DateTime?)TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(localStart.Value, DateTimeKind.Unspecified), tz)
                : null;

            endUtc = localEnd.HasValue
                ? (DateTime?)TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(localEnd.Value, DateTimeKind.Unspecified), tz)
                : null;
        }

        private static bool LooksLikeSqlConnectionString(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;
            string upper = value.ToUpperInvariant();
            return (upper.Contains("SERVER=") || upper.Contains("DATA SOURCE=")) &&
                   (upper.Contains("INITIAL CATALOG=") || upper.Contains("DATABASE=") || upper.Contains("ATTACHDBFILENAME="));
        }

        private static string ResolveConnectionString()
        {
            try
            {
                foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
                {
                    string asmName = asm.GetName().Name ?? string.Empty;
                    if (asmName.StartsWith("System.", StringComparison.OrdinalIgnoreCase) ||
                        asmName.StartsWith("Microsoft.", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(asmName, "mscorlib", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(asmName, "netstandard", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    Type[] types;
                    try
                    {
                        types = asm.GetTypes();
                    }
                    catch (ReflectionTypeLoadException ex)
                    {
                        types = ex.Types.Where(t => t != null).ToArray();
                    }

                    foreach (Type type in types)
                    {
                        foreach (PropertyInfo prop in type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                        {
                            if (prop.PropertyType == typeof(string) && prop.GetIndexParameters().Length == 0)
                            {
                                try
                                {
                                    string val = Convert.ToString(prop.GetValue(null));
                                    if (LooksLikeSqlConnectionString(val))
                                        return val;
                                }
                                catch
                                {
                                    // Skip properties that throw on get
                                }
                            }
                        }

                        foreach (FieldInfo field in type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                        {
                            if (field.FieldType == typeof(string))
                            {
                                try
                                {
                                    string val = Convert.ToString(field.GetValue(null));
                                    if (LooksLikeSqlConnectionString(val))
                                        return val;
                                }
                                catch
                                {
                                    // Skip fields that throw on get
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // Ignore if assembly scanning fails
            }

            string envConn = Environment.GetEnvironmentVariable("CAFETBAHAY_CONNECTION_STRING");
            return !string.IsNullOrWhiteSpace(envConn) ? envConn : string.Empty;
        }
    }
}