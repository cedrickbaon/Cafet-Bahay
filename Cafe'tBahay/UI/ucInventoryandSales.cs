using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using BusinessLogic;

namespace UI
{
    public partial class ucInventoryandSales : UserControl
    {
        private DataTable _sourceTable;
        private DataTable _printedTable;
        private string _printedReportType = "Inventory";
        private string _printedFiltersSummary = "";
        private string _printedSummaryText = "";
        private readonly DataTable _movementLogTable = CreateMovementLogTable();

        public ucInventoryandSales()
        {
            InitializeComponent();
            dtpFromDate.Value = DateTime.Today.AddDays(-30);
            dtpToDate.Value = DateTime.Today;

            WireEvents();
            UiToolkit.Safe(InitializeFiltersAndLoad);
        }

        private static DataTable CreateMovementLogTable()
        {
            var dt = new DataTable("MovementLog");
            dt.Columns.Add("Date", typeof(string));
            dt.Columns.Add("Product", typeof(string));
            dt.Columns.Add("Type", typeof(string));
            dt.Columns.Add("QuantityChange", typeof(string));
            dt.Columns.Add("Reason", typeof(string));
            dt.Columns.Add("DoneBy", typeof(string));
            return dt;
        }

        private void WireEvents()
        {
            cmbReport.SelectedIndexChanged += (s, e) => UpdateFilterControlsState();
            txtSearch.TextChanged += (s, e) => ApplyLocalFilters();
            cmbCategory.SelectedIndexChanged += (s, e) => ApplyLocalFilters();
            cmbStock.SelectedIndexChanged += (s, e) => ApplyLocalFilters();
            btnApplyFilters.Click += (s, e) => UiToolkit.Safe(ApplyFiltersAndReload);
            btnPrintPreview.Click += (s, e) => ShowPrintPreview();
            btnStockIn.Click += (s, e) => OpenStockInDialog();
            btnStockAdjustment.Click += (s, e) => OpenStockAdjustmentDialog();
            btnMovementLog.Click += (s, e) => OpenMovementLogDialog();
            dtgReportGrid.CellFormatting += DtgReportGrid_CellFormatting;
        }

        private void InitializeFiltersAndLoad()
        {
            UiToolkit.BindCombo(cmbCategory, AppServices.Categories.Lookup(), true);
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;

            cmbReport.SelectedIndex = 0; // Inventory
            cmbStock.SelectedIndex = 0;  // All
            UpdateFilterControlsState();
            ApplyFiltersAndReload();
        }

        private void UpdateFilterControlsState()
        {
            bool isSales = string.Equals(Convert.ToString(cmbReport.SelectedItem), "Sales", StringComparison.OrdinalIgnoreCase);

            dtpFromDate.Enabled = isSales;
            dtpToDate.Enabled = isSales;
            lblFromDate.Enabled = isSales;
            lblToDate.Enabled = isSales;

            cmbCategory.Enabled = !isSales;
            cmbStock.Enabled = !isSales;
            txtSearch.Enabled = !isSales;
            lblCategory.Enabled = !isSales;
            lblStock.Enabled = !isSales;
            lblSearch.Enabled = !isSales;

            lblSectionTitle.Text = isSales ? "Sales Report" : "Inventory Report";
        }

