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
            dtgUsers = new DataGridView();
            colUserId = new DataGridViewTextBoxColumn();
            colFullName = new DataGridViewTextBoxColumn();
            colUsername = new DataGridViewTextBoxColumn();
            colRole = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colEditAction = new DataGridViewButtonColumn();
            colResetPwAction = new DataGridViewButtonColumn();
            colDeactivateAction = new DataGridViewButtonColumn();
            btnAddUser = new Button();
            btnClearFilter = new Button();
            cmbStatusFilter = new ComboBox();
            cmbRoleFilter = new ComboBox();
            txtSearch = new TextBox();
            lblSubtitle = new Label();
            lblTitle = new Label();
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
            pnlMainCard.Location = new Point(24, 23);
            pnlMainCard.Name = "pnlMainCard";
            pnlMainCard.Size = new Size(1352, 861);
            pnlMainCard.TabIndex = 0;
            // 
            // dtgUsers
            // 
            dtgUsers.AllowUserToAddRows = false;
            dtgUsers.AllowUserToDeleteRows = false;
            dtgUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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
            dtgUsers.Location = new Point(20, 97);
            dtgUsers.MultiSelect = false;
            dtgUsers.Name = "dtgUsers";
            dtgUsers.ReadOnly = true;
            dtgUsers.RowHeadersVisible = false;
            dtgUsers.RowHeadersWidth = 45;
            dtgUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgUsers.Size = new Size(1310, 741);
            dtgUsers.TabIndex = 5;
            // 
            // colUserId
            // 
            colUserId.DataPropertyName = "Id";
            colUserId.HeaderText = "ID";
            colUserId.MinimumWidth = 6;
            colUserId.Name = "colUserId";
            colUserId.ReadOnly = true;
            colUserId.Visible = false;
            // 
            // colFullName
            // 
            colFullName.DataPropertyName = "FullName";
            colFullName.FillWeight = 160F;
            colFullName.HeaderText = "Full Name";
            colFullName.MinimumWidth = 6;
            colFullName.Name = "colFullName";
            colFullName.ReadOnly = true;
            // 
            // colUsername
            // 
            colUsername.DataPropertyName = "Username";
            colUsername.FillWeight = 135F;
            colUsername.HeaderText = "Username";
            colUsername.MinimumWidth = 6;
            colUsername.Name = "colUsername";
            colUsername.ReadOnly = true;
            // 
            // colRole
            // 
            colRole.DataPropertyName = "Role";
            colRole.FillWeight = 105F;
            colRole.HeaderText = "Role";
            colRole.MinimumWidth = 6;
            colRole.Name = "colRole";
            colRole.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "Status";
            colStatus.FillWeight = 110F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colEditAction
            // 
            colEditAction.FillWeight = 75F;
            colEditAction.HeaderText = "Edit";
            colEditAction.MinimumWidth = 6;
            colEditAction.Name = "colEditAction";
            colEditAction.ReadOnly = true;
            colEditAction.Text = "Edit";
            colEditAction.UseColumnTextForButtonValue = true;
            // 
            // colResetPwAction
            // 
            colResetPwAction.FillWeight = 95F;
            colResetPwAction.HeaderText = "Reset PW";
            colResetPwAction.MinimumWidth = 6;
            colResetPwAction.Name = "colResetPwAction";
            colResetPwAction.ReadOnly = true;
            colResetPwAction.Text = "Reset PW";
            colResetPwAction.UseColumnTextForButtonValue = true;
            // 
            // colDeactivateAction
            // 
            colDeactivateAction.FillWeight = 105F;
            colDeactivateAction.HeaderText = "Status Action";
            colDeactivateAction.MinimumWidth = 6;
            colDeactivateAction.Name = "colDeactivateAction";
            colDeactivateAction.ReadOnly = true;
            colDeactivateAction.Text = "Deactivate";
            // 
            // btnAddUser
            // 
            btnAddUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddUser.BackColor = Color.FromArgb(20, 28, 43);
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(1201, 23);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(131, 32);
            btnAddUser.TabIndex = 4;
            btnAddUser.Text = "+ Add User";
            btnAddUser.UseVisualStyleBackColor = false;
            // 
            // btnClearFilter
            // 
            btnClearFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearFilter.BackColor = Color.White;
            btnClearFilter.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnClearFilter.FlatStyle = FlatStyle.Flat;
            btnClearFilter.Font = new Font("Segoe UI", 9F);
            btnClearFilter.ForeColor = Color.FromArgb(31, 41, 55);
            btnClearFilter.Location = new Point(1107, 23);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(86, 32);
            btnClearFilter.TabIndex = 3;
            btnClearFilter.Text = "Clear";
            btnClearFilter.UseVisualStyleBackColor = false;
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Font = new Font("Segoe UI", 9F);
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Items.AddRange(new object[] { "All Status", "Active", "Inactive" });
            cmbStatusFilter.Location = new Point(991, 25);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(108, 25);
            cmbStatusFilter.TabIndex = 2;
            // 
            // cmbRoleFilter
            // 
            cmbRoleFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoleFilter.Font = new Font("Segoe UI", 9F);
            cmbRoleFilter.FormattingEnabled = true;
            cmbRoleFilter.Items.AddRange(new object[] { "All Roles", "Admin", "Cashier" });
            cmbRoleFilter.Location = new Point(878, 25);
            cmbRoleFilter.Name = "cmbRoleFilter";
            cmbRoleFilter.Size = new Size(105, 25);
            cmbRoleFilter.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(660, 25);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search name or username...";
            txtSearch.Size = new Size(210, 26);
            txtSearch.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(22, 57);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(609, 19);
            lblSubtitle.TabIndex = 6;
            lblSubtitle.Text = "Add staff accounts, change roles between Admin and Cashier, reset passwords, or deactivate users";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(223, 32);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "User Management";
            // 
            // ucUserRole
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(pnlMainCard);
            Name = "ucUserRole";
            Size = new Size(1400, 907);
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