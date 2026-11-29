using System;
using System.Reflection;
using System.Windows.Forms;
using Model;

namespace UI
{
    public partial class CategoryForm : Form
    {
        private const int MaxDbColumnLength = 20;

        public Category ResultCategory { get; private set; }
        public string SelectedStatus => cmbStatus.SelectedItem?.ToString() ?? "Active";
        public bool IsEditMode { get; }

        public CategoryForm(Category existing = null)
        {
            InitializeComponent();

            IsEditMode = existing != null && existing.Id > 0;

            txtName.MaxLength = MaxDbColumnLength;
            txtDescription.MaxLength = MaxDbColumnLength;
            txtNotes.MaxLength = MaxDbColumnLength;

            Text = IsEditMode ? "Edit Category" : "Add Category";
            lblHeader.Text = IsEditMode ? $"Edit Category (#{existing.Id})" : "Add New Category";
            btnSave.Text = IsEditMode ? "Update Category" : "Save Category";

            txtName.Text = existing?.Name ?? string.Empty;
            txtDescription.Text = existing?.Description ?? string.Empty;
            txtNotes.Text = existing?.Notes ?? string.Empty;

            string currentStatus = existing != null ? GetStringProperty(existing, "Status") : string.Empty;
            cmbStatus.SelectedItem = string.Equals(currentStatus, "Inactive", StringComparison.OrdinalIgnoreCase)
                ? "Inactive"
                : "Active";

            txtName.KeyDown += Field_EnterToNext;
            txtDescription.KeyDown += Field_EnterToNext;
            txtNotes.KeyDown += Field_EnterToNext;
            btnSave.Click += (s, e) => Submit(existing?.Id ?? 0);
        }

        private void Field_EnterToNext(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SelectNextControl((Control)sender, true, true, true, true);
            }
        }

        private void Submit(int id)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(this, "Please enter a Category Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            var category = new Category
            {
                Id = id,
                Name = name,
                Description = txtDescription.Text.Trim(),
                Notes = txtNotes.Text.Trim()
            };

            TrySetProperty(category, "Status", SelectedStatus);

            ResultCategory = category;
            DialogResult = DialogResult.OK;
            Close();
        }

        private static string GetStringProperty(object target, string propName)
        {
            if (target == null) return string.Empty;
            PropertyInfo prop = target.GetType().GetProperty(propName);
            if (prop != null && prop.CanRead)
            {
                object val = prop.GetValue(target);
                return val != null ? val.ToString() : string.Empty;
            }
            return string.Empty;
        }

        private static void TrySetProperty(object target, string propName, object value)
        {
            if (target == null) return;
            PropertyInfo prop = target.GetType().GetProperty(propName);
            if (prop != null && prop.CanWrite && prop.PropertyType.IsInstanceOfType(value))
            {
                prop.SetValue(target, value);
            }
        }
    }
}