using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using Model;

namespace UI
{
    public partial class ucNewSales : UserControl
    {
        private DataTable _productTable;
        private readonly List<ProductLookupItem> _activeProducts = new List<ProductLookupItem>();
        private readonly BindingList<SaleRow> _cart = new BindingList<SaleRow>();
        private Receipt _lastReceipt;
        private string _lastCustomerName = "";
        private decimal _shiftSalesTotal = 0m;
        private int _shiftSalesCount = 0;
        private bool _isEditingQty = false;

        public ucNewSales()
        {
            InitializeComponent();
            HideReloadStockButton();
            ConfigureGrid();
            WireEvents();
            UpdateTotals();
            UiToolkit.Safe(RefreshProducts);
        }

        private void HideReloadStockButton()
        {
            Control[] matches = Controls.Find("btnReloadList", true);
            foreach (Control ctrl in matches)
            {
                ctrl.Visible = false;
                ctrl.Enabled = false;
            }
        }

        private class ProductLookupItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Size { get; set; }
            public string Unit { get; set; }
            public decimal Price { get; set; }
            public decimal StockQuantity { get; set; }
            public decimal ReorderLevel { get; set; }
            public string StockStatus { get; set; }

            public string DisplayText =>
                $"{Id} - {Name} ({Size})  •  ₱{Price:N2}/{Unit}  •  Stock: {StockQuantity:0.##}";
        }

        public class SaleRow
        {
            public string RemoveAction => "×";
            public int ProductId { get; set; }
            public decimal Quantity { get; set; }
            public string Unit { get; set; }
            public string Name { get; set; }
            public string Size { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal Subtotal => UnitPrice * Quantity;
        }

        private void ConfigureGrid()
        {
            dtgCart.AutoGenerateColumns = false;
            dtgCart.ReadOnly = false;
            dtgCart.EditMode = DataGridViewEditMode.EditOnEnter;
            dtgCart.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dtgCart.EnableHeadersVisualStyles = false;
            dtgCart.Columns.Clear();

            dtgCart.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dtgCart.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 116, 139);
            dtgCart.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            dtgCart.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(100, 116, 139);
            dtgCart.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dtgCart.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dtgCart.DefaultCellStyle.BackColor = Color.White;
            dtgCart.DefaultCellStyle.ForeColor = Color.FromArgb(27, 36, 48);
            dtgCart.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dtgCart.DefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dtgCart.DefaultCellStyle.SelectionForeColor = Color.FromArgb(27, 36, 48);

            var colRemove = new DataGridViewButtonColumn
            {
                Name = "colRemove",
                HeaderText = "Action",
                DataPropertyName = "RemoveAction",
                ReadOnly = true,
                FlatStyle = FlatStyle.Flat,
                FillWeight = 55F
            };
            colRemove.DefaultCellStyle.BackColor = Color.FromArgb(220, 38, 38);
            colRemove.DefaultCellStyle.ForeColor = Color.White;
            colRemove.DefaultCellStyle.SelectionBackColor = Color.FromArgb(185, 28, 28);
            colRemove.DefaultCellStyle.SelectionForeColor = Color.White;
            colRemove.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            colRemove.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var colQty = new DataGridViewTextBoxColumn
            {
                Name = "colCartQty",
                HeaderText = "QTY",
                DataPropertyName = "Quantity",
                ReadOnly = false,
                FillWeight = 70F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "0.##",
                    BackColor = Color.FromArgb(248, 250, 252),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
                }
            };

            var colUnit = new DataGridViewTextBoxColumn
            {
                Name = "colCartUnit",
                HeaderText = "Unit",
                DataPropertyName = "Unit",
                ReadOnly = true,
                FillWeight = 60F
            };

