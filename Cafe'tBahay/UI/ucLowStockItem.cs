using BusinessLogic;
using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class ucLowStockItem : UserControl
    {
        public bool IsCritical { get; private set; }

        public ucLowStockItem()
        {
            InitializeComponent();
        }

        public void SetData(LowStockAlertModel item)
        {
            if (item == null) return;
            SetData(item.ProductName, item.CurrentStock, item.ReorderLevel, item.UnitOfMeasure);
        }

        public void SetData(string productName, double currentStock, double reorderLevel, string unit)
        {
            string formattedCurrent = currentStock.ToString("0.##", CultureInfo.InvariantCulture);
            string formattedReorder = reorderLevel.ToString("0.##", CultureInfo.InvariantCulture);
            string safeUnit = string.IsNullOrWhiteSpace(unit) ? "units" : unit.Trim();

            lblProductName.Text = productName;
            lblCurrentStock.Text = $"Current: {formattedCurrent} {safeUnit}";
            lblReorderLevel.Text = $"Reorder at: {formattedReorder} {safeUnit}";

            IsCritical = DashboardService.IsCritical(currentStock, reorderLevel);

            if (IsCritical)
            {
                lblStatus.Text = "Critical";
                lblStatus.BackColor = Color.FromArgb(254, 226, 226);
                lblStatus.ForeColor = Color.FromArgb(120, 25, 20);
            }
            else
            {
                lblStatus.Text = "Low";
                lblStatus.BackColor = Color.FromArgb(254, 243, 199);
                lblStatus.ForeColor = Color.FromArgb(146, 64, 14);
            }
        }
    }
}