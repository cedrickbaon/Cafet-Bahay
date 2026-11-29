using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    public partial class UserForm : Form
    {
        private readonly Label _lblHeader;
        private readonly Label _lblSubHeader;

        private readonly Label _lblFullName;
        private readonly TextBox _txtFullName;

        private readonly Label _lblUsername;
        private readonly TextBox _txtUsername;

        private readonly Label _lblPassword;
        private readonly TextBox _txtPassword;

        private readonly Label _lblRole;
        private readonly ComboBox _cmbRole;

        private readonly Button _btnSave;
        private readonly Button _btnCancel;

        public UserFormResult ResultUser { get; private set; }
        public bool IsEditMode { get; }

        public UserForm(UserFormSeed existing = null)
        {
            IsEditMode = existing != null && existing.Id > 0;

            Text = IsEditMode ? "Edit User" : "Add User";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            ClientSize = new Size(460, 395);

            _lblHeader = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                Location = new Point(24, 18),
                Text = IsEditMode ? $"Edit User (#{existing.Id})" : "Add New User"
            };

            _lblSubHeader = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(25, 46),
                Text = IsEditMode
                    ? "Update staff name or role. Use Reset PW in the grid to change password."
                    : "Create a staff account and assign an Admin or Cashier role."
            };

            // FULL NAME *
            _lblFullName = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 82),
                Text = "FULL NAME *"
            };

            _txtFullName = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(24, 100),
                Size = new Size(412, 26),
                PlaceholderText = "e.g., Patricia Mendoza",
                TabIndex = 0,
                Text = existing?.FullName ?? string.Empty
            };

            // USERNAME *
            _lblUsername = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 138),
                Text = "USERNAME *"
            };

            _txtUsername = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(24, 156),
                Size = new Size(412, 26),
                PlaceholderText = "e.g., pmendoza",
                ReadOnly = IsEditMode,
                TabIndex = 1,
                Text = existing?.Username ?? string.Empty
            };

            // PASSWORD * (Add mode only)
            _lblPassword = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 194),
                Text = "PASSWORD *"
            };

            _txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(24, 212),
                Size = new Size(412, 26),
                UseSystemPasswordChar = true,
                Enabled = !IsEditMode,
                PlaceholderText = IsEditMode ? "Use Reset PW button in grid" : "Enter initial password",
                TabIndex = 2
            };

            // ROLE *
            _lblRole = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 250),
                Text = "ROLE *"
            };

            _cmbRole = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                FormattingEnabled = true,
                Location = new Point(24, 268),
                Size = new Size(412, 28),
                TabIndex = 3
            };
            _cmbRole.Items.AddRange(new object[] { "Admin", "Cashier" });

            string initialRole = !string.IsNullOrWhiteSpace(existing?.Role) ? existing.Role : "Cashier";
            int roleIdx = _cmbRole.FindStringExact(initialRole);
            _cmbRole.SelectedIndex = roleIdx >= 0 ? roleIdx : _cmbRole.Items.IndexOf("Cashier");

            // Buttons
            _btnSave = new Button
            {
                BackColor = Color.FromArgb(20, 28, 43),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(206, 336),
                Size = new Size(134, 36),
                TabIndex = 4,
                Text = IsEditMode ? "Update User" : "Save User",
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
                Location = new Point(348, 336),
                Size = new Size(88, 36),
                TabIndex = 5,
                Text = "Cancel",
                UseVisualStyleBackColor = false
            };
            _btnCancel.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);

            Controls.AddRange(new Control[]
            {
                _lblHeader, _lblSubHeader,
                _lblFullName, _txtFullName,
                _lblUsername, _txtUsername,
                _lblPassword, _txtPassword,
                _lblRole, _cmbRole,
                _btnSave, _btnCancel
            });

            AcceptButton = _btnSave;
            CancelButton = _btnCancel;

            _txtFullName.KeyDown += Field_EnterToNext;
            _txtUsername.KeyDown += Field_EnterToNext;
            _txtPassword.KeyDown += Field_EnterToNext;

            int id = IsEditMode ? existing.Id : 0;
            _btnSave.Click += (s, e) => Submit(id);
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
            string fullName = _txtFullName.Text.Trim();
            string username = _txtUsername.Text.Trim();
            string password = _txtPassword.Text;
            string role = Convert.ToString(_cmbRole.SelectedItem);

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show(this, "Please enter a Username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtUsername.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(role))
            {
                MessageBox.Show(this, "Please select a Role (Admin or Cashier).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _cmbRole.Focus();
                return;
            }

            if (!IsEditMode)
            {
                if (string.IsNullOrWhiteSpace(fullName))
                {
                    MessageBox.Show(this, "Please enter the Full Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txtFullName.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show(this, "Please enter an initial Password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txtPassword.Focus();
                    return;
                }
            }

            ResultUser = new UserFormResult
            {
                Id = id,
                FullName = fullName,
                Username = username,
                Password = password,
                Role = role
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        public class UserFormSeed
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public string Username { get; set; }
            public string Role { get; set; }
        }

        public class UserFormResult
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
            public string Role { get; set; }
        }
    }
}