using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace UI
{
    public partial class ucProductSearch : UserControl
    {
        private DataTable _searchTable;
        private bool _isLoadingFilters = false;

        public ucProductSearch()
        {
            InitializeComponent();
            ConfigureGrid();
            WireEvents();
            UiToolkit.Safe(LoadFiltersAndSearch);
        }

        private void ConfigureGrid()
        {
            dtgSearchResults.AutoGenerateColumns = false;
            dtgSearchResults.ReadOnly = true;
            dtgSearchResults.AllowUserToAddRows = false;
            dtgSearchResults.AllowUserToDeleteRows = false;
            dtgSearchResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgSearchResults.MultiSelect = false;

            dtgSearchResults.Columns.Clear();

            colProductName = new DataGridViewTextBoxColumn
            {
                Name = "colProductName",
                HeaderText = "Product Name",
                DataPropertyName = "Name",
                FillWeight = 22
            };

            colCategory = new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Category",
                DataPropertyName = "Category",
                FillWeight = 15
            };

            colSupplier = new DataGridViewTextBoxColumn
            {
                Name = "colSupplier",
                HeaderText = "Supplier",
                DataPropertyName = "SupplierName",
                FillWeight = 16
            };

            colSize = new DataGridViewTextBoxColumn
            {
                Name = "colSize",
                HeaderText = "Size",
                DataPropertyName = "Size",
                FillWeight = 10
            };

            colUnit = new DataGridViewTextBoxColumn
            {
                Name = "colUnit",
                HeaderText = "Unit",
                DataPropertyName = "Unit",
                FillWeight = 9
            };

            colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Price",
                DataPropertyName = "Price",
                FillWeight = 10,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            };

            colCurrentStock = new DataGridViewTextBoxColumn
            {
                Name = "colCurrentStock",
                HeaderText = "Current Stock",
                DataPropertyName = "StockQuantity",
                FillWeight = 9,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            };

            colStockStatus = new DataGridViewTextBoxColumn
            {
                Name = "colStockStatus",
                HeaderText = "Stock Status",
                DataPropertyName = "StockStatus",
                FillWeight = 9
            };

            dtgSearchResults.Columns.AddRange(
                colProductName,
                colCategory,
                colSupplier,
                colSize,
                colUnit,
                colPrice,
                colCurrentStock,
                colStockStatus);
        }

        private void WireEvents()
        {
            txtSearchKeyword.TextChanged += (s, e) =>
            {
                if (!_isLoadingFilters) UiToolkit.Safe(ApplySearch);
            };
            cmbCategoryFilter.SelectedIndexChanged += (s, e) =>
            {
                if (!_isLoadingFilters) UiToolkit.Safe(ApplySearch);
            };
            cmbSupplierFilter.SelectedIndexChanged += (s, e) =>
            {
                if (!_isLoadingFilters) ApplyLocalFilters();
            };
            btnReset.Click += (s, e) => ResetFilters();
        }

        private void LoadFiltersAndSearch()
        {
            _isLoadingFilters = true;
            try
            {
                try
                {
                    UiToolkit.BindCombo(cmbCategoryFilter, AppServices.Categories.Lookup(), true);
                }
                catch
                {
                    cmbCategoryFilter.DataSource = null;
                    cmbCategoryFilter.Items.Clear();
                    cmbCategoryFilter.Items.Add("All Categories");
                    cmbCategoryFilter.SelectedIndex = 0;
                }

                bool suppliersLoadedFromService = false;
                try
                {
                    DataTable suppliers = AppServices.Suppliers.GetAll().Copy();
                    DataRow allRow = suppliers.NewRow();
                    if (suppliers.Columns.Contains("Id")) allRow["Id"] = 0;
                    if (suppliers.Columns.Contains("SupplierName")) allRow["SupplierName"] = "All Suppliers";
                    suppliers.Rows.InsertAt(allRow, 0);

                    cmbSupplierFilter.DataSource = suppliers;
                    cmbSupplierFilter.DisplayMember = suppliers.Columns.Contains("SupplierName") ? "SupplierName" : suppliers.Columns[1].ColumnName;
                    cmbSupplierFilter.ValueMember = suppliers.Columns.Contains("Id") ? "Id" : suppliers.Columns[0].ColumnName;
                    cmbSupplierFilter.SelectedIndex = 0;
                    suppliersLoadedFromService = true;
                }
                catch
                {
                    // Fallback below when Suppliers.GetAll() is restricted to Admin
                }

                ApplySearch();

                if (!suppliersLoadedFromService)
                {
                    PopulateSupplierFilterFromProducts();
                }
            }
            finally
            {
                _isLoadingFilters = false;
            }
        }

        private void PopulateSupplierFilterFromProducts()
        {
            var fallbackSuppliers = new DataTable();
            fallbackSuppliers.Columns.Add("Id", typeof(int));
            fallbackSuppliers.Columns.Add("SupplierName", typeof(string));
            fallbackSuppliers.Rows.Add(0, "All Suppliers");

            if (_searchTable != null && _searchTable.Columns.Contains("SupplierId") && _searchTable.Columns.Contains("SupplierName"))
            {
                var seenIds = new HashSet<int>();
                foreach (DataRow row in _searchTable.Rows)
                {
                    if (row["SupplierId"] == DBNull.Value) continue;
                    int supId = Convert.ToInt32(row["SupplierId"]);
                    if (supId > 0 && seenIds.Add(supId))
                    {
                        string supName = Convert.ToString(row["SupplierName"]);
                        if (!string.IsNullOrWhiteSpace(supName))
                            fallbackSuppliers.Rows.Add(supId, supName);
                    }
                }
            }

            cmbSupplierFilter.DataSource = fallbackSuppliers;
            cmbSupplierFilter.DisplayMember = "SupplierName";
            cmbSupplierFilter.ValueMember = "Id";
            cmbSupplierFilter.SelectedIndex = 0;
        }

        private void ResetFilters()
        {
            _isLoadingFilters = true;
            try
            {
                txtSearchKeyword.Clear();
                if (cmbCategoryFilter.Items.Count > 0) cmbCategoryFilter.SelectedIndex = 0;
                if (cmbSupplierFilter.Items.Count > 0) cmbSupplierFilter.SelectedIndex = 0;
            }
            finally
            {
                _isLoadingFilters = false;
            }

            UiToolkit.Safe(ApplySearch);
        }

        private void ApplySearch()
        {
            int? categoryId = UiToolkit.SelectedId(cmbCategoryFilter);
            if (categoryId == 0) categoryId = null;

            _searchTable = AppServices.Products.Search(txtSearchKeyword.Text.Trim(), categoryId);
            ApplyLocalFilters();
        }

        private void ApplyLocalFilters()
        {
            if (_searchTable == null)
            {
                dtgSearchResults.DataSource = null;
                lblItemCount.Text = "No records found";
                return;
            }

            DataView view = _searchTable.DefaultView;
            var filters = new List<string>();

            if (_searchTable.Columns.Contains("Status"))
            {
                filters.Add("([Status] IS NULL OR [Status] <> 'Inactive')");
            }

            int? supplierId = UiToolkit.SelectedId(cmbSupplierFilter);
            if (supplierId.HasValue && supplierId.Value > 0 && _searchTable.Columns.Contains("SupplierId"))
            {
                filters.Add($"[SupplierId] = {supplierId.Value}");
            }

            string keyword = txtSearchKeyword.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(keyword))
            {
                var keywordParts = new List<string>();
                if (_searchTable.Columns.Contains("Name")) keywordParts.Add($"[Name] LIKE '%{keyword}%'");
                if (_searchTable.Columns.Contains("Size")) keywordParts.Add($"[Size] LIKE '%{keyword}%'");
                if (keywordParts.Count > 0)
                    filters.Add("(" + string.Join(" OR ", keywordParts) + ")");
            }

            view.RowFilter = filters.Count > 0 ? string.Join(" AND ", filters) : "";
            dtgSearchResults.DataSource = view;

            if (dtgSearchResults.Columns.Contains("RowVersion"))
                dtgSearchResults.Columns["RowVersion"].Visible = false;

            dtgSearchResults.ClearSelection();

            int count = view.Count;
            lblItemCount.Text = count == 0 ? "No records found" : $"{count} product(s)";
        }
    }
}