using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using BusinessLogic;

namespace UI
{
    public partial class ucSalesReport : UserControl
    {
        private readonly CultureInfo _phCulture = new CultureInfo("en-PH");
        private ReceiptPrintDataModel _activeReceiptToPrint;

        public ucSalesReport()
        {
            InitializeComponent();
            InitializeDateDefaults();
            WireEvents();
        }

        private void InitializeDateDefaults()
        {
            DateTime today = DateTime.Today;
            dtpFromDate.Value = new DateTime(today.Year, today.Month, 1);
            dtpToDate.Value = today;
        }

        private void WireEvents()
        {
            this.Load += (s, e) => UiToolkit.Safe(ApplyFilter);
            btnFilter.Click += (s, e) => UiToolkit.Safe(ApplyFilter);
            btnPrintReceipt.Click += (s, e) => UiToolkit.Safe(PrintSelectedTransactionReceipt);
        }

        private void ApplyFilter()
        {
            SalesReportSummaryModel report = SalesReportHelper.LoadReport(
                AppServices.ConnectionString,
                dtpFromDate.Value.Date,
                dtpToDate.Value.Date);

            lblTotalSalesValue.Text = report.TotalCompletedSales.ToString("C2", _phCulture);
            lblCompletedValue.Text = report.CompletedReceipts.ToString();
            lblTotalProfitValue.Text = report.TotalNetProfit.ToString("C2", _phCulture);
            lblTotalProfitValue.ForeColor = report.TotalNetProfit < 0m
                ? Color.FromArgb(185, 28, 28)
                : Color.FromArgb(22, 101, 52);

            var txTable = new DataTable();
            txTable.Columns.Add("SaleId", typeof(int));
            txTable.Columns.Add("Receipt No.", typeof(string));
            txTable.Columns.Add("Date", typeof(string));
            txTable.Columns.Add("Cashier", typeof(string));
            txTable.Columns.Add("Total (₱)", typeof(string));
            txTable.Columns.Add("Status", typeof(string));

            foreach (var tx in report.Transactions)
            {
                txTable.Rows.Add(
                    tx.SaleId,
                    tx.ReceiptNo,
                    tx.Date.ToString("yyyy-MM-dd HH:mm:ss"),
                    tx.Cashier,
                    tx.Total.ToString("C2", _phCulture),
                    tx.Status);
            }

            dtgTransactions.DataSource = null;
            dtgTransactions.DataSource = txTable;
            if (dtgTransactions.Columns.Contains("SaleId"))
                dtgTransactions.Columns["SaleId"].Visible = false;

            var topTable = new DataTable();
            topTable.Columns.Add("Product", typeof(string));
            topTable.Columns.Add("Sold", typeof(decimal));
            topTable.Columns.Add("Revenue", typeof(string));

            foreach (var item in report.TopSellingProducts)
            {
                topTable.Rows.Add(
                    item.Product,
                    item.Sold,
                    item.Revenue.ToString("C2", _phCulture));
            }

            dtgTopProducts.DataSource = null;
            dtgTopProducts.DataSource = topTable;
        }

        private void PrintSelectedTransactionReceipt()
        {
            if (dtgTransactions.CurrentRow == null)
            {
                MessageBox.Show(this, "Select a transaction row first to print its receipt.", "Print Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            object idObj = dtgTransactions.CurrentRow.Cells["SaleId"]?.Value;
            if (idObj == null || !int.TryParse(Convert.ToString(idObj), out int saleId) || saleId <= 0)
            {
                MessageBox.Show(this, "Could not determine the selected transaction ID.", "Print Receipt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _activeReceiptToPrint = SalesReportHelper.GetReceiptForSale(AppServices.ConnectionString, saleId);
            if (_activeReceiptToPrint == null)
            {
                MessageBox.Show(this, "Transaction details were not found in the database.", "Print Receipt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var doc = new PrintDocument())
            {
                doc.DocumentName = $"Receipt_{_activeReceiptToPrint.ReceiptNo}";
                doc.PrintPage += PrintReceiptPage;

                using (var preview = new PrintPreviewDialog())
                {
                    preview.Document = doc;
                    preview.Width = 460;
                    preview.Height = 680;
                    preview.ShowDialog(this);
                }
            }
        }

        private void PrintReceiptPage(object sender, PrintPageEventArgs e)
        {
            if (_activeReceiptToPrint == null)
                return;

            Graphics g = e.Graphics;
            float x = 16f;
            float y = 16f;
            float lineHeight = 18f;

            using (var titleFont = new Font("Consolas", 12f, FontStyle.Bold))
            using (var bodyFont = new Font("Consolas", 9.5f, FontStyle.Regular))
            using (var boldFont = new Font("Consolas", 9.5f, FontStyle.Bold))
            {
                g.DrawString("CAFE'T BAHAY (REPRINT)", titleFont, Brushes.Black, x, y);
                y += lineHeight + 4f;
                g.DrawString($"Receipt No: {_activeReceiptToPrint.ReceiptNo}", bodyFont, Brushes.Black, x, y);
                y += lineHeight;
                g.DrawString($"Date:       {_activeReceiptToPrint.SoldAt:yyyy-MM-dd HH:mm:ss}", bodyFont, Brushes.Black, x, y);
                y += lineHeight;
                g.DrawString($"Cashier:    {_activeReceiptToPrint.CashierName}", bodyFont, Brushes.Black, x, y);
                y += lineHeight;
                g.DrawString($"Customer:   {_activeReceiptToPrint.CustomerName}", bodyFont, Brushes.Black, x, y);
                y += lineHeight + 6f;

                g.DrawString("----------------------------------------", bodyFont, Brushes.Black, x, y);
                y += lineHeight;

                foreach (DataRow row in _activeReceiptToPrint.Items.Rows)
                {
                    string prod = Convert.ToString(row["Product"]);
                    decimal qty = row["Qty"] != DBNull.Value ? Convert.ToDecimal(row["Qty"]) : 0m;
                    decimal total = row["LineTotal"] != DBNull.Value ? Convert.ToDecimal(row["LineTotal"]) : 0m;

                    g.DrawString($"{prod} (x{qty:0.##})", bodyFont, Brushes.Black, x, y);
                    y += lineHeight;
                    g.DrawString($"   {total.ToString("C2", _phCulture)}", bodyFont, Brushes.Black, x, y);
                    y += lineHeight;
                }

                g.DrawString("----------------------------------------", bodyFont, Brushes.Black, x, y);
                y += lineHeight;
                g.DrawString($"Subtotal: {_activeReceiptToPrint.SubTotal.ToString("C2", _phCulture)}", bodyFont, Brushes.Black, x, y);
                y += lineHeight;
                g.DrawString($"Discount: {_activeReceiptToPrint.DiscountAmount.ToString("C2", _phCulture)}", bodyFont, Brushes.Black, x, y);
                y += lineHeight;
                g.DrawString($"TOTAL:    {_activeReceiptToPrint.GrandTotal.ToString("C2", _phCulture)}", boldFont, Brushes.Black, x, y);
                y += lineHeight;
                g.DrawString($"Payment:  {_activeReceiptToPrint.Payment.ToString("C2", _phCulture)}", bodyFont, Brushes.Black, x, y);
                y += lineHeight;
                g.DrawString($"Change:   {_activeReceiptToPrint.Change.ToString("C2", _phCulture)}", bodyFont, Brushes.Black, x, y);
            }

            e.HasMorePages = false;
        }
    }
}