            var colName = new DataGridViewTextBoxColumn
            {
                Name = "colCartName",
                HeaderText = "Product",
                DataPropertyName = "Name",
                ReadOnly = true,
                FillWeight = 175F,
                DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) }
            };

            var colSize = new DataGridViewTextBoxColumn
            {
                Name = "colCartSize",
                HeaderText = "Size",
                DataPropertyName = "Size",
                ReadOnly = true,
                FillWeight = 75F
            };

            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colCartPrice",
                HeaderText = "Unit Price",
                DataPropertyName = "UnitPrice",
                ReadOnly = true,
                FillWeight = 90F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "₱#,##0.00",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            };

            var colSubtotal = new DataGridViewTextBoxColumn
            {
                Name = "colCartSubtotal",
                HeaderText = "Total",
                DataPropertyName = "Subtotal",
                ReadOnly = true,
                FillWeight = 95F,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "₱#,##0.00",
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
                }
            };

            dtgCart.Columns.AddRange(new DataGridViewColumn[]
            {
                colRemove, colQty, colUnit, colName, colSize, colPrice, colSubtotal
            });

            dtgCart.DataSource = _cart;
        }

        private void WireEvents()
        {
            btnPreviewLastReceipt.Click += (s, e) => PreviewReceipt();

            txtProductCode.TextChanged += (s, e) => FilterSuggestions();
            txtProductCode.KeyDown += TxtProductCode_KeyDown;

            lstProductSuggestions.DoubleClick += (s, e) => AddSelectedSuggestion();
            lstProductSuggestions.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    AddSelectedSuggestion();
                }
            };

            dtgCart.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dtgCart.Columns[e.ColumnIndex].Name == "colCartQty")
                {
                    dtgCart.CurrentCell = dtgCart.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    dtgCart.BeginEdit(true);
                }
            };
            dtgCart.CellContentClick += DtgCart_CellContentClick;
            dtgCart.CellBeginEdit += (s, e) => _isEditingQty = true;
            dtgCart.CellEndEdit += DtgCart_CellEndEdit;
            dtgCart.DataError += (s, e) =>
            {
                e.ThrowException = false;
                MessageBox.Show(this, "Please enter a valid numeric quantity (e.g., 1 or 0.5).", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            numDiscountPercent.ValueChanged += (s, e) => UpdateTotals();
            numPayment.ValueChanged += (s, e) => UpdateTotals();

            btnClearCart.Click += (s, e) =>
            {
                _cart.Clear();
                numDiscountPercent.Value = 0m;
                numPayment.Value = 0m;
                numQuantity.Value = 1m;
                UpdateTotals();
            };

            btnCompleteSale.Click += (s, e) => UiToolkit.Safe(CompleteSale);
        }

        private void RefreshProducts()
        {
            DataTable raw = AppServices.Products.Search(string.Empty);
            _activeProducts.Clear();

            if (raw == null)
            {
                _productTable = null;
                lstProductSuggestions.Visible = false;
                return;
            }

            DataTable activeOnly = raw.Clone();
            if (!activeOnly.Columns.Contains("StockStatus"))
                activeOnly.Columns.Add("StockStatus", typeof(string));

            foreach (DataRow row in raw.Rows)
            {
                if (HasColumn(row, "Status") &&
                    string.Equals(Convert.ToString(row["Status"]), "Inactive", StringComparison.OrdinalIgnoreCase))
                    continue;

                decimal stock = GetDecimal(row, "StockQuantity");
                decimal reorder = GetDecimal(row, "ReorderLevel");
                string status = stock <= 0m ? "Out of Stock" : (stock <= reorder ? "Low Stock" : "In Stock");
                row["StockStatus"] = status;
                activeOnly.ImportRow(row);

                int id = HasColumn(row, "Id") && row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0;
                _activeProducts.Add(new ProductLookupItem
                {
                    Id = id,
                    Name = HasColumn(row, "Name") ? Convert.ToString(row["Name"]) : "",
                    Size = HasColumn(row, "Size") ? Convert.ToString(row["Size"]) : "",
                    Unit = HasColumn(row, "Unit") ? Convert.ToString(row["Unit"]) : "",
                    Price = GetDecimal(row, "Price"),
                    StockQuantity = stock,
                    ReorderLevel = reorder,
                    StockStatus = status
                });
            }

            _productTable = activeOnly;
            FilterSuggestions();
        }

        private void FilterSuggestions()
        {
            string rawInput = txtProductCode.Text.Trim();
            if (string.IsNullOrWhiteSpace(rawInput))
            {
                lstProductSuggestions.DataSource = null;
                lstProductSuggestions.Visible = false;
                return;
            }

            string queryPart = rawInput;
            int starIdx = rawInput.IndexOf('*');
            if (starIdx >= 0 && starIdx + 1 < rawInput.Length)
            {
                queryPart = rawInput.Substring(starIdx + 1).Trim();
            }

            if (string.IsNullOrEmpty(queryPart))
            {
                lstProductSuggestions.DataSource = null;
                lstProductSuggestions.Visible = false;
                return;
            }

            var matches = _activeProducts
                .Where(p =>
                    p.Id.ToString().IndexOf(queryPart, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (!string.IsNullOrEmpty(p.Name) && p.Name.IndexOf(queryPart, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(p.Size) && p.Size.IndexOf(queryPart, StringComparison.OrdinalIgnoreCase) >= 0))
                .Take(12)
                .ToList();

            lstProductSuggestions.DataSource = null;
            lstProductSuggestions.DisplayMember = nameof(ProductLookupItem.DisplayText);
            lstProductSuggestions.DataSource = matches;
            lstProductSuggestions.Visible = matches.Count > 0;
        }

        private void TxtProductCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && lstProductSuggestions.Visible && lstProductSuggestions.Items.Count > 0)
            {
                e.SuppressKeyPress = true;
                lstProductSuggestions.Focus();
                lstProductSuggestions.SelectedIndex = 0;
                return;
            }

            if (e.KeyCode == Keys.Escape)
            {
                lstProductSuggestions.Visible = false;
                return;
            }

            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                string raw = txtProductCode.Text.Trim();
                if (string.IsNullOrEmpty(raw)) return;

                decimal qty = numQuantity.Value > 0m ? numQuantity.Value : 1m;
                string codeOrName = raw;

                int starIdx = raw.IndexOf('*');
                if (starIdx > 0)
                {
                    string qtyPart = raw.Substring(0, starIdx).Trim();
                    string itemPart = raw.Substring(starIdx + 1).Trim();
                    if (decimal.TryParse(qtyPart, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal parsedQty) && parsedQty > 0m)
                    {
                        qty = parsedQty;
                        codeOrName = itemPart;
                    }
                }

                ProductLookupItem target = null;
                if (int.TryParse(codeOrName, out int exactId))
                {
                    target = _activeProducts.FirstOrDefault(p => p.Id == exactId);
                }

                if (target == null && lstProductSuggestions.Visible && lstProductSuggestions.SelectedItem is ProductLookupItem selected)
                {
                    target = selected;
                }

                if (target == null)
                {
                    target = _activeProducts.FirstOrDefault(p =>
                        (!string.IsNullOrEmpty(p.Name) && p.Name.Equals(codeOrName, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(p.Name) && p.Name.IndexOf(codeOrName, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (!string.IsNullOrEmpty(p.Size) && p.Size.IndexOf(codeOrName, StringComparison.OrdinalIgnoreCase) >= 0));
                }

                if (target == null)
                {
                    MessageBox.Show(this, "No matching active product found.", "Product Lookup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                AddProductToCart(target, qty);
                txtProductCode.Clear();
                numQuantity.Value = 1m;
                lstProductSuggestions.Visible = false;
                txtProductCode.Focus();
            }
        }

        private void AddSelectedSuggestion()
        {
            if (lstProductSuggestions.SelectedItem is ProductLookupItem item)
            {
                decimal qty = numQuantity.Value > 0m ? numQuantity.Value : 1m;
                AddProductToCart(item, qty);
                txtProductCode.Clear();
                numQuantity.Value = 1m;
                lstProductSuggestions.Visible = false;
                txtProductCode.Focus();
            }
        }

        private void AddProductToCart(ProductLookupItem product, decimal qty)
        {
            if (product == null) return;

            if (qty <= 0m)
            {
                MessageBox.Show(this, "Quantity must be greater than 0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (product.StockQuantity <= 0m)
            {
                MessageBox.Show(this, $"\"{product.Name}\" is out of stock.", "Out of Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existing = _cart.FirstOrDefault(x => x.ProductId == product.Id);
            decimal requested = qty + (existing != null ? existing.Quantity : 0m);

            if (requested > product.StockQuantity)
            {
                MessageBox.Show(this, $"Not enough stock. Available: {product.StockQuantity:0.##} {product.Unit}.", "Stock Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (product.StockQuantity <= product.ReorderLevel)
            {
                MessageBox.Show(this, $"Low-stock warning: \"{product.Name}\" only has {product.StockQuantity:0.##} {product.Unit} remaining.", "Low Stock Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (existing != null)
            {
                existing.Quantity = requested;
                _cart.ResetBindings();
            }
            else
            {
                _cart.Add(new SaleRow
                {
                    ProductId = product.Id,
                    Quantity = qty,
                    Unit = product.Unit,
                    Name = product.Name,
                    Size = product.Size,
                    UnitPrice = product.Price
                });
            }

            UpdateTotals();
        }

        private void DtgCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dtgCart.Columns[e.ColumnIndex].Name == "colRemove")
            {
                if (e.RowIndex < _cart.Count)
                {
                    _cart.RemoveAt(e.RowIndex);
                    UpdateTotals();
                }
            }
        }

        private void DtgCart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            _isEditingQty = false;
            if (e.RowIndex < 0 || e.RowIndex >= _cart.Count) return;

            if (dtgCart.Columns[e.ColumnIndex].Name == "colCartQty")
            {
                SaleRow row = _cart[e.RowIndex];
                object rawVal = dtgCart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                if (!decimal.TryParse(Convert.ToString(rawVal), NumberStyles.Any, CultureInfo.CurrentCulture, out decimal newQty) || newQty <= 0m)
                {
                    MessageBox.Show(this, "Enter a valid quantity greater than 0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _cart.ResetBindings();
                    return;
                }

                ProductLookupItem prod = _activeProducts.FirstOrDefault(p => p.Id == row.ProductId);
                if (prod != null && newQty > prod.StockQuantity)
                {
                    MessageBox.Show(this, $"Requested quantity exceeds available stock ({prod.StockQuantity:0.##} {prod.Unit}).", "Stock Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _cart.ResetBindings();
                    return;
                }

                row.Quantity = newQty;
                _cart.ResetBindings();
                UpdateTotals();
            }
        }

        private decimal SubTotal => _cart.Sum(x => x.Subtotal);
        private decimal DiscountAmount => Math.Round(SubTotal * (numDiscountPercent.Value / 100m), 2, MidpointRounding.AwayFromZero);
        private decimal GrandTotal => Math.Max(0m, SubTotal - DiscountAmount);

        private void UpdateTotals()
        {
            decimal sub = SubTotal;
            decimal disc = DiscountAmount;
            decimal total = GrandTotal;
            decimal paid = numPayment.Value;
            decimal change = Math.Max(0m, paid - total);

            lblSubTotalValue.Text = $"₱{sub:N2}";
            lblDiscountAmount.Text = $"₱{disc:N2}";
            lblGrandTotalValue.Text = $"₱{total:N2}";
            lblChangeValue.Text = $"₱{change:N2}";

            int count = _cart.Count;
            lblCartCount.Text = count == 1 ? "1 item" : $"{count} items";
        }

        private void CompleteSale()
        {
            if (_isEditingQty)
            {
                dtgCart.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

            if (_cart.Count == 0)
            {
                MessageBox.Show(this, "Cart is empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductCode.Focus();
                return;
            }

            decimal total = GrandTotal;
            decimal paid = numPayment.Value;
            if (paid < total)
            {
                MessageBox.Show(this, "Insufficient payment.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numPayment.Focus();
                return;
            }

            var items = _cart.Select(x => new CartItem
            {
                ProductId = x.ProductId,
                Quantity = (int)Math.Ceiling(x.Quantity)
            }).ToList();

            TrySetDecimalQuantitiesOnCartItems(items);
            TryAttachCustomerAndCashierToSalesService(txtCustomer.Text.Trim(), GetCurrentUserId());

            _lastReceipt = AppServices.Sales.CompleteSale(items, paid);
            _lastCustomerName = txtCustomer.Text.Trim();

            _shiftSalesTotal += _lastReceipt != null ? _lastReceipt.Total : total;
            _shiftSalesCount += 1;
            lblShiftSales.Text = $"Today's Shift Sales: ₱{_shiftSalesTotal:N2} ({_shiftSalesCount} sales)";

            _cart.Clear();
            numDiscountPercent.Value = 0m;
            numPayment.Value = 0m;
            numQuantity.Value = 1m;
            txtCustomer.Clear();
            txtProductCode.Clear();
            lstProductSuggestions.Visible = false;
            UpdateTotals();
            RefreshProducts();

            MessageBox.Show(this, "Sale completed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            PreviewReceipt();
        }

        private void PreviewReceipt()
        {
            if (_lastReceipt == null)
            {
                MessageBox.Show(this, "No receipt available yet.", "Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string cashierName = GetCurrentCashierDisplayName();
            string customerName = _lastCustomerName;
            Receipt receiptToPrint = _lastReceipt;

            var print = new PrintDocument();
            print.PrintPage += (s, e) =>
            {
                var sb = new StringBuilder();
                sb.AppendLine("Cafe't Bahay  •  SALES RECEIPT");
                sb.AppendLine("Receipt No.: " + receiptToPrint.TransactionNumber);
                sb.AppendLine("Date & Time: " + receiptToPrint.SoldAtUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                sb.AppendLine("Cashier: " + cashierName);
                if (!string.IsNullOrWhiteSpace(customerName))
                    sb.AppendLine("Customer / Café: " + customerName);
                sb.AppendLine("--------------------------------------------------");
                foreach (var r in receiptToPrint.Lines)
                {
                    sb.AppendLine($"{r.ProductName}  x{r.Quantity:0.##} @ ₱{r.UnitPrice:N2} = ₱{r.Subtotal:N2}");
                }
                sb.AppendLine("--------------------------------------------------");
                sb.AppendLine("Total: ₱" + receiptToPrint.Total.ToString("N2"));
                sb.AppendLine("Payment: ₱" + receiptToPrint.Payment.ToString("N2"));
                sb.AppendLine("Change: ₱" + receiptToPrint.Change.ToString("N2"));
                sb.AppendLine("Thank you for your order!");

                using (var font = new Font("Consolas", 10F))
                {
                    e.Graphics.DrawString(sb.ToString(), font, Brushes.Black, new RectangleF(35, 35, e.MarginBounds.Width, e.MarginBounds.Height));
                }
            };

            using (var preview = new PrintPreviewDialog { Document = print, Width = 900, Height = 650 })
            {
                preview.ShowDialog(this);
            }
        }

        private void TrySetDecimalQuantitiesOnCartItems(List<CartItem> items)
        {
            for (int i = 0; i < items.Count && i < _cart.Count; i++)
            {
                PropertyInfo qtyProp = items[i].GetType().GetProperty("Quantity");
                if (qtyProp != null && qtyProp.CanWrite && qtyProp.PropertyType == typeof(decimal))
                {
                    qtyProp.SetValue(items[i], _cart[i].Quantity);
                }
            }
        }

        private static void TryAttachCustomerAndCashierToSalesService(string customerName, int cashierId)
        {
            try
            {
                PropertyInfo salesProp = typeof(AppServices).GetProperty("Sales");
                object salesSvc = salesProp?.GetValue(null);
                if (salesSvc == null) return;

                if (!string.IsNullOrWhiteSpace(customerName))
                {
                    PropertyInfo custProp = salesSvc.GetType().GetProperty("CustomerName") ?? salesSvc.GetType().GetProperty("NextCustomerName");
                    if (custProp != null && custProp.CanWrite && custProp.PropertyType == typeof(string))
                        custProp.SetValue(salesSvc, customerName);
                }

                if (cashierId > 0)
                {
                    PropertyInfo cashierProp = salesSvc.GetType().GetProperty("CashierId") ?? salesSvc.GetType().GetProperty("CurrentCashierId");
                    if (cashierProp != null && cashierProp.CanWrite && cashierProp.PropertyType == typeof(int))
                        cashierProp.SetValue(salesSvc, cashierId);
                }
            }
            catch
            {
                // Ignore if service does not expose optional setters
            }
        }

        private static int GetCurrentUserId()
        {
            try
            {
                PropertyInfo sessProp = typeof(AppServices).GetProperty("Session");
                object session = sessProp?.GetValue(null);
                if (session != null)
                {
                    foreach (string name in new[] { "UserId", "Id", "CurrentUserId" })
                    {
                        var prop = session.GetType().GetProperty(name);
                        if (prop != null)
                        {
                            object val = prop.GetValue(session);
                            if (val != null && int.TryParse(val.ToString(), out int id))
                                return id;
                        }
                    }
                }
            }
            catch
            {
                // Fallback
            }
            return 0;
        }

        private static string GetCurrentCashierDisplayName()
        {
            try
            {
                PropertyInfo sessProp = typeof(AppServices).GetProperty("Session");
                object session = sessProp?.GetValue(null);
                if (session != null)
                {
                    foreach (string name in new[] { "FullName", "Username", "UserName", "Name" })
                    {
                        var prop = session.GetType().GetProperty(name);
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
                // Fallback
            }
            return "Cashier";
        }

        private static bool HasColumn(DataRow row, string col) =>
            row != null && row.Table != null && row.Table.Columns.Contains(col);

        private static decimal GetDecimal(DataRow row, string col) =>
            HasColumn(row, col) && row[col] != DBNull.Value ? Convert.ToDecimal(row[col]) : 0m;
    }
}