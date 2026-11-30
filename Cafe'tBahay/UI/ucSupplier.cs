using System;
using System.Data;
using System.Windows.Forms;
using Model;

namespace UI
{
    public partial class ucSupplier : UserControl
    {
        private DataTable _supplierTable;

        public ucSupplier()
        {
            InitializeComponent();
            ConfigureGrid();
            WireEvents();
            UiToolkit.Safe(LoadSuppliers);
        }

        private void ConfigureGrid()
        {
            dtgSupplierItems.AutoGenerateColumns = false;
            dtgSupplierItems.ReadOnly = true;
            dtgSupplierItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgSupplierItems.MultiSelect = false;
        }

        private void WireEvents()
        {
            btnAddSupplier.Click += (s, e) => UiToolkit.Safe(OpenAddSupplierForm);
            btnClearSearch.Click += (s, e) =>
            {
                txtSearch.Clear();
                ApplyFilter();
                dtgSupplierItems.ClearSelection();
            };
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            chkShowArchived.CheckedChanged += (s, e) => ApplyFilter();
            dtgSupplierItems.CellContentClick += DtgSupplierItems_CellContentClick;
            dtgSupplierItems.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) UiToolkit.Safe(() => OpenEditSupplierForm(e.RowIndex));
            };
        }

        private void LoadSuppliers()
        {
            _supplierTable = AppServices.Suppliers.GetAll();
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
            if (_supplierTable == null) return;

            DataView view = _supplierTable.DefaultView;
            string keyword = EscapeLikeValue(txtSearch.Text.Trim());

            string statusFilter = chkShowArchived.Checked
                ? ""
                : "([Status] IS NULL OR [Status] <> 'Inactive')";

            string searchFilter = "";
            if (!string.IsNullOrEmpty(keyword))
            {
                searchFilter = $"([SupplierName] LIKE '%{keyword}%' OR " +
                               $"[ProductsSupplied] LIKE '%{keyword}%' OR " +
                               $"[ContactPerson] LIKE '%{keyword}%' OR " +
                               $"[ContactNumber] LIKE '%{keyword}%' OR " +
                               $"[Email] LIKE '%{keyword}%' OR " +
                               $"[Address] LIKE '%{keyword}%' OR " +
                               $"[Notes] LIKE '%{keyword}%')";
            }

            if (!string.IsNullOrEmpty(statusFilter) && !string.IsNullOrEmpty(searchFilter))
                view.RowFilter = $"{statusFilter} AND {searchFilter}";
            else if (!string.IsNullOrEmpty(statusFilter))
                view.RowFilter = statusFilter;
            else
                view.RowFilter = searchFilter;

            dtgSupplierItems.DataSource = view;
            dtgSupplierItems.ClearSelection();
        }

        private static string GetColumnValue(DataRowView rowView, params string[] candidates)
        {
            if (rowView?.Row?.Table == null) return string.Empty;

            foreach (string col in candidates)
            {
                if (rowView.Row.Table.Columns.Contains(col) && rowView[col] != DBNull.Value)
                    return rowView[col].ToString();
            }

            return string.Empty;
        }

        private static int GetIdValue(DataRowView rowView)
        {
            if (rowView?.Row?.Table == null) return 0;

            foreach (string col in new[] { "Id", "SupplierID", "SupplierId", "ID" })
            {
                if (rowView.Row.Table.Columns.Contains(col) && rowView[col] != DBNull.Value &&
                    int.TryParse(rowView[col].ToString(), out int id))
                {
                    return id;
                }
            }

            return 0;
        }

        private void DtgSupplierItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dtgSupplierItems.Columns[e.ColumnIndex].Name == colEditAction.Name)
            {
                UiToolkit.Safe(() => OpenEditSupplierForm(e.RowIndex));
            }
        }

        private void OpenAddSupplierForm()
        {
            using (var form = new SupplierForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.ResultSupplier != null)
                {
                    AppServices.Suppliers.Add(form.ResultSupplier);
                    LoadSuppliers();
                    MessageBox.Show(this, "New supplier added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void OpenEditSupplierForm(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dtgSupplierItems.Rows.Count) return;

            if (dtgSupplierItems.Rows[rowIndex].DataBoundItem is DataRowView rowView)
            {
                int id = GetIdValue(rowView);
                if (id <= 0)
                {
                    MessageBox.Show(this, "Select a valid supplier record.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string rawStatus = GetColumnValue(rowView, "Status");
                string status = string.Equals(rawStatus.Trim(), "Inactive", StringComparison.OrdinalIgnoreCase)
                    ? "Inactive"
                    : "Active";

                var existing = new Supplier
                {
                    Id = id,
                    Name = GetColumnValue(rowView, "SupplierName", "Name"),
                    ProductsSupplied = GetColumnValue(rowView, "ProductsSupplied", "ProductSupplied"),
                    ContactPerson = GetColumnValue(rowView, "ContactPerson"),
                    ContactNumber = GetColumnValue(rowView, "ContactNumber", "Phone"),
                    Email = GetColumnValue(rowView, "Email", "EmailAddress"),
                    Address = GetColumnValue(rowView, "Address"),
                    Status = status,
                    Notes = GetColumnValue(rowView, "Notes", "Notes/Remarks(Optional)")
                };

                using (var form = new SupplierForm(existing))
                {
                    if (form.ShowDialog(this) == DialogResult.OK && form.ResultSupplier != null)
                    {
                        form.ResultSupplier.Id = id;
                        AppServices.Suppliers.Update(form.ResultSupplier);
                        LoadSuppliers();
                        MessageBox.Show(this, "Supplier updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
    }
}