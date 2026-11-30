using System;
using System.Drawing;
using System.Windows.Forms;
using Model;

namespace UI
{
    public partial class SupplierForm : Form
    {
        private readonly Label _lblHeader;
        private readonly Label _lblSubHeader;

        private readonly Label _lblName;
        private readonly TextBox _txtName;

        private readonly Label _lblProductSupplied;
        private readonly TextBox _txtProductSupplied;

        private readonly Label _lblContactPerson;
        private readonly TextBox _txtContactPerson;

        private readonly Label _lblPhone;
        private readonly TextBox _txtPhone;

        private readonly Label _lblEmail;
        private readonly TextBox _txtEmail;

        private readonly Label _lblAddress;
        private readonly TextBox _txtAddress;

        private readonly Label _lblStatus;
        private readonly ComboBox _cmbStatus;

        private readonly Label _lblNotes;
        private readonly TextBox _txtNotes;

        private readonly Button _btnSave;
        private readonly Button _btnCancel;

        public Supplier ResultSupplier { get; private set; }
        public bool IsEditMode { get; }

        public SupplierForm(Supplier existing = null)
        {
            InitializeComponent();

            IsEditMode = existing != null && existing.Id > 0;

            Text = IsEditMode ? "Edit Supplier" : "Add Supplier";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            ClientSize = new Size(540, IsEditMode ? 520 : 465);

            _lblHeader = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                Location = new Point(24, 18),
                Text = IsEditMode ? $"Edit Supplier (#{existing.Id})" : "Add New Supplier"
            };

            _lblSubHeader = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(25, 46),
                Text = IsEditMode
                    ? "Update wholesale supplier details and status."
                    : "Enter wholesale supplier details to add to the database."
            };

            // Row 1: Supplier Name & Product Supplied
            _lblName = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 82),
                Text = "SUPPLIER NAME *"
            };

            _txtName = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(24, 100),
                MaxLength = 150,
                Size = new Size(236, 26),
                TabIndex = 0,
                Text = existing?.Name ?? string.Empty
            };

            _lblProductSupplied = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(278, 82),
                Text = "PRODUCT SUPPLIED"
            };

            _txtProductSupplied = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(278, 100),
                MaxLength = 200,
                Size = new Size(238, 26),
                TabIndex = 1,
                Text = existing?.ProductsSupplied ?? string.Empty
            };

            // Row 2: Contact Person & Phone
            _lblContactPerson = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 138),
                Text = "CONTACT PERSON *"
            };

            _txtContactPerson = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(24, 156),
                MaxLength = 150,
                Size = new Size(236, 26),
                TabIndex = 2,
                Text = existing?.ContactPerson ?? string.Empty
            };

            _lblPhone = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(278, 138),
                Text = "PHONE *"
            };

            _txtPhone = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(278, 156),
                MaxLength = 30,
                Size = new Size(238, 26),
                TabIndex = 3,
                Text = existing?.ContactNumber ?? string.Empty
            };

            // Row 3: Email & Address
            _lblEmail = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 194),
                Text = "EMAIL *"
            };

            _txtEmail = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(24, 212),
                MaxLength = 254,
                Size = new Size(236, 26),
                TabIndex = 4,
                Text = existing?.Email ?? string.Empty
            };

            _lblAddress = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(278, 194),
                Text = "ADDRESS *"
            };

            _txtAddress = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(278, 212),
                MaxLength = 500,
                Size = new Size(238, 26),
                TabIndex = 5,
                Text = existing?.Address ?? string.Empty
            };

            // Status (only in Edit mode)
            _lblStatus = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, 250),
                Text = "STATUS *",
                Visible = IsEditMode
            };

            _cmbStatus = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(24, 268),
                Size = new Size(236, 28),
                TabIndex = 6,
                Visible = IsEditMode
            };
            _cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });

            string initialStatus = !string.IsNullOrWhiteSpace(existing?.Status) &&
                                   string.Equals(existing.Status.Trim(), "Inactive", StringComparison.OrdinalIgnoreCase)
                ? "Inactive"
                : "Active";
            _cmbStatus.SelectedItem = initialStatus;

            // Notes / Remarks
            int notesLabelY = IsEditMode ? 306 : 250;
            int notesBoxY = IsEditMode ? 324 : 268;
            int buttonsY = IsEditMode ? 458 : 405;

            _lblNotes = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(24, notesLabelY),
                Text = "NOTES / REMARKS (OPTIONAL)"
            };

            _txtNotes = new TextBox
            {
                Font = new Font("Segoe UI", 9.5F),
                Location = new Point(24, notesBoxY),
                MaxLength = 1000,
                Size = new Size(492, 66),
                Multiline = true,
                TabIndex = 7,
                Text = existing?.Notes ?? string.Empty
            };

            _btnSave = new Button
            {
                BackColor = Color.FromArgb(20, 28, 43),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(282, buttonsY),
                Size = new Size(134, 36),
                TabIndex = 8,
                Text = IsEditMode ? "Update Supplier" : "Save Supplier",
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
                Location = new Point(424, buttonsY),
                Size = new Size(92, 36),
                TabIndex = 9,
                Text = "Cancel",
                UseVisualStyleBackColor = false
            };
            _btnCancel.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);

            Controls.AddRange(new Control[]
            {
                _lblHeader, _lblSubHeader,
                _lblName, _txtName,
                _lblProductSupplied, _txtProductSupplied,
                _lblContactPerson, _txtContactPerson,
                _lblPhone, _txtPhone,
                _lblEmail, _txtEmail,
                _lblAddress, _txtAddress,
                _lblStatus, _cmbStatus,
                _lblNotes, _txtNotes,
                _btnSave, _btnCancel
            });

            AcceptButton = _btnSave;
            CancelButton = _btnCancel;

            _txtName.KeyDown += SingleLine_EnterToNext;
            _txtProductSupplied.KeyDown += SingleLine_EnterToNext;
            _txtContactPerson.KeyDown += SingleLine_EnterToNext;
            _txtPhone.KeyDown += SingleLine_EnterToNext;
            _txtEmail.KeyDown += SingleLine_EnterToNext;
            _txtAddress.KeyDown += SingleLine_EnterToNext;

            int id = IsEditMode ? existing.Id : 0;
            _btnSave.Click += (s, e) => Submit(id);
        }

        private void SingleLine_EnterToNext(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SelectNextControl((Control)sender, true, true, true, true);
            }
        }

        private void Submit(int id)
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text))
            {
                MessageBox.Show(this, "Please enter the Supplier Name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtContactPerson.Text))
            {
                MessageBox.Show(this, "Please enter the Contact Person.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtContactPerson.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtPhone.Text))
            {
                MessageBox.Show(this, "Please enter the Phone Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtPhone.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtEmail.Text))
            {
                MessageBox.Show(this, "Please enter the Email Address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtEmail.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(_txtAddress.Text))
            {
                MessageBox.Show(this, "Please enter the Address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtAddress.Focus();
                return;
            }

            string statusToSave = IsEditMode
                ? (_cmbStatus.SelectedItem?.ToString() ?? "Active")
                : "Active";

            ResultSupplier = new Supplier
            {
                Id = id,
                Name = _txtName.Text.Trim(),
                ProductsSupplied = _txtProductSupplied.Text.Trim(),
                ContactPerson = _txtContactPerson.Text.Trim(),
                ContactNumber = _txtPhone.Text.Trim(),
                Email = _txtEmail.Text.Trim(),
                Address = _txtAddress.Text.Trim(),
                Status = statusToSave,
                Notes = _txtNotes.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}