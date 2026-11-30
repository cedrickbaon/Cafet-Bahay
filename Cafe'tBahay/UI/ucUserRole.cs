using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    public partial class ucUserRole : UserControl
    {
        private DataTable _usersTable;
        private static readonly HashSet<string> ReservedRoleUsernames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Admin",
            "Cashier"
        };

        public ucUserRole()
        {
            InitializeComponent();
            ConfigureGrid();
            WireEvents();

            if (cmbRoleFilter.Items.Count > 0) cmbRoleFilter.SelectedIndex = 0;
            if (cmbStatusFilter.Items.Count > 0) cmbStatusFilter.SelectedIndex = 0;

            UiToolkit.Safe(LoadUsers);
        }

        private void ConfigureGrid()
        {
            dtgUsers.AutoGenerateColumns = false;
            dtgUsers.ReadOnly = true;
            dtgUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgUsers.MultiSelect = false;

            DataGridViewColumn deactivateCol = GetGridColumn("colDeactivateAction");
            if (deactivateCol is DataGridViewButtonColumn btnCol)
                btnCol.UseColumnTextForButtonValue = false;

            BindColumnIfExists("FullName", "colFullName", "colName", "Full Name", "Name");
            BindColumnIfExists("Username", "colUsername", "Username");
            BindColumnIfExists("Role", "colRole", "Role");
            BindColumnIfExists("Status", "colStatus", "Status");
        }

        private void BindColumnIfExists(string dataPropertyName, params string[] candidates)
        {
            if (_usersTable != null && !_usersTable.Columns.Contains(dataPropertyName))
                return;

            foreach (DataGridViewColumn col in dtgUsers.Columns)
            {
                foreach (string candidate in candidates)
                {
                    if (string.Equals(col.Name, candidate, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(col.HeaderText, candidate, StringComparison.OrdinalIgnoreCase))
                    {
                        col.DataPropertyName = dataPropertyName;
                        return;
                    }
                }
            }
        }

        private DataGridViewColumn GetGridColumn(string colName)
        {
            return (!string.IsNullOrWhiteSpace(colName) && dtgUsers.Columns.Contains(colName))
                ? dtgUsers.Columns[colName]
                : null;
        }

        private void WireEvents()
        {
            btnAddUser.Click += (s, e) => UiToolkit.Safe(OpenAddUserForm);
            btnClearFilter.Click += (s, e) =>
            {
                txtSearch.Clear();
                if (cmbRoleFilter.Items.Count > 0) cmbRoleFilter.SelectedIndex = 0;
                if (cmbStatusFilter.Items.Count > 0) cmbStatusFilter.SelectedIndex = 0;
                ApplyFilter();
                dtgUsers.ClearSelection();
            };
            txtSearch.TextChanged += (s, e) => ApplyFilter();
            cmbRoleFilter.SelectedIndexChanged += (s, e) => ApplyFilter();
            cmbStatusFilter.SelectedIndexChanged += (s, e) => ApplyFilter();
            dtgUsers.CellContentClick += DtgUsers_CellContentClick;
            dtgUsers.CellFormatting += DtgUsers_CellFormatting;
            dtgUsers.DataBindingComplete += (s, e) => RefreshActionButtonTexts();
            dtgUsers.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) OpenEditUserForm(e.RowIndex);
            };
        }

        private void LoadUsers()
        {
            DataTable dt = AppServices.Users.GetAll();
            if (dt == null)
            {
                _usersTable = null;
                dtgUsers.DataSource = null;
                return;
            }

            NormalizeStatusColumn(dt);
            EnsureFullNameColumn(dt);
            _usersTable = dt;

            BindColumnIfExists("FullName", "colFullName", "colName", "Full Name", "Name");
            BindColumnIfExists("Username", "colUsername", "Username");
            BindColumnIfExists("Role", "colRole", "Role");
            BindColumnIfExists("Status", "colStatus", "Status");

            ApplyFilter();
        }

        private static void EnsureFullNameColumn(DataTable dt)
        {
            if (dt == null) return;

            if (!dt.Columns.Contains("FullName"))
            {
                dt.Columns.Add("FullName", typeof(string));
            }

            foreach (DataRow row in dt.Rows)
            {
                string existingFullName = GetStr(row, "FullName").Trim();
                string altName = HasColumn(row, "Name") ? GetStr(row, "Name").Trim() : string.Empty;
                string username = GetStr(row, "Username").Trim();

                if (!string.IsNullOrWhiteSpace(existingFullName) &&
                    !string.Equals(existingFullName, username, StringComparison.OrdinalIgnoreCase))
                {
                    row["FullName"] = existingFullName;
                }
                else if (!string.IsNullOrWhiteSpace(altName) &&
                         !string.Equals(altName, username, StringComparison.OrdinalIgnoreCase))
                {
                    row["FullName"] = altName;
                }
                else
                {
                    row["FullName"] = string.IsNullOrWhiteSpace(existingFullName) ? "—" : existingFullName;
                }
            }
        }

        private static void NormalizeStatusColumn(DataTable dt)
        {
            if (!dt.Columns.Contains("Status"))
            {
                dt.Columns.Add("Status", typeof(string));
            }
            else if (dt.Columns["Status"].DataType != typeof(string))
            {
                DataColumn textCol = dt.Columns.Add("_StatusText", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    row[textCol] = InterpretStatus(row, "Status");
                }
                int ordinal = dt.Columns["Status"].Ordinal;
                dt.Columns.Remove("Status");
                textCol.ColumnName = "Status";
                textCol.SetOrdinal(ordinal);
                return;
            }

            foreach (DataRow row in dt.Rows)
            {
                row["Status"] = InterpretStatus(row, "Status");
            }
        }

        private static string InterpretStatus(DataRow row, string primaryStatusCol)
        {
            if (row == null || row.Table == null) return "Active";

            if (row.Table.Columns.Contains("IsActive") && row["IsActive"] != DBNull.Value)
            {
                bool active = ParseBool(row["IsActive"]);
                return active ? "Active" : "Inactive";
            }

            if (row.Table.Columns.Contains("Active") && row["Active"] != DBNull.Value)
            {
                bool active = ParseBool(row["Active"]);
                return active ? "Active" : "Inactive";
            }

            foreach (string colName in new[] { primaryStatusCol, "AccountStatus", "UserStatus" })
            {
                if (!string.IsNullOrEmpty(colName) && row.Table.Columns.Contains(colName) && row[colName] != DBNull.Value)
                {
                    string raw = row[colName].ToString().Trim();
                    if (string.Equals(raw, "Inactive", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(raw, "Disabled", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(raw, "Deactivated", StringComparison.OrdinalIgnoreCase) ||
                        raw == "0" ||
                        string.Equals(raw, "False", StringComparison.OrdinalIgnoreCase))
                    {
                        return "Inactive";
                    }

                    if (string.Equals(raw, "Active", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(raw, "Enabled", StringComparison.OrdinalIgnoreCase) ||
                        raw == "1" ||
                        string.Equals(raw, "True", StringComparison.OrdinalIgnoreCase))
                    {
                        return "Active";
                    }
                }
            }

            return "Active";
        }

        private static bool ParseBool(object val)
        {
            if (val is bool b) return b;
            if (val is byte by) return by != 0;
            if (val is short s) return s != 0;
            if (val is int i) return i != 0;
            if (val is long l) return l != 0;
            if (val is decimal d) return d != 0m;
            string str = val.ToString().Trim();
            if (bool.TryParse(str, out bool parsedBool)) return parsedBool;
            if (int.TryParse(str, out int parsedInt)) return parsedInt != 0;
            return true;
        }

        private void ApplyFilter()
        {
            if (_usersTable == null) return;

            DataView view = _usersTable.DefaultView;
            var filters = new List<string>();

            string keyword = txtSearch.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(keyword))
            {
                var searchParts = new List<string>();
                if (_usersTable.Columns.Contains("FullName")) searchParts.Add($"[FullName] LIKE '%{keyword}%'");
                if (_usersTable.Columns.Contains("Name")) searchParts.Add($"[Name] LIKE '%{keyword}%'");
                if (_usersTable.Columns.Contains("Username")) searchParts.Add($"[Username] LIKE '%{keyword}%'");
                if (searchParts.Count > 0)
                    filters.Add("(" + string.Join(" OR ", searchParts) + ")");
            }

            string roleFilter = Convert.ToString(cmbRoleFilter.SelectedItem);
            if (!string.IsNullOrEmpty(roleFilter) &&
                !string.Equals(roleFilter, "All Roles", StringComparison.OrdinalIgnoreCase) &&
                _usersTable.Columns.Contains("Role"))
            {
                filters.Add($"[Role] = '{roleFilter.Replace("'", "''")}'");
            }

            string statusFilter = Convert.ToString(cmbStatusFilter.SelectedItem);
            if (!string.IsNullOrEmpty(statusFilter) &&
                !string.Equals(statusFilter, "All Status", StringComparison.OrdinalIgnoreCase) &&
                _usersTable.Columns.Contains("Status"))
            {
                filters.Add($"[Status] = '{statusFilter.Replace("'", "''")}'");
            }

            view.RowFilter = filters.Count > 0 ? string.Join(" AND ", filters) : string.Empty;
            dtgUsers.DataSource = view;
            RefreshActionButtonTexts();
            dtgUsers.ClearSelection();
        }

        private void RefreshActionButtonTexts()
        {
            DataGridViewColumn deactivateCol = GetGridColumn("colDeactivateAction");
            if (deactivateCol == null) return;
            int colIdx = deactivateCol.Index;

            foreach (DataGridViewRow gridRow in dtgUsers.Rows)
            {
                if (gridRow.DataBoundItem is DataRowView rowView)
                {
                    bool isInactive = IsRowInactive(rowView.Row);
                    gridRow.Cells[colIdx].Value = isInactive ? "Activate" : "Deactivate";
                }
            }
        }

        private static bool IsRowInactive(DataRow row)
        {
            string status = GetStr(row, "Status");
            return string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsUsernameTakenOrRoleName(string username, int? excludeUserId = null)
        {
            string candidate = (username ?? string.Empty).Trim();
            if (ReservedRoleUsernames.Contains(candidate))
                return true;

            if (_usersTable != null && HasColumn(_usersTable, "Username"))
            {
                foreach (DataRow row in _usersTable.Rows)
                {
                    if (excludeUserId.HasValue && HasColumn(row, "Id") && row["Id"] != DBNull.Value &&
                        Convert.ToInt32(row["Id"]) == excludeUserId.Value)
                    {
                        continue;
                    }

                    string existingUsername = GetStr(row, "Username").Trim();
                    if (string.Equals(existingUsername, candidate, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }

            return false;
        }

        private void OpenAddUserForm()
        {
            using (var form = new UserForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.ResultUser != null)
                {
                    var u = form.ResultUser;
                    string cleanUsername = (u.Username ?? string.Empty).Trim();

                    if (ReservedRoleUsernames.Contains(cleanUsername))
                    {
                        MessageBox.Show(
                            this,
                            "Username cannot be the same as a role name (Admin or Cashier). Please pick a different username.",
                            "Invalid Username",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    if (IsUsernameTakenOrRoleName(cleanUsername))
                    {
                        MessageBox.Show(
                            this,
                            $"The username \"{cleanUsername}\" is already in use. Please pick a different username.",
                            "Duplicate Username",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    AppServices.Users.Create(cleanUsername, u.Password, u.Role);
                    TryUpdateFullNameByUsername(cleanUsername, u.FullName);
                    LoadUsers();
                    UiToolkit.Info("Account created.");
                }
            }
        }

        private void OpenEditUserForm(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dtgUsers.Rows.Count) return;
            if (!(dtgUsers.Rows[rowIndex].DataBoundItem is DataRowView rowView)) return;

            DataRow row = rowView.Row;
            int id = HasColumn(row, "Id") && row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0;
            if (id <= 0)
            {
                MessageBox.Show(this, "Select a valid user record.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var seed = new UserForm.UserFormSeed
            {
                Id = id,
                FullName = HasColumn(row, "FullName") ? GetStr(row, "FullName") : GetStr(row, "Name"),
                Username = GetStr(row, "Username"),
                Role = GetStr(row, "Role")
            };

            using (var form = new UserForm(seed))
            {
                if (form.ShowDialog(this) == DialogResult.OK && form.ResultUser != null)
                {
                    UiToolkit.Safe(() =>
                    {
                        AppServices.Users.ChangeRole(id, form.ResultUser.Role);
                        TryUpdateFullName(id, form.ResultUser.FullName);
                        LoadUsers();
                        UiToolkit.Info("User updated.");
                    });
                }
            }
        }

        private void DtgUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            DataGridViewColumn deactivateCol = GetGridColumn("colDeactivateAction");
            if (deactivateCol == null || dtgUsers.Columns[e.ColumnIndex].Name != deactivateCol.Name) return;

            if (dtgUsers.Rows[e.RowIndex].DataBoundItem is DataRowView rowView)
            {
                bool isInactive = IsRowInactive(rowView.Row);
                e.Value = isInactive ? "Activate" : "Deactivate";
                e.FormattingApplied = true;
            }
        }

        private void DtgUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (!(dtgUsers.Rows[e.RowIndex].DataBoundItem is DataRowView rowView)) return;

            DataRow row = rowView.Row;
            int id = HasColumn(row, "Id") && row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0;
            string username = GetStr(row, "Username");
            string colName = dtgUsers.Columns[e.ColumnIndex].Name;

            if (string.Equals(colName, "colEditAction", StringComparison.OrdinalIgnoreCase))
            {
                OpenEditUserForm(e.RowIndex);
            }
            else if (string.Equals(colName, "colResetPwAction", StringComparison.OrdinalIgnoreCase))
            {
                if (id <= 0) return;
                string newPw = PromptNewPassword(username);
                if (string.IsNullOrWhiteSpace(newPw)) return;

                UiToolkit.Safe(() =>
                {
                    AppServices.Users.ResetPasswordAndUnlock(id, newPw);
                    LoadUsers();
                    UiToolkit.Info("Password reset and account unlocked.");
                });
            }
            else if (string.Equals(colName, "colDeactivateAction", StringComparison.OrdinalIgnoreCase))
            {
                if (id <= 0) return;
                bool isInactive = IsRowInactive(row);
                string actionWord = isInactive ? "Activate" : "Deactivate";

                if (MessageBox.Show(this, $"{actionWord} account \"{username}\"?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                UiToolkit.Safe(() =>
                {
                    if (isInactive)
                        AppServices.Users.Activate(id);
                    else
                        AppServices.Users.Deactivate(id);

                    LoadUsers();
                    UiToolkit.Info(isInactive ? "Account activated." : "Account deactivated.");
                });
            }
        }

        private string PromptNewPassword(string username)
        {
            using (var dlg = new Form())
            {
                dlg.Text = $"Reset Password — {username}";
                dlg.Size = new Size(360, 175);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;

                var lbl = new Label { Text = "New Password:", Location = new Point(18, 20), AutoSize = true };
                var txt = new TextBox { Location = new Point(18, 44), Width = 305, UseSystemPasswordChar = true };
                var btnOk = new Button { Text = "Reset", Location = new Point(135, 86), Width = 90, Height = 30, DialogResult = DialogResult.OK };
                var btnCancel = new Button { Text = "Cancel", Location = new Point(233, 86), Width = 90, Height = 30, DialogResult = DialogResult.Cancel };

                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;
                dlg.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCancel });

                return dlg.ShowDialog(this) == DialogResult.OK ? txt.Text : null;
            }
        }

        private static void TryUpdateFullName(int id, string fullName)
        {
            if (id <= 0) return;
            AppServices.Users.UpdateFullName(id, string.IsNullOrWhiteSpace(fullName) ? null : fullName.Trim());
        }

        private void TryUpdateFullNameByUsername(string username, string fullName)
        {
            if (_usersTable == null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(fullName)) return;
            DataTable fresh = AppServices.Users.GetAll();
            if (fresh == null || !HasColumn(fresh, "Id") || !HasColumn(fresh, "Username")) return;

            foreach (DataRow r in fresh.Rows)
            {
                if (string.Equals(GetStr(r, "Username"), username, StringComparison.OrdinalIgnoreCase) &&
                    r["Id"] != DBNull.Value && int.TryParse(r["Id"].ToString(), out int newId) && newId > 0)
                {
                    TryUpdateFullName(newId, fullName);
                    break;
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