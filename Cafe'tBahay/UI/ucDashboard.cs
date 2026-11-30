using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using BusinessLogic;
using Model;

namespace UI
{
    public partial class ucDashboard : UserControl
    {
        private readonly DashboardService _dashboardService = new DashboardService();
        private readonly CultureInfo _phCulture = new CultureInfo("en-PH");

        private bool _showCriticalOnly = false;
        private int _totalLowStockCount = 0;

        public event EventHandler ReviewLowStockClicked;

        public ucDashboard()
        {
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            this.Load += (s, e) => UiToolkit.Safe(RefreshDashboard);
            this.VisibleChanged += (s, e) =>
            {
                if (this.Visible && this.IsHandleCreated)
                    UiToolkit.Safe(RefreshDashboard);
            };
            cmbCategoryFilter.SelectedIndexChanged += (s, e) => UiToolkit.Safe(LoadTopSellingGrid);
            btnToggleCritical.Click += BtnToggleCritical_Click;
            lnkReviewLow.LinkClicked += (s, e) => ReviewLowStockClicked?.Invoke(this, EventArgs.Empty);
        }

        public void RefreshDashboard()
        {
            DashboardSummaryModel summary = _dashboardService.GetDashboardSummary();
            LoadKpiSummary(summary);

            List<TopSellingProductModel> allProducts = _dashboardService.GetTopSellingProducts("All Categories");
            LoadCategories(allProducts);
            LoadTopSellingGrid();

            List<LowStockAlertModel> lowStockItems = _dashboardService.GetLowStockAlerts();
            LoadLowStockAlerts(lowStockItems);
        }

        private void LoadKpiSummary(DashboardSummaryModel summary)
        {
            if (summary == null) return;

            lblSalesValue.Text = summary.TodaySales.ToString("C2", _phCulture);

            if (summary.YesterdaySales > 0)
            {
                decimal diffPct = ((summary.TodaySales - summary.YesterdaySales) / summary.YesterdaySales) * 100m;
                string sign = diffPct >= 0 ? "+" : "";
                lblSalesCompare.Text = $"vs. {summary.YesterdaySales.ToString("C2", _phCulture)} yesterday ({sign}{diffPct:0.0}%)";
            }
            else
            {
                lblSalesCompare.Text = $"vs. {summary.YesterdaySales.ToString("C2", _phCulture)} yesterday";
            }

            lblTxCount.Text = summary.TransactionsToday.ToString();
            decimal avgOrder = summary.TransactionsToday > 0 ? summary.TodaySales / summary.TransactionsToday : 0m;
            lblTxSub.Text = $"{summary.CompletedOrders} completed • {summary.PendingOrders} pending • Avg {avgOrder.ToString("C2", _phCulture)}";

            lblLowCount.Text = summary.LowStockCount.ToString();
            int belowThreshold = Math.Max(0, summary.LowStockCount - summary.CriticalStockCount);
            lblLowSub.Text = $"{summary.CriticalStockCount} critical • {belowThreshold} below threshold";
        }

        private void LoadCategories(List<TopSellingProductModel> products)
        {
            string previousSelection = cmbCategoryFilter.SelectedItem?.ToString() ?? "All Categories";

            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add("All Categories");

            if (products != null)
            {
                foreach (var item in products)
                {
                    if (!string.IsNullOrWhiteSpace(item.CategoryName) && !cmbCategoryFilter.Items.Contains(item.CategoryName))
                    {
                        cmbCategoryFilter.Items.Add(item.CategoryName);
                    }
                }
            }

            int index = cmbCategoryFilter.Items.IndexOf(previousSelection);
            cmbCategoryFilter.SelectedIndex = index >= 0 ? index : 0;
        }

        private void LoadTopSellingGrid()
        {
            string selectedCategory = cmbCategoryFilter.SelectedItem?.ToString() ?? "All Categories";
            List<TopSellingProductModel> filtered = _dashboardService.GetTopSellingProducts(selectedCategory);

            dgvTopProducts.DataSource = null;
            dgvTopProducts.DataSource = filtered;

            dgvTopProducts.EnableHeadersVisualStyles = true;
            dgvTopProducts.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvTopProducts.GridColor = SystemColors.ControlDark;
            dgvTopProducts.BackgroundColor = SystemColors.AppWorkspace;
            dgvTopProducts.DefaultCellStyle.BackColor = SystemColors.Window;
            dgvTopProducts.DefaultCellStyle.ForeColor = SystemColors.ControlText;
            dgvTopProducts.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            dgvTopProducts.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
            dgvTopProducts.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle(dgvTopProducts.ColumnHeadersDefaultCellStyle)
            {
                BackColor = SystemColors.Control,
                ForeColor = SystemColors.WindowText,
                SelectionBackColor = SystemColors.Control,
                SelectionForeColor = SystemColors.WindowText
            };

            if (dgvTopProducts.Columns.Contains("ProductId"))
                dgvTopProducts.Columns["ProductId"].Visible = false;

            if (dgvTopProducts.Columns.Contains("ProductName"))
                dgvTopProducts.Columns["ProductName"].HeaderText = "Product Name";

            if (dgvTopProducts.Columns.Contains("CategoryName"))
                dgvTopProducts.Columns["CategoryName"].HeaderText = "Category";

            if (dgvTopProducts.Columns.Contains("SizeVariant"))
                dgvTopProducts.Columns["SizeVariant"].HeaderText = "Size / Variant";

            if (dgvTopProducts.Columns.Contains("UnitsSold"))
                dgvTopProducts.Columns["UnitsSold"].HeaderText = "Units Sold";

            if (dgvTopProducts.Columns.Contains("TotalRevenue"))
                dgvTopProducts.Columns["TotalRevenue"].HeaderText = "Total Revenue";
        }

        private void LoadLowStockAlerts(List<LowStockAlertModel> lowStockItems)
        {
            _totalLowStockCount = lowStockItems?.Count ?? 0;
            lblLowStockCountBadge.Text = _totalLowStockCount.ToString();
            lblLowStockCountBadge.Width = Math.Max(28, TextRenderer.MeasureText(lblLowStockCountBadge.Text, lblLowStockCountBadge.Font).Width + 12);
            btnToggleCritical.Text = _showCriticalOnly ? $"Show All ({_totalLowStockCount})" : "Critical Only";

            flpLowStock.SuspendLayout();
            flpLowStock.Controls.Clear();

            if (lowStockItems != null)
            {
                int rowWidth = Math.Max(220, flpLowStock.ClientSize.Width - 22);
                foreach (var alert in lowStockItems)
                {
                    var rowControl = new ucLowStockItem
                    {
                        Width = rowWidth,
                        Margin = new Padding(4, 0, 4, 4)
                    };
                    rowControl.SetData(alert);
                    rowControl.Visible = !_showCriticalOnly || rowControl.IsCritical;
                    flpLowStock.Controls.Add(rowControl);
                }
            }

            flpLowStock.ResumeLayout();
        }

        private void BtnToggleCritical_Click(object sender, EventArgs e)
        {
            _showCriticalOnly = !_showCriticalOnly;
            btnToggleCritical.Text = _showCriticalOnly ? $"Show All ({_totalLowStockCount})" : "Critical Only";

            flpLowStock.SuspendLayout();
            foreach (Control ctrl in flpLowStock.Controls)
            {
                if (ctrl is ucLowStockItem item)
                {
                    item.Visible = !_showCriticalOnly || item.IsCritical;
                }
            }
            flpLowStock.ResumeLayout();
        }
    }
}