using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DashboardSummaryModel
    {
        public decimal TodaySales { get; set; }
        public decimal YesterdaySales { get; set; }
        public decimal TodayProfit { get; set; }
        public decimal YesterdayProfit { get; set; }
        public int TransactionsToday { get; set; }
        public int CompletedOrders { get; set; }
        public int PendingOrders { get; set; }
        public int LowStockCount { get; set; }
        public int CriticalStockCount { get; set; }
    }

    public class LowStockAlertModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public double CurrentStock { get; set; }
        public double ReorderLevel { get; set; }
        public string UnitOfMeasure { get; set; }
    }

    public class TopSellingProductModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public string SizeVariant { get; set; }
        public double UnitsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalProfit { get; set; }
    }
}