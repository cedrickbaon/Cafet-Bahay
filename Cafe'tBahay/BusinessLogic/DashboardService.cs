using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class DashboardService
    {
        public DashboardSummaryModel GetDashboardSummary()
        {
            return new DashboardSummaryModel
            {
                TodaySales = 0m,
                YesterdaySales = 0m,
                TransactionsToday = 0,
                CompletedOrders = 0,
                PendingOrders = 0,
                LowStockCount = 0,
                CriticalStockCount = 0
            };
        }

        public List<LowStockAlertModel> GetLowStockAlerts(bool criticalOnly = false)
        {
            return new List<LowStockAlertModel>();
        }

        public List<TopSellingProductModel> GetTopSellingProducts(string category = "All Categories")
        {
            return new List<TopSellingProductModel>();
        }

        public static bool IsCritical(double currentStock, double reorderLevel)
        {
            return reorderLevel > 0 && currentStock <= (reorderLevel / 2.0);
        }
    }
}