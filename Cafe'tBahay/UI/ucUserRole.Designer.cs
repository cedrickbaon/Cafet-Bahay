using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class ucUserRole
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            pnlMainCard = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            txtSearch = new TextBox();
            cmbRoleFilter = new ComboBox();
            cmbStatusFilter = new ComboBox();
            btnClearFilter = new Button();
            btnAddUser = new Button();
            dtgUsers = new DataGridView();
            colUserId = new DataGridViewTextBoxColumn();
            colFullName = new DataGridViewTextBoxColumn();
            colUsername = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colEditAction = new DataGridViewButtonColumn();
            colResetPwAction = new DataGridViewButtonColumn();
            colDeactivateAction = new DataGridViewButtonColumn();

            pnlMainCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgUsers).BeginInit();
            SuspendLayout();

            // 
            // pnlMainCard
            // 
            pnlMainCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMainCard.BackColor = Color.White;
            pnlMainCard.Controls.Add(dtgUsers);
            pnlMainCard.Controls.Add(btnAddUser);
            pnlMainCard.Controls.Add(btnClearFilter);
            pnlMainCard.Controls.Add(cmbStatusFilter);
            pnlMainCard.Controls.Add(cmbRoleFilter);
            pnlMainCard.Controls.Add(txtSearch);
            pnlMainCard.Controls.Add(lblSubtitle);
            pnlMainCard.Controls.Add(lblTitle);
            pnlMainCard.Location = new Point(24, 20);
            pnlMainCard.Name = "pnlMainCard";
            pnlMainCard.Size = new Size(1352, 760);
            pnlMainCard.TabIndex = 0;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(20, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "User Role Management";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(22, 50);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Add staff accounts, change roles between Admin and Cashier, reset passwords, or deactivate users";

            // 
            // Search, Filters & Add Button (Top Right)
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.Location = new Point(660, 22);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search name or username...";
            txtSearch.Size = new Size(210, 24);
            txtSearch.TabIndex = 0;

            cmbRoleFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoleFilter.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cmbRoleFilter.FormattingEnabled = true;
            cmbRoleFilter.Items.AddRange(new object[] { "All Roles", "Admin", "Cashier" });
            cmbRoleFilter.Location = new Point(878, 22);
            cmbRoleFilter.Name = "cmbRoleFilter";
            cmbRoleFilter.Size = new Size(105, 23);
            cmbRoleFilter.TabIndex = 1;

            cmbStatusFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Items.AddRange(new object[] { "All Status", "Active", "Inactive" });
            cmbStatusFilter.Location = new Point(991, 22);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(108, 23);
            cmbStatusFilter.TabIndex = 2;

            btnClearFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearFilter.BackColor = Color.White;
            btnClearFilter.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnClearFilter.FlatStyle = FlatStyle.Flat;
            btnClearFilter.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnClearFilter.ForeColor = Color.FromArgb(31, 41, 55);
            btnClearFilter.Location = new Point(1107, 20);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(86, 28);
            btnClearFilter.TabIndex = 3;
            btnClearFilter.Text = "Clear";
            btnClearFilter.UseVisualStyleBackColor = false;

            btnAddUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddUser.BackColor = Color.FromArgb(20, 28, 43);
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(1201, 20);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(131, 28);
            btnAddUser.TabIndex = 4;
            btnAddUser.Text = "+ Add User";
            btnAddUser.UseVisualStyleBackColor = false;

            // 
            // dtgUsers
            // 
            dtgUsers.AllowUserToAddRows = false;
            dtgUsers.AllowUserToDeleteRows = false;
            dtgUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtgUsers.AutoGenerateColumns = false;
            dtgUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgUsers.Columns.AddRange(new DataGridViewColumn[]
            {
                colUserId,
                colFullName,
                colUsername,
                colRole,
                colStatus,
                colEditAction,
                colResetPwAction,
                colDeactivateAction
            });
            dtgUsers.Location = new Point(20, 86);
            dtgUsers.MultiSelect = false;
            dtgUsers.Name = "dtgUsers";
            dtgUsers.ReadOnly = true;
            dtgUsers.RowHeadersVisible = false;
            dtgUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgUsers.Size = new Size(1310, 654);
            dtgUsers.TabIndex = 5;

            colUserId.DataPropertyName = "Id";
            colUserId.FillWeight = 60F;
            colUserId.HeaderText = "ID";
            colUserId.Name = "colUserId";
            colUserId.ReadOnly = true;

            colFullName.DataPropertyName = "FullName";
            colFullName.FillWeight = 195F;
            colFullName.HeaderText = "Full Name";
            colFullName.Name = "colFullName";
            colFullName.ReadOnly = true;

            colUsername.DataPropertyName = "Username";
            colUsername.FillWeight = 175F;
            colUsername.HeaderText = "Username";
            colUsername.Name = "colUsername";
            colUsername.ReadOnly = true;

            colRole.DataPropertyName = "Role";
            colRole.FillWeight = 115F;
            colRole.HeaderText = "Role";
            colRole.Name = "colRole";
            colRole.ReadOnly = true;

            colStatus.DataPropertyName = "Status";
            colStatus.FillWeight = 110F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;

            colEditAction.FillWeight = 75F;
            colEditAction.HeaderText = "Edit";
            colEditAction.Name = "colEditAction";
            colEditAction.ReadOnly = true;
            colEditAction.Text = "Edit";
            colEditAction.UseColumnTextForButtonValue = true;

            colResetPwAction.FillWeight = 95F;
            colResetPwAction.HeaderText = "Reset PW";
            colResetPwAction.Name = "colResetPwAction";
            colResetPwAction.ReadOnly = true;
            colResetPwAction.Text = "Reset PW";
            colResetPwAction.UseColumnTextForButtonValue = true;

            colDeactivateAction.FillWeight = 105F;
            colDeactivateAction.HeaderText = "Status Action";
            colDeactivateAction.Name = "colDeactivateAction";
            colDeactivateAction.ReadOnly = true;
            colDeactivateAction.Text = "Deactivate";
            colDeactivateAction.UseColumnTextForButtonValue = false;

            // 
            // ucUserRole
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(pnlMainCard);
            Name = "ucUserRole";
            Size = new Size(1400, 800);

            pnlMainCard.ResumeLayout(false);
            pnlMainCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgUsers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMainCard;
        private Label lblTitle;
        private Label lblSubtitle;
        private TextBox txtSearch;
        private ComboBox cmbRoleFilter;
        private ComboBox cmbStatusFilter;
        private Button btnClearFilter;
        private Button btnAddUser;
        private DataGridView dtgUsers;
        private DataGridViewTextBoxColumn colUserId;
        private DataGridViewTextBoxColumn colFullName;
        private DataGridViewTextBoxColumn colUsername;
        private DataGridViewTextBoxColumn colRole;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewButtonColumn colEditAction;
        private DataGridViewButtonColumn colResetPwAction;
        private DataGridViewButtonColumn colDeactivateAction;
    }
}