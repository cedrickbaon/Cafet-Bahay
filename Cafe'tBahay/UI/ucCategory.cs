using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Model;

namespace UI
{
    public partial class ucCategory : UserControl
    {
        private List<Category> _allCategories = new List<Category>();

        public ucCategory()
        {
            InitializeComponent();
            ConfigureGrid();
            WireEvents();
            UiToolkit.Safe(RefreshList);
        }

        private void WireEvents()
        {
            btnAddCategory.Click += (s, e) => UiToolkit.Safe(OpenAddForm);
            btnClear.Click += (s, e) =>
            {
                txtSearch.Clear();
                ApplyFilter();
                dgvCategories.ClearSelection();
            };
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            dgvCategories.CellContentClick += DgvCategories_CellContentClick;
            dgvCategories.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) UiToolkit.Safe(() => OpenEditForm(e.RowIndex));
            };
        }

        private void ConfigureGrid()
        {
            dgvCategories.AutoGenerateColumns = false;
            dgvCategories.ReadOnly = true;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.MultiSelect = false;
        }

        private void RefreshList()
        {
            DataTable dt = AppServices.Categories.GetAll();
            _allCategories = MapDataTableToCategories(dt);
            ApplyFilter();
        }

        private static string GetColumnValue(DataRow row, params string[] candidates)
        {
            foreach (string col in candidates)
            {
                if (row.Table.Columns.Contains(col) && row[col] != DBNull.Value)
                {
                    return row[col].ToString();
                }
            }
            return string.Empty;
        }

        private static string NormalizeStatus(string status)
        {
            return string.Equals(status?.Trim(), "Inactive", StringComparison.OrdinalIgnoreCase)
                ? "Inactive"
                : "Active";
        }

        private List<Category> MapDataTableToCategories(DataTable dt)
        {
            var list = new List<Category>();
            if (dt == null) return list;

            foreach (DataRow row in dt.Rows)
            {
                string rawId = GetColumnValue(row, "CategoryID", "CategoryId", "Id", "ID");
                if (string.IsNullOrWhiteSpace(rawId) && dt.Columns.Count > 0 && row[0] != DBNull.Value)
                {
                    rawId = row[0].ToString();
                }

                int.TryParse(rawId, out int id);

                string name = GetColumnValue(row, "CategoryName", "Category Name", "Name");
                string description = GetColumnValue(row, "Description", "CategoryDescription");
                string notes = GetColumnValue(row, "Notes/Remarks(Optional)", "Notes", "Remarks", "NotesRemarks");
                string status = NormalizeStatus(GetColumnValue(row, "Status", "CategoryStatus"));

                list.Add(new Category
                {
                    Id = id,
                    Name = name,
                    Description = description,
                    Notes = notes,
                    Status = status
                });
            }

            return list;
        }

        private void ApplyFilter()
        {
            string keyword = txtSearch.Text.Trim();
            List<Category> filtered;

            if (string.IsNullOrWhiteSpace(keyword))
            {
                filtered = _allCategories;
            }
            else
            {
                filtered = _allCategories
                    .Where(c =>
                        (!string.IsNullOrEmpty(c.Name) && c.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (!string.IsNullOrEmpty(c.Description) && c.Description.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (!string.IsNullOrEmpty(c.Notes) && c.Notes.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (!string.IsNullOrEmpty(c.Status) && c.Status.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0))
                    .ToList();
            }

            dgvCategories.DataSource = null;
            dgvCategories.DataSource = filtered;
            dgvCategories.ClearSelection();
        }

        private void DgvCategories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvCategories.Columns["colEditAction"].Index)
            {
                UiToolkit.Safe(() => OpenEditForm(e.RowIndex));
            }
        }

        private void OpenAddForm()
        {
            using (var form = new CategoryForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.ResultCategory != null)
                {
                    AppServices.Categories.Add(form.ResultCategory);
                    RefreshList();
                    MessageBox.Show(this, "Category added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void OpenEditForm(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvCategories.Rows.Count) return;

            if (dgvCategories.Rows[rowIndex].DataBoundItem is Category selected)
            {
                if (selected.Id <= 0)
                {
                    MessageBox.Show(this, "Selected category does not have a valid ID.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var copy = new Category
                {
                    Id = selected.Id,
                    Name = selected.Name,
                    Description = selected.Description,
                    Notes = selected.Notes,
                    Status = NormalizeStatus(selected.Status)
                };

                using (var form = new CategoryForm(copy))
                {
                    if (form.ShowDialog(this) == DialogResult.OK && form.ResultCategory != null)
                    {
                        form.ResultCategory.Id = selected.Id;
                        AppServices.Categories.Update(form.ResultCategory);
                        RefreshList();
                        MessageBox.Show(this, "Category updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
    }
}