using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;
using Model;

namespace UI
{
    public partial class ProductForm : Form
    {
        private readonly Label _lblHeader;
        private readonly Label _lblSubHeader;

        private readonly Label _lblName;
        private readonly TextBox _txtName;

        private readonly Label _lblCategory;
        private readonly ComboBox _cmbCategory;

        private readonly Label _lblSupplier;
        private readonly ComboBox _cmbSupplier;

        private readonly Label _lblSize;
        private readonly TextBox _txtSize;

        private readonly Label _lblUnit;
        private readonly ComboBox _cmbUnit;

        private readonly Label _lblPackSize;
        private readonly TextBox _txtPackSize;

        private readonly Label _lblPrice;
        private readonly NumericUpDown _numPrice;

        private readonly Label _lblStock;
        private readonly NumericUpDown _numStock;

        private readonly Label _lblReorder;
        private readonly NumericUpDown _numReorder;

        private readonly Label _lblStatus;
        private readonly ComboBox _cmbStatus;

        private readonly Button _btnSave;
        private readonly Button _btnCancel;

        private readonly int _productId;
        private readonly byte[] _rowVersion;

        public Product ResultProduct { get; private set; }
        public string SizeVariantValue => _txtSize.Text.Trim();
        public string UnitOfMeasureValue => _cmbUnit.SelectedItem?.ToString() ?? string.Empty;
        public string PackSizeValue => _txtPackSize.Text.Trim();
        public decimal ReorderLevelValue => _numReorder.Value;
        public bool IsEditMode { get; }

        public ProductForm(DataTable categoriesLookup, DataTable suppliersTable, ProductSeed existing = null)
        {
            IsEditMode = existing != null && existing.Id > 0;
            _productId = IsEditMode ? existing.Id : 0;
            _rowVersion = existing?.RowVersion;

            Text = IsEditMode ? "Edit Product" : "Add Product";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            ClientSize = new Size(580, 520);

            _lblHeader = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                Location = new Point(24, 18),
                Text = IsEditMode ? $"Edit Product (#{_productId})" : "Add New Product"
            };

            _lblSubHeader = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(25, 46),
                Text = "Each size/variant is its own row. Decimals supported for kg/L stock."
            };

            // Row 1: Product Name & Category
            _lblName = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 80),
                Text = "PRODUCT NAME *"
            };

            _txtName = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(24, 98),
                Size = new Size(256, 26),
                TabIndex = 0,
                Text = existing?.Name ?? string.Empty
            };

            _lblCategory = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(296, 80),
                Text = "CATEGORY *"
            };

            _cmbCategory = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                FormattingEnabled = true,
                Location = new Point(296, 98),
                Size = new Size(260, 28),
                TabIndex = 1
            };
            UiToolkit.BindCombo(_cmbCategory, categoriesLookup);

            // Row 2: Supplier & Size / Variant
            _lblSupplier = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 136),
                Text = "SUPPLIER *"
            };

            _cmbSupplier = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                FormattingEnabled = true,
                Location = new Point(24, 154),
                Size = new Size(256, 28),
                TabIndex = 2
            };
            if (suppliersTable != null)
            {
                _cmbSupplier.DataSource = suppliersTable.Copy();
                _cmbSupplier.DisplayMember = suppliersTable.Columns.Contains("SupplierName")
                    ? "SupplierName"
                    : (suppliersTable.Columns.Count > 1 ? suppliersTable.Columns[1].ColumnName : "Name");
                _cmbSupplier.ValueMember = suppliersTable.Columns.Contains("Id")
                    ? "Id"
                    : (suppliersTable.Columns.Contains("SupplierID") ? "SupplierID" : suppliersTable.Columns[0].ColumnName);
            }

            _lblSize = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(296, 136),
                Text = "SIZE / VARIANT *"
            };

            _txtSize = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(296, 154),
                Size = new Size(260, 26),
                TabIndex = 3,
                Text = existing?.Size ?? string.Empty
            };

            // Row 3: Unit of Measure & Pack Size
            _lblUnit = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 192),
                Text = "UNIT OF MEASURE *"
            };

            _cmbUnit = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                FormattingEnabled = true,
                Location = new Point(24, 210),
                Size = new Size(256, 28),
                TabIndex = 4
            };
            _cmbUnit.Items.AddRange(new object[] { "pcs", "pack", "box", "bag", "sack", "kg", "L" });

            _lblPackSize = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(296, 192),
                Text = "PACK SIZE (OPTIONAL)"
            };

            _txtPackSize = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(296, 210),
                Size = new Size(260, 26),
                TabIndex = 5,
                Text = existing?.PackSize ?? string.Empty
            };

            // Row 4: Price Per Unit & Stock
            _lblPrice = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 248),
                Text = "PRICE PER UNIT (₱) *"
            };

            _numPrice = new NumericUpDown
            {
                DecimalPlaces = 2,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(24, 266),
                Maximum = new decimal(new int[] { -1530494977, 23283064, 0, 0 }),
                Size = new Size(256, 26),
                TabIndex = 6,
                Value = existing != null ? Clamp(_numPriceSafeMin(), decimal.MaxValue, existing.Price) : 0m
            };

            _lblStock = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(296, 248),
                Text = IsEditMode ? "STOCK QUANTITY *" : "INITIAL STOCK *"
            };

            _numStock = new NumericUpDown
            {
                DecimalPlaces = 2,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(296, 266),
                Maximum = new decimal(new int[] { 100000000, 0, 0, 0 }),
                Size = new Size(260, 26),
                TabIndex = 7,
                Value = existing != null ? Clamp(0m, 100000000m, existing.StockQuantity) : 0m
            };

            // Row 5: Reorder Level & Status
            _lblReorder = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 304),
                Text = "REORDER LEVEL *"
            };

            _numReorder = new NumericUpDown
            {
                DecimalPlaces = 2,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(24, 322),
                Maximum = new decimal(new int[] { 100000000, 0, 0, 0 }),
                Size = new Size(256, 26),
                TabIndex = 8,
                Value = existing != null ? Clamp(0m, 100000000m, existing.ReorderLevel) : 0m
            };

            _lblStatus = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(296, 304),
                Text = "STATUS *"
            };

            _cmbStatus = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                FormattingEnabled = true,
                Location = new Point(296, 322),
                Size = new Size(260, 28),
                TabIndex = 9
            };
            _cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });

            // Buttons
            _btnSave = new Button
            {
                BackColor = Color.FromArgb(20, 28, 43),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(314, 456),
                Size = new Size(142, 36),
                TabIndex = 10,
                Text = IsEditMode ? "Update Product" : "Save Product",
                UseVisualStyleBackColor = false
            };
            _btnSave.FlatAppearance.BorderSize = 0;

            _btnCancel = new Button
            {
                BackColor = Color.White,
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 41, 55),
                Location = new Point(464, 456),
                Size = new Size(92, 36),
                TabIndex = 11,
                Text = "Cancel",
                UseVisualStyleBackColor = false
            };
            _btnCancel.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);

            Controls.AddRange(new Control[]
            {
                _lblHeader, _lblSubHeader,
                _lblName, _txtName,
                _lblCategory, _cmbCategory,
                _lblSupplier, _cmbSupplier,
                _lblSize, _txtSize,
                _lblUnit, _cmbUnit,
                _lblPackSize, _txtPackSize,
                _lblPrice, _numPrice,
                _lblStock, _numStock,
                _lblReorder, _numReorder,
                _lblStatus, _cmbStatus,
                _btnSave, _btnCancel
            });

            AcceptButton = _btnSave;
            CancelButton = _btnCancel;

            _txtName.KeyDown += EnterToNext;
            _txtSize.KeyDown += EnterToNext;
            _txtPackSize.KeyDown += EnterToNext;
            _numPrice.KeyDown += EnterToNext;
            _numStock.KeyDown += EnterToNext;
            _numReorder.KeyDown += EnterToNext;

            _btnSave.Click += (s, e) => Submit();

            Shown += (s, e) => ApplyExistingSelections(existing);
        }

        private static decimal _numPriceSafeMin() => 0m;

        private static decimal Clamp(decimal min, decimal max, decimal val) =>
            Math.Min(max, Math.Max(min, val));

        private void ApplyExistingSelections(ProductSeed existing)
        {
            if (existing != null)
            {
                if (existing.CategoryId > 0 && _cmbCategory.Items.Count > 0)
                    _cmbCategory.SelectedValue = existing.CategoryId;

                if (existing.SupplierId > 0 && _cmbSupplier.Items.Count > 0)
                    _cmbSupplier.SelectedValue = existing.SupplierId;

                if (!string.IsNullOrWhiteSpace(existing.Unit))
                {
                    int idx = _cmbUnit.FindStringExact(existing.Unit);
                    if (idx >= 0) _cmbUnit.SelectedIndex = idx;
                }

                string status = string.Equals(existing.Status, "Inactive", StringComparison.OrdinalIgnoreCase)
                    ? "Inactive"
                    : "Active";
                _cmbStatus.SelectedItem = status;
            }
            else
            {
                if (_cmbCategory.Items.Count > 0) _cmbCategory.SelectedIndex = -1;
                if (_cmbSupplier.Items.Count > 0) _cmbSupplier.SelectedIndex = -1;
                if (_cmbUnit.Items.Count > 0) _cmbUnit.SelectedIndex = -1;
                _cmbStatus.SelectedItem = "Active";
            }
        }

        private void EnterToNext(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SelectNextControl((Control)sender, true, true, true, true);
            }
        }

        private void Submit()
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show(this, "Please enter the Product Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtName.Focus();
                return;
            }
            if (!UiToolkit.SelectedId(_cmbCategory).HasValue)
            {
                MessageBox.Show(this, "Please select a Category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _cmbCategory.Focus();
                return;
            }
            if (!UiToolkit.SelectedId(_cmbSupplier).HasValue)
            {
                MessageBox.Show(this, "Please select a Supplier.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _cmbSupplier.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtSize.Text))
            {
                MessageBox.Show(this, "Please enter the Size / Variant.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtSize.Focus();
                return;
            }
            if (_cmbUnit.SelectedItem == null)
            {
                MessageBox.Show(this, "Please select a Unit of Measure.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _cmbUnit.Focus();
                return;
            }
            if (_numPrice.Value <= 0m)
            {
                MessageBox.Show(this, "Price per unit must be greater than 0.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _numPrice.Focus();
                return;
            }

            var prod = new Product
            {
                Id = _productId,
                Name = _txtName.Text.Trim(),
                CategoryId = UiToolkit.SelectedId(_cmbCategory).Value,
                SupplierId = UiToolkit.SelectedId(_cmbSupplier).Value,
                Price = _numPrice.Value,
                StockQuantity = (int)Math.Round(_numStock.Value, MidpointRounding.AwayFromZero),
                Status = _cmbStatus.SelectedItem?.ToString() ?? "Active",
                RowVersion = _rowVersion
            };

            // Preserve optional/decimal properties on Model.Product if present in your model class
            TrySetOptionalProductProperties(prod, _txtSize.Text.Trim(), _cmbUnit.SelectedItem.ToString(), _txtPackSize.Text.Trim(), _numStock.Value, _numReorder.Value);

            ResultProduct = prod;
            DialogResult = DialogResult.OK;
            Close();
        }

        private static void TrySetOptionalProductProperties(Product prod, string size, string unit, string packSize, decimal stockDec, decimal reorderDec)
        {
            if (prod == null) return;
            Type t = prod.GetType();

            SetIfExists(t, prod, "Size", size);
            SetIfExists(t, prod, "Unit", unit);
            SetIfExists(t, prod, "PackSize", packSize);
            SetIfExists(t, prod, "ReorderLevel", reorderDec);

            PropertyInfo stockProp = t.GetProperty("StockQuantity");
            if (stockProp != null && stockProp.CanWrite && stockProp.PropertyType == typeof(decimal))
            {
                stockProp.SetValue(prod, stockDec);
            }
        }

        private static void SetIfExists(Type t, object target, string propName, object value)
        {
            PropertyInfo p = t.GetProperty(propName);
            if (p != null && p.CanWrite)
            {
                if (p.PropertyType == typeof(int) && value is decimal dVal)
                    p.SetValue(target, (int)Math.Round(dVal, MidpointRounding.AwayFromZero));
                else if (p.PropertyType.IsInstanceOfType(value))
                    p.SetValue(target, value);
            }
        }

        public class ProductSeed
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int CategoryId { get; set; }
            public int SupplierId { get; set; }
            public string Size { get; set; }
            public string Unit { get; set; }
            public string PackSize { get; set; }
            public decimal Price { get; set; }
            public decimal StockQuantity { get; set; }
            public decimal ReorderLevel { get; set; }
            public string Status { get; set; }
            public byte[] RowVersion { get; set; }
        }
    }
}