        private void ApplyFiltersAndReload()
        {
            string report = Convert.ToString(cmbReport.SelectedItem);

            try
            {
                lblActiveCount.Text = "Active inventory products: " + AppServices.Products.CountActiveInventoryItems();
            }
            catch
            {
                // Keep existing label if count lookup is unavailable
            }

            if (string.Equals(report, "Sales", StringComparison.OrdinalIgnoreCase))
            {
                if (dtpFromDate.Value.Date > dtpToDate.Value.Date)
                {
                    MessageBox.Show(this, "Start date must not be after end date", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TimeZoneInfo tz;
                try { tz = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time"); }
                catch (TimeZoneNotFoundException) { tz = TimeZoneInfo.Local; }

                DateTime fromUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(dtpFromDate.Value.Date, DateTimeKind.Unspecified), tz);
                DateTime toUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(dtpToDate.Value.Date.AddDays(1), DateTimeKind.Unspecified), tz);

                _sourceTable = AppServices.Reports.Sales(fromUtc, toUtc);
                ConfigureSalesColumns();
                BindSalesRows();
            }
            else
            {
                int? catId = UiToolkit.SelectedId(cmbCategory);
                if (catId == 0) catId = null;

                string stockFilter = cmbStock.SelectedIndex <= 0 ? null : Convert.ToString(cmbStock.SelectedItem);
                _sourceTable = AppServices.Reports.Inventory(catId, stockFilter);

                ConfigureInventoryColumns();
                ApplyLocalFilters();
            }

            CaptureSnapshotForPrint();
        }

        private void ConfigureInventoryColumns()
        {
            dtgReportGrid.Columns.Clear();
            dtgReportGrid.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "1. Product ID", DataPropertyName = "Id", ReadOnly = true, FillWeight = 75F },
                new DataGridViewTextBoxColumn { Name = "colName", HeaderText = "2. Product Name", DataPropertyName = "Name", ReadOnly = true, FillWeight = 185F },
                new DataGridViewTextBoxColumn { Name = "colCategory", HeaderText = "3. Category", DataPropertyName = "CategoryName", ReadOnly = true, FillWeight = 135F },
                new DataGridViewTextBoxColumn { Name = "colSize", HeaderText = "4. Size / Variant", DataPropertyName = "Size", ReadOnly = true, FillWeight = 115F },
                new DataGridViewTextBoxColumn { Name = "colUnit", HeaderText = "5. Unit", DataPropertyName = "Unit", ReadOnly = true, FillWeight = 85F },
                new DataGridViewTextBoxColumn { Name = "colStock", HeaderText = "6. Current Stock", DataPropertyName = "StockQuantity", ReadOnly = true, FillWeight = 115F },
                new DataGridViewTextBoxColumn { Name = "colReorder", HeaderText = "7. Reorder Level", DataPropertyName = "ReorderLevel", ReadOnly = true, FillWeight = 115F },
                new DataGridViewTextBoxColumn { Name = "colStatus", HeaderText = "8. Stock Status", DataPropertyName = "StockStatus", ReadOnly = true, FillWeight = 125F }
            });
        }

        private void ConfigureSalesColumns()
        {
            dtgReportGrid.Columns.Clear();
            dtgReportGrid.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "colReceipt", HeaderText = "Receipt No.", DataPropertyName = "ReceiptNo", ReadOnly = true, FillWeight = 150F },
                new DataGridViewTextBoxColumn { Name = "colDate", HeaderText = "Date", DataPropertyName = "Date", ReadOnly = true, FillWeight = 160F },
                new DataGridViewTextBoxColumn { Name = "colCashier", HeaderText = "Cashier", DataPropertyName = "Cashier", ReadOnly = true, FillWeight = 160F },
                new DataGridViewTextBoxColumn
                {
                    Name = "colTotal",
                    HeaderText = "Total",
                    DataPropertyName = "Total",
                    ReadOnly = true,
                    FillWeight = 120F,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "₱#,##0.00" }
                }
            });
        }

        private void ApplyLocalFilters()
        {
            if (!string.Equals(Convert.ToString(cmbReport.SelectedItem), "Inventory", StringComparison.OrdinalIgnoreCase))
                return;

            if (_sourceTable == null)
            {
                ShowEmptyState("No records found");
                lblSummaryFooter.Text = "Total Products: 0 | Low Stock: 0";
                return;
            }

            DataTable filtered = _sourceTable.Clone();
            string keyword = txtSearch.Text.Trim();
            int? selectedCategoryId = UiToolkit.SelectedId(cmbCategory);
            if (selectedCategoryId == 0) selectedCategoryId = null;
            string selectedCategoryName = selectedCategoryId.HasValue ? Convert.ToString(cmbCategory.Text) : null;
            string selectedStock = Convert.ToString(cmbStock.SelectedItem);

            foreach (DataRow row in _sourceTable.Rows)
            {
                if (HasColumn(row, "Status") && string.Equals(Convert.ToString(row["Status"]), "Inactive", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (selectedCategoryId.HasValue)
                {
                    bool matchedCat = false;
                    if (HasColumn(row, "CategoryId") && row["CategoryId"] != DBNull.Value && Convert.ToInt32(row["CategoryId"]) == selectedCategoryId.Value)
                        matchedCat = true;
                    else if (HasColumn(row, "CategoryName") && !string.IsNullOrWhiteSpace(selectedCategoryName) &&
                             string.Equals(Convert.ToString(row["CategoryName"]), selectedCategoryName, StringComparison.OrdinalIgnoreCase))
                        matchedCat = true;

                    if (!matchedCat) continue;
                }

                if (!string.IsNullOrEmpty(keyword))
                {
                    string prodName = HasColumn(row, "Name") ? Convert.ToString(row["Name"]) : "";
                    if (prodName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) < 0)
                        continue;
                }

                decimal currentStock = GetDecimal(row, "StockQuantity");
                decimal reorderLevel = GetDecimal(row, "ReorderLevel");
                string computedStatus = ComputeStockStatus(currentStock, reorderLevel);

                if (HasColumn(filtered, "StockStatus"))
                    row["StockStatus"] = computedStatus;

                if (!string.IsNullOrEmpty(selectedStock) && !string.Equals(selectedStock, "All", StringComparison.OrdinalIgnoreCase))
                {
                    if (!string.Equals(computedStatus, selectedStock, StringComparison.OrdinalIgnoreCase))
                        continue;
                }

                filtered.ImportRow(row);
            }

            BindGridAndHideCategoryId(filtered);

            int lowStockCount = 0;
            foreach (DataRow r in filtered.Rows)
            {
                decimal stk = GetDecimal(r, "StockQuantity");
                decimal ro = GetDecimal(r, "ReorderLevel");
                if (stk <= ro) lowStockCount++;
            }

            lblSummaryFooter.Text = $"Total Products: {filtered.Rows.Count} | Low Stock: {lowStockCount}";
        }

        private void BindSalesRows()
        {
            if (_sourceTable == null || _sourceTable.Rows.Count == 0)
            {
                ShowEmptyState("No records found");
                lblSummaryFooter.Text = "Total Sales: ₱0.00 | Transactions: 0";
                return;
            }

            BindGridAndHideCategoryId(_sourceTable);

            decimal totalSales = 0m;
            foreach (DataRow r in _sourceTable.Rows)
            {
                if (HasColumn(r, "Total") && r["Total"] != DBNull.Value)
                    totalSales += Convert.ToDecimal(r["Total"]);
            }

            lblSummaryFooter.Text = $"Total Sales: ₱{totalSales:N2} | Transactions: {_sourceTable.Rows.Count}";
        }

        private void BindGridAndHideCategoryId(DataTable table)
        {
            if (table == null || table.Rows.Count == 0)
            {
                ShowEmptyState("No records found");
                return;
            }

            lblEmptyMessage.Visible = false;
            dtgReportGrid.Visible = true;
            dtgReportGrid.DataSource = table;

            if (dtgReportGrid.Columns.Contains("CategoryId"))
                dtgReportGrid.Columns["CategoryId"].Visible = false;

            dtgReportGrid.ClearSelection();
        }

        private void ShowEmptyState(string message)
        {
            dtgReportGrid.DataSource = null;
            dtgReportGrid.Visible = false;
            lblEmptyMessage.Text = message;
            lblEmptyMessage.Visible = true;
        }

        private void DtgReportGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var col = dtgReportGrid.Columns[e.ColumnIndex];
            if (col.Name != "colStatus") return;

            string statusText = Convert.ToString(e.Value);
            if (string.Equals(statusText, "Out of Stock", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                e.CellStyle.Font = new Font(dtgReportGrid.Font, FontStyle.Bold);
            }
            else if (string.Equals(statusText, "Low Stock", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                e.CellStyle.Font = new Font(dtgReportGrid.Font, FontStyle.Bold);
            }
            else
            {
                e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                e.CellStyle.Font = new Font(dtgReportGrid.Font, FontStyle.Regular);
            }
        }

        private static string ComputeStockStatus(decimal stock, decimal reorderLevel)
        {
            if (stock <= 0m) return "Out of Stock";
            if (stock <= reorderLevel) return "Low Stock";
            return "In Stock";
        }

        private void CaptureSnapshotForPrint()
        {
            _printedReportType = Convert.ToString(cmbReport.SelectedItem);
            _printedSummaryText = lblSummaryFooter.Text;

            if (string.Equals(_printedReportType, "Sales", StringComparison.OrdinalIgnoreCase))
            {
                _printedFiltersSummary = $"Report: Sales | From: {dtpFromDate.Value:yyyy-MM-dd} | To: {dtpToDate.Value:yyyy-MM-dd}";
            }
            else
            {
                _printedFiltersSummary = $"Report: Inventory | Category: {cmbCategory.Text} | Stock: {cmbStock.Text} | Search: \"{txtSearch.Text.Trim()}\"";
            }

            if (dtgReportGrid.DataSource is DataTable dt)
                _printedTable = dt.Copy();
            else
                _printedTable = null;
        }

        private void ShowPrintPreview()
        {
            DataTable tableToPrint = _printedTable;
            string reportName = string.Equals(_printedReportType, "Sales", StringComparison.OrdinalIgnoreCase)
                ? "Sales Report"
                : "Inventory Report";
            string filtersText = string.IsNullOrWhiteSpace(_printedFiltersSummary) ? "None" : _printedFiltersSummary;
            string summaryText = string.IsNullOrWhiteSpace(_printedSummaryText) ? "" : _printedSummaryText;
            string printedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            string loggedInAdmin = GetLoggedInUserName();

            var doc = new PrintDocument();
            int rowIndex = 0;

            doc.BeginPrint += (s, e) => rowIndex = 0;
            doc.PrintPage += (s, e) =>
            {
                float x = e.MarginBounds.Left;
                float y = e.MarginBounds.Top;

                using (var fTitle = new Font("Segoe UI", 15F, FontStyle.Bold))
                using (var fMeta = new Font("Segoe UI", 9.5F, FontStyle.Regular))
                using (var fRow = new Font("Consolas", 9F, FontStyle.Regular))
                using (var fBold = new Font("Segoe UI", 10F, FontStyle.Bold))
                {
                    e.Graphics.DrawString(reportName, fTitle, Brushes.Black, x, y);
                    y += 26;
                    e.Graphics.DrawString("Cafe't Bahay", fBold, Brushes.Black, x, y);
                    y += 20;
                    e.Graphics.DrawString($"Printed: {printedAt}   |   Admin: {loggedInAdmin}", fMeta, Brushes.Black, x, y);
                    y += 18;
                    e.Graphics.DrawString($"Filters: {filtersText}", fMeta, Brushes.Black, x, y);
                    y += 24;

                    if (tableToPrint == null || tableToPrint.Rows.Count == 0)
                    {
                        e.Graphics.DrawString("No records found", fRow, Brushes.Black, x, y);
                        y += 24;
                    }
                    else
                    {
                        string header = string.Join(" | ", tableToPrint.Columns.Cast<DataColumn>()
                            .Where(c => !string.Equals(c.ColumnName, "CategoryId", StringComparison.OrdinalIgnoreCase))
                            .Select(c => c.ColumnName));
                        e.Graphics.DrawString(header, new Font(fRow, FontStyle.Bold), Brushes.Black, x, y);
                        y += 20;

                        while (rowIndex < tableToPrint.Rows.Count && y < e.MarginBounds.Bottom - 45)
                        {
                            DataRow r = tableToPrint.Rows[rowIndex++];
                            string line = string.Join(" | ", tableToPrint.Columns.Cast<DataColumn>()
                                .Where(c => !string.Equals(c.ColumnName, "CategoryId", StringComparison.OrdinalIgnoreCase))
                                .Select(c => Convert.ToString(r[c])));

                            while (line.Length > 105)
                            {
                                e.Graphics.DrawString(line.Substring(0, 105), fRow, Brushes.Black, x, y);
                                y += 16;
                                line = line.Substring(105);
                            }

                            e.Graphics.DrawString(line, fRow, Brushes.Black, x, y);
                            y += 20;
                        }
                    }

                    if (!string.IsNullOrEmpty(summaryText))
                    {
                        y += 10;
                        e.Graphics.DrawString(summaryText, fBold, Brushes.Black, x, Math.Min(y, e.MarginBounds.Bottom - 22));
                    }
                }

                e.HasMorePages = tableToPrint != null && rowIndex < tableToPrint.Rows.Count;
            };

            using (var previewForm = new Form())
            {
                previewForm.Text = $"{reportName} — Print Preview";
                previewForm.Size = new Size(980, 720);
                previewForm.StartPosition = FormStartPosition.CenterParent;

                var viewer = new PrintPreviewControl
                {
                    Document = doc,
                    Dock = DockStyle.Fill,
                    Zoom = 1.0
                };

                var bottomPanel = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 48,
                    BackColor = Color.FromArgb(248, 250, 252)
                };

                var btnPrint = new Button
                {
                    Text = "Print",
                    Width = 100,
                    Height = 30,
                    Location = new Point(740, 9)
                };
                btnPrint.Click += (s, e) =>
                {
                    using (var dlg = new PrintDialog { Document = doc })
                    {
                        if (dlg.ShowDialog(previewForm) == DialogResult.OK)
                            doc.Print();
                    }
                };

                var btnClose = new Button
                {
                    Text = "Close",
                    Width = 100,
                    Height = 30,
                    Location = new Point(850, 9)
                };
                btnClose.Click += (s, e) => previewForm.Close();

                bottomPanel.Controls.Add(btnPrint);
                bottomPanel.Controls.Add(btnClose);
                previewForm.Controls.Add(viewer);
                previewForm.Controls.Add(bottomPanel);
                previewForm.ShowDialog(this);
            }
        }

        private void OpenStockInDialog()
        {
            DataTable products = AppServices.Products.GetAll();
            DataTable suppliers = AppServices.Suppliers.GetAll();

            using (var dlg = new Form())
            {
                dlg.Text = "Stock-In (Restock)";
                dlg.Size = new Size(420, 280);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;

                var lblProd = new Label { Text = "Product:", Location = new Point(20, 20), AutoSize = true };
                var cmbProd = new ComboBox { Location = new Point(140, 17), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbProd.DataSource = products;
                cmbProd.DisplayMember = products.Columns.Contains("Name") ? "Name" : products.Columns[1].ColumnName;
                cmbProd.ValueMember = products.Columns.Contains("Id") ? "Id" : products.Columns[0].ColumnName;

                var lblSup = new Label { Text = "Supplier:", Location = new Point(20, 60), AutoSize = true };
                var cmbSup = new ComboBox { Location = new Point(140, 57), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbSup.DataSource = suppliers;
                cmbSup.DisplayMember = suppliers.Columns.Contains("SupplierName") ? "SupplierName" : suppliers.Columns[1].ColumnName;
                cmbSup.ValueMember = suppliers.Columns.Contains("Id") ? "Id" : suppliers.Columns[0].ColumnName;

                var lblQty = new Label { Text = "Quantity:", Location = new Point(20, 100), AutoSize = true };
                var numQty = new NumericUpDown { Location = new Point(140, 97), Width = 240, DecimalPlaces = 2, Maximum = 100000000m };

                var lblDate = new Label { Text = "Date:", Location = new Point(20, 140), AutoSize = true };
                var dtpDate = new DateTimePicker { Location = new Point(140, 137), Width = 240, Format = DateTimePickerFormat.Short, Value = DateTime.Today };

                var btnSave = new Button { Text = "Save", Location = new Point(195, 190), Width = 90, Height = 32 };
                var btnCancel = new Button { Text = "Cancel", Location = new Point(290, 190), Width = 90, Height = 32, DialogResult = DialogResult.Cancel };

                btnSave.Click += (s, e) =>
                {
                    if (!TryGetSelectedComboId(cmbProd, products, out int productId) ||
                        !TryGetSelectedComboId(cmbSup, suppliers, out int supplierId) ||
                        string.IsNullOrWhiteSpace(dtpDate.Text))
                    {
                        MessageBox.Show(dlg, "Please fill in all fields", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (numQty.Value <= 0m)
                    {
                        MessageBox.Show(dlg, "Quantity must be greater than 0", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string supName = cmbSup.Text;
                    decimal qty = numQty.Value;
                    DateTime moveDate = dtpDate.Value.Date;
                    string changeLabel = $"+{qty:0.##}";
                    string reason = $"Supplier: {supName}";

                    try
                    {
                        ApplyStockDelta(productId, qty, "Stock-In", changeLabel, reason, moveDate);
                        MessageBox.Show(dlg, "Stock-In saved successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(dlg, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.AddRange(new Control[] { lblProd, cmbProd, lblSup, cmbSup, lblQty, numQty, lblDate, dtpDate, btnSave, btnCancel });
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    ApplyFiltersAndReload();
                }
            }
        }

        private void OpenStockAdjustmentDialog()
        {
            DataTable products = AppServices.Products.GetAll();

            using (var dlg = new Form())
            {
                dlg.Text = "Stock Adjustment";
                dlg.Size = new Size(430, 310);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;

                var lblProd = new Label { Text = "Product:", Location = new Point(20, 20), AutoSize = true };
                var cmbProd = new ComboBox { Location = new Point(140, 17), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbProd.DataSource = products;
                cmbProd.DisplayMember = products.Columns.Contains("Name") ? "Name" : products.Columns[1].ColumnName;
                cmbProd.ValueMember = products.Columns.Contains("Id") ? "Id" : products.Columns[0].ColumnName;
                cmbProd.SelectedIndex = -1;

                var lblMode = new Label { Text = "Action:", Location = new Point(20, 60), AutoSize = true };
                var cmbMode = new ComboBox { Location = new Point(140, 57), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbMode.Items.AddRange(new object[] { "Add", "Deduct" });
                cmbMode.SelectedIndex = 0;

                var lblQty = new Label { Text = "Quantity:", Location = new Point(20, 100), AutoSize = true };
                var numQty = new NumericUpDown { Location = new Point(140, 97), Width = 250, DecimalPlaces = 2, Maximum = 100000000m };

                var lblReason = new Label { Text = "Reason:", Location = new Point(20, 140), AutoSize = true };
                var cmbReason = new ComboBox { Location = new Point(140, 137), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbReason.Items.AddRange(new object[] { "Damaged", "Expired", "Miscount", "Other" });
                cmbReason.SelectedIndex = -1;

                var btnSave = new Button { Text = "Save", Location = new Point(205, 215), Width = 90, Height = 32 };
                var btnCancel = new Button { Text = "Cancel", Location = new Point(300, 215), Width = 90, Height = 32, DialogResult = DialogResult.Cancel };

                btnSave.Click += (s, e) =>
                {
                    if (cmbProd.SelectedIndex < 0 || !TryGetSelectedComboId(cmbProd, products, out int productId))
                    {
                        MessageBox.Show(dlg, "Select a product first", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (numQty.Value <= 0m)
                    {
                        MessageBox.Show(dlg, "Quantity must be greater than 0", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (cmbMode.SelectedIndex < 0 || cmbReason.SelectedIndex < 0 || string.IsNullOrWhiteSpace(cmbReason.Text))
                    {
                        MessageBox.Show(dlg, "Please fill in all fields", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string prodName = cmbProd.Text;
                    bool isDeduct = string.Equals(Convert.ToString(cmbMode.SelectedItem), "Deduct", StringComparison.OrdinalIgnoreCase);
                    decimal qty = numQty.Value;
                    string reason = Convert.ToString(cmbReason.SelectedItem);

                    decimal currentStock = GetCurrentProductStock(products, productId);
                    if (isDeduct && currentStock - qty < 0m)
                    {
                        MessageBox.Show(dlg, "Not enough stock to deduct", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DialogResult confirm = MessageBox.Show(
                        dlg,
                        $"Are you sure you want to adjust the stock of {prodName}?",
                        "Confirm Adjustment",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm != DialogResult.Yes) return;

                    decimal delta = isDeduct ? -qty : qty;
                    string changeLabel = isDeduct ? $"-{qty:0.##}" : $"+{qty:0.##}";

                    try
                    {
                        ApplyStockDelta(productId, delta, "Adjustment", changeLabel, reason, DateTime.Now);
                        MessageBox.Show(dlg, "Stock adjustment saved", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(dlg, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.AddRange(new Control[] { lblProd, cmbProd, lblMode, cmbMode, lblQty, numQty, lblReason, cmbReason, btnSave, btnCancel });
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    ApplyFiltersAndReload();
                }
            }
        }

        private static bool TryGetSelectedComboId(ComboBox combo, DataTable source, out int id)
        {
            id = 0;
            if (combo == null) return false;

            if (combo.SelectedValue != null && combo.SelectedValue != DBNull.Value && !(combo.SelectedValue is DataRowView))
            {
                return int.TryParse(Convert.ToString(combo.SelectedValue), out id);
            }

            if (combo.SelectedItem is DataRowView drv)
            {
                string idCol = (source != null && source.Columns.Contains("Id"))
                    ? "Id"
                    : drv.Row.Table.Columns[0].ColumnName;
                if (drv.Row.Table.Columns.Contains(idCol) && drv[idCol] != DBNull.Value)
                {
                    return int.TryParse(Convert.ToString(drv[idCol]), out id);
                }
            }

            return false;
        }

        private void OpenMovementLogDialog()
        {
            DataTable source = LoadMovementLogData();

            using (var dlg = new Form())
            {
                dlg.Text = "Stock Movement Log";
                dlg.Size = new Size(820, 480);
                dlg.StartPosition = FormStartPosition.CenterParent;

                var grid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    RowHeadersVisible = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    DataSource = source
                };

                var btnClose = new Button
                {
                    Text = "Close",
                    Dock = DockStyle.Bottom,
                    Height = 36
                };
                btnClose.Click += (s, e) => dlg.Close();

                dlg.Controls.Add(grid);
                dlg.Controls.Add(btnClose);
                dlg.ShowDialog(this);
            }
        }

        private void ApplyStockDelta(int productId, decimal delta, string movementType, string changeLabel, string reason, DateTime date)
        {
            string prodName = ResolveProductName(productId);
            string doneBy = GetLoggedInUserName();

            SchemaInitializer.AdjustStockAndLogMovement(
                AppServices.ConnectionString,
                productId,
                prodName,
                delta,
                movementType,
                changeLabel,
                reason,
                doneBy,
                date);

            RecordMovement(date, prodName, movementType, changeLabel, reason, doneBy);
        }

        private DataTable LoadMovementLogData()
        {
            try
            {
                DataTable dbTable = SchemaInitializer.GetMovementLog(AppServices.ConnectionString);
                if (dbTable != null && dbTable.Rows.Count > 0)
                    return dbTable;
            }
            catch
            {
                // Fall back to in-memory rows if database read is unavailable
            }

            return _movementLogTable;
        }

        private void RecordMovement(DateTime date, string productName, string type, string quantityChange, string reason, string doneBy)
        {
            _movementLogTable.Rows.Add(
                date.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                productName,
                type,
                quantityChange,
                reason,
                doneBy);
        }

        private string ResolveProductName(int productId)
        {
            try
            {
                DataTable products = AppServices.Products.GetAll();
                if (products != null && products.Columns.Contains("Id"))
                {
                    string nameCol = products.Columns.Contains("Name")
                        ? "Name"
                        : (products.Columns.Count > 1 ? products.Columns[1].ColumnName : null);

                    if (nameCol != null)
                    {
                        foreach (DataRow r in products.Rows)
                        {
                            if (r["Id"] != DBNull.Value && Convert.ToInt32(r["Id"]) == productId)
                                return Convert.ToString(r[nameCol]);
                        }
                    }
                }
            }
            catch
            {
                // Fallback below
            }

            return $"Product #{productId}";
        }

        private static decimal GetCurrentProductStock(DataTable products, int productId)
        {
            if (products == null || !products.Columns.Contains("Id")) return 0m;
            foreach (DataRow r in products.Rows)
            {
                if (r["Id"] != DBNull.Value && Convert.ToInt32(r["Id"]) == productId)
                {
                    if (products.Columns.Contains("StockQuantity") && r["StockQuantity"] != DBNull.Value)
                        return Convert.ToDecimal(r["StockQuantity"]);
                }
            }
            return 0m;
        }

        private static string GetLoggedInUserName()
        {
            try
            {
                object session = AppServices.Session;
                if (session != null)
                {
                    foreach (string propName in new[] { "Username", "UserName", "FullName", "Name", "CurrentUser" })
                    {
                        var prop = session.GetType().GetProperty(propName);
                        if (prop != null)
                        {
                            object val = prop.GetValue(session);
                            if (val != null && !string.IsNullOrWhiteSpace(val.ToString()))
                                return val.ToString();
                        }
                    }
                }
            }
            catch
            {
                // Fallback below
            }
            return "Admin";
        }

        private static bool HasColumn(DataRow row, string col) =>
            row != null && row.Table != null && row.Table.Columns.Contains(col);

        private static bool HasColumn(DataTable table, string col) =>
            table != null && table.Columns.Contains(col);

        private static decimal GetDecimal(DataRow row, string col) =>
            HasColumn(row, col) && row[col] != DBNull.Value ? Convert.ToDecimal(row[col]) : 0m;
    }
}