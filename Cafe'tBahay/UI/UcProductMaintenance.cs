using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Model;

namespace UI
{
    public partial class UcProductMaintenance : UserControl
    {
        private DataTable _productTable;
        private DataTable _categoriesLookup;
        private DataTable _suppliersTable;

        public UcProductMaintenance()
        {
            InitializeComponent();
            ConfigureGrid();
            WireEvents();
            UiToolkit.Safe(LoadData);
        }

        private void ConfigureGrid()
        {
            dtgProducts.AutoGenerateColumns = false;
            dtgProducts.ReadOnly = true;
            dtgProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgProducts.MultiSelect = false;
        }

        private void WireEvents()
        {
            btnAddProduct.Click += (s, e) => UiToolkit.Safe(OpenAddProductForm);
            btnClearSearch.Click += (s, e) =>
            {
                txtSearch.Clear();
                ApplyFilter();
                dtgProducts.ClearSelection();
            };
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            dtgProducts.CellContentClick += DtgProducts_CellContentClick;
            dtgProducts.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) UiToolkit.Safe(() => OpenEditProductForm(e.RowIndex));
            };
        }

        private void LoadData()
        {
            _categoriesLookup = AppServices.Categories.Lookup();
            _suppliersTable = AppServices.Suppliers.GetAll();
            _productTable = AppServices.Products.GetAll();
            ApplyFilter();
        }

        private static string EscapeLikeValue(string value)
        {
            return value
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");
        }

        private void ApplyFilter()
        {
            if (_productTable == null) return;

            DataView view = _productTable.DefaultView;
            string keyword = EscapeLikeValue(txtSearch.Text.Trim());

            if (!string.IsNullOrEmpty(keyword))
            {
                var parts = new List<string>();
                if (_productTable.Columns.Contains("Name")) parts.Add($"[Name] LIKE '%{keyword}%'");
                if (_productTable.Columns.Contains("CategoryName")) parts.Add($"[CategoryName] LIKE '%{keyword}%'");
                if (_productTable.Columns.Contains("SupplierName")) parts.Add($"[SupplierName] LIKE '%{keyword}%'");
                if (_productTable.Columns.Contains("Size")) parts.Add($"[Size] LIKE '%{keyword}%'");
                if (_productTable.Columns.Contains("Unit")) parts.Add($"[Unit] LIKE '%{keyword}%'");
                if (_productTable.Columns.Contains("PackSize")) parts.Add($"[PackSize] LIKE '%{keyword}%'");
                if (_productTable.Columns.Contains("Status")) parts.Add($"[Status] LIKE '%{keyword}%'");

                view.RowFilter = parts.Count > 0 ? "(" + string.Join(" OR ", parts) + ")" : "";
            }
            else
            {
                view.RowFilter = "";
            }

            dtgProducts.DataSource = view;
            if (dtgProducts.Columns.Contains("RowVersion"))
                dtgProducts.Columns["RowVersion"].Visible = false;

            dtgProducts.ClearSelection();
        }

        private void DtgProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dtgProducts.Columns[e.ColumnIndex].Name == colEditAction.Name)
            {
                UiToolkit.Safe(() => OpenEditProductForm(e.RowIndex));
            }
        }

        private bool IsDuplicateNameAndSize(string candidateName, string candidateSize, int excludeId)
        {
            if (_productTable == null || !HasColumn(_productTable, "Name")) return false;

            string normName = (candidateName ?? string.Empty).Trim();
            string normSize = (candidateSize ?? string.Empty).Trim();

            foreach (DataRow existing in _productTable.Rows)
            {
                int existingId = existing["Id"] != DBNull.Value ? Convert.ToInt32(existing["Id"]) : 0;
                if (excludeId != 0 && existingId == excludeId) continue;

                string existingName = GetStr(existing, "Name").Trim();
                string existingSize = GetStr(existing, "Size").Trim();

                if (string.Equals(existingName, normName, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(existingSize, normSize, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private void OpenAddProductForm()
        {
            using (var form = new ProductForm(_categoriesLookup, _suppliersTable))
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.ResultProduct != null)
                {
                    if (IsDuplicateNameAndSize(form.ResultProduct.Name, form.SizeVariantValue, 0))
                    {
                        MessageBox.Show(this, "A product with this name and size/variant already exists.", "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    AppServices.Products.Add(form.ResultProduct);
                    LoadData();
                    UiToolkit.Info("Product added successfully.");
                }
            }
        }

        private void OpenEditProductForm(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dtgProducts.Rows.Count) return;
            if (!(dtgProducts.Rows[rowIndex].DataBoundItem is DataRowView rowView)) return;

            DataRow row = rowView.Row;
            int id = rowView["Id"] != DBNull.Value ? Convert.ToInt32(rowView["Id"]) : 0;
            if (id <= 0)
            {
                MessageBox.Show(this, "Select a valid product record.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var seed = new ProductForm.ProductSeed
            {
                Id = id,
                Name = GetStr(row, "Name"),
                CategoryId = HasColumn(row, "CategoryId") && row["CategoryId"] != DBNull.Value ? Convert.ToInt32(row["CategoryId"]) : 0,
                SupplierId = HasColumn(row, "SupplierId") && row["SupplierId"] != DBNull.Value ? Convert.ToInt32(row["SupplierId"]) : 0,
                Size = GetStr(row, "Size"),
                Unit = GetStr(row, "Unit"),
                PackSize = GetStr(row, "PackSize"),
                CostPrice = HasColumn(row, "CostPrice") && row["CostPrice"] != DBNull.Value ? Convert.ToDecimal(row["CostPrice"]) : 0m,
                Price = HasColumn(row, "Price") && row["Price"] != DBNull.Value ? Convert.ToDecimal(row["Price"]) : 0m,
                StockQuantity = HasColumn(row, "StockQuantity") && row["StockQuantity"] != DBNull.Value ? Convert.ToDecimal(row["StockQuantity"]) : 0m,
                ReorderLevel = HasColumn(row, "ReorderLevel") && row["ReorderLevel"] != DBNull.Value ? Convert.ToDecimal(row["ReorderLevel"]) : 0m,
                Status = HasColumn(row, "Status") && row["Status"] != DBNull.Value ? row["Status"].ToString() : "Active",
                RowVersion = HasColumn(row, "RowVersion") && row["RowVersion"] != DBNull.Value ? (byte[])row["RowVersion"] : null
            };

            using (var form = new ProductForm(_categoriesLookup, _suppliersTable, seed))
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.ResultProduct != null)
                {
                    if (IsDuplicateNameAndSize(form.ResultProduct.Name, form.SizeVariantValue, id))
                    {
                        MessageBox.Show(this, "A product with this name and size/variant already exists.", "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    form.ResultProduct.Id = id;
                    AppServices.Products.Update(form.ResultProduct);
                    LoadData();
                    UiToolkit.Info("Product updated successfully.");
                }
            }
        }

        private static bool HasColumn(DataRow row, string col) =>
            row != null && row.Table != null && row.Table.Columns.Contains(col);

        private static bool HasColumn(DataTable table, string col) =>
            table != null && table.Columns.Contains(col);

        private static string GetStr(DataRow row, string col) =>
            HasColumn(row, col) && row[col] != DBNull.Value ? row[col].ToString() : string.Empty;
    }
}