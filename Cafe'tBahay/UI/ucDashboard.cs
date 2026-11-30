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
            InitializeProfitFilter();
            WireEvents();
        }

        private void InitializeProfitFilter()
        {
            if (cmbProfitFilter.Items.Count == 0)
            {
                cmbProfitFilter.Items.AddRange(new object[]
                {
                    "All Time",
                    "Today",
                    "This Week",
                    "This Month",
                    "This Year"
                });
            }

            if (cmbProfitFilter.SelectedIndex < 0)
            {
                cmbProfitFilter.SelectedItem = "All Time";
                if (cmbProfitFilter.SelectedIndex < 0 && cmbProfitFilter.Items.Count > 0)
                    cmbProfitFilter.SelectedIndex = 0;
            }
        }

        private void WireEvents()
        {
            this.Load += (s, e) => UiToolkit.Safe(RefreshDashboard);
            this.VisibleChanged += (s, e) =>
            {
                if (this.Visible && this.IsHandleCreated)
                    UiToolkit.Safe(RefreshDashboard);
            };
            cmbProfitFilter.SelectedIndexChanged += (s, e) => UiToolkit.Safe(LoadPeriodMetrics);
            cmbCategoryFilter.SelectedIndexChanged += (s, e) => UiToolkit.Safe(LoadTopSellingGrid);
            btnToggleCritical.Click += BtnToggleCritical_Click;
            lnkReviewLow.LinkClicked += (s, e) => ReviewLowStockClicked?.Invoke(this, EventArgs.Empty);
        }

        public void RefreshDashboard()
        {
            InitializeProfitFilter();

            DashboardSummaryModel summary = _dashboardService.GetDashboardSummary();
            LoadLowStockSummary(summary);
            LoadPeriodMetrics();

            List<TopSellingProductModel> allProducts = _dashboardService.GetTopSellingProducts("All Categories");
            LoadCategories(allProducts);
            LoadTopSellingGrid();

            List<LowStockAlertModel> lowStockItems = _dashboardService.GetLowStockAlerts();
            LoadLowStockAlerts(lowStockItems);
        }

        private void LoadPeriodMetrics()
        {
            string period = cmbProfitFilter.SelectedItem?.ToString() ?? "All Time";
            DashboardPeriodMetricsModel metrics = _dashboardService.GetPeriodMetrics(period);

            lblSalesValue.Text = metrics.TotalSales.ToString("C2", _phCulture);
            lblTxCount.Text = metrics.TransactionCount.ToString();

            lblProfitValue.Text = metrics.Profit.ToString("C2", _phCulture);
            lblProfitValue.ForeColor = metrics.Profit < 0m
                ? Color.FromArgb(185, 28, 28)
                : Color.FromArgb(22, 101, 52);

            if (lblProfitCompare != null)
                lblProfitCompare.Text = string.Empty;

            // Low-Stock Items is intentionally NOT updated or filtered here.
        }

        private void LoadLowStockSummary(DashboardSummaryModel summary)
        {
            if (summary == null) return;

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
            {
                dgvTopProducts.Columns["TotalRevenue"].HeaderText = "Total Revenue";
                dgvTopProducts.Columns["TotalRevenue"].DefaultCellStyle.Format = "C2";
                dgvTopProducts.Columns["TotalRevenue"].DefaultCellStyle.FormatProvider = _phCulture;
            }

            if (dgvTopProducts.Columns.Contains("TotalCost"))
            {
                dgvTopProducts.Columns["TotalCost"].HeaderText = "Total Cost";
                dgvTopProducts.Columns["TotalCost"].DefaultCellStyle.Format = "C2";
                dgvTopProducts.Columns["TotalCost"].DefaultCellStyle.FormatProvider = _phCulture;
            }

            if (dgvTopProducts.Columns.Contains("TotalProfit"))
            {
                dgvTopProducts.Columns["TotalProfit"].HeaderText = "Net Profit";
                dgvTopProducts.Columns["TotalProfit"].DefaultCellStyle.Format = "C2";
                dgvTopProducts.Columns["TotalProfit"].DefaultCellStyle.FormatProvider = _phCulture;
            }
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