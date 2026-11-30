using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    public partial class ucSupplier : UserControl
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
            chkShowArchived = new CheckBox();
            btnClearSearch = new Button();
            btnAddSupplier = new Button();
            dtgSupplierItems = new DataGridView();
            colSupplierId = new DataGridViewTextBoxColumn();
            colSupplierName = new DataGridViewTextBoxColumn();
            colProductSupplied = new DataGridViewTextBoxColumn();
            colContactPerson = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            colSupplierAddress = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colSupplierNotesRemarks = new DataGridViewTextBoxColumn();
            colEditAction = new DataGridViewButtonColumn();

            pnlMainCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgSupplierItems).BeginInit();
            SuspendLayout();

            // 
            // pnlMainCard
            // 
            pnlMainCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMainCard.BackColor = Color.White;
            pnlMainCard.Controls.Add(dtgSupplierItems);
            pnlMainCard.Controls.Add(btnAddSupplier);
            pnlMainCard.Controls.Add(btnClearSearch);
            pnlMainCard.Controls.Add(chkShowArchived);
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
            lblTitle.Size = new Size(216, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Supplier Database";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(22, 50);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(295, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Manage wholesale supply partners and product sources";

            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.Location = new Point(740, 24);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search supplier, product, contact...";
            txtSearch.Size = new Size(240, 24);
            txtSearch.TabIndex = 2;

            // 
            // chkShowArchived
            // 
            chkShowArchived.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkShowArchived.AutoSize = true;
            chkShowArchived.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            chkShowArchived.ForeColor = Color.FromArgb(55, 65, 81);
            chkShowArchived.Location = new Point(990, 27);
            chkShowArchived.Name = "chkShowArchived";
            chkShowArchived.Size = new Size(116, 20);
            chkShowArchived.TabIndex = 3;
            chkShowArchived.Text = "Show Archived";
            chkShowArchived.UseVisualStyleBackColor = true;

            // 
            // btnClearSearch
            // 
            btnClearSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearSearch.BackColor = Color.White;
            btnClearSearch.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnClearSearch.FlatStyle = FlatStyle.Flat;
            btnClearSearch.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnClearSearch.ForeColor = Color.FromArgb(31, 41, 55);
            btnClearSearch.Location = new Point(1112, 22);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(68, 28);
            btnClearSearch.TabIndex = 4;
            btnClearSearch.Text = "Clear";
            btnClearSearch.UseVisualStyleBackColor = false;

            // 
            // btnAddSupplier
            // 
            btnAddSupplier.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddSupplier.BackColor = Color.FromArgb(20, 28, 43);
            btnAddSupplier.FlatAppearance.BorderSize = 0;
            btnAddSupplier.FlatStyle = FlatStyle.Flat;
            btnAddSupplier.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            btnAddSupplier.ForeColor = Color.White;
            btnAddSupplier.Location = new Point(1188, 22);
            btnAddSupplier.Name = "btnAddSupplier";
            btnAddSupplier.Size = new Size(144, 28);
            btnAddSupplier.TabIndex = 5;
            btnAddSupplier.Text = "+ Add Supplier";
            btnAddSupplier.UseVisualStyleBackColor = false;

            // 
            // dtgSupplierItems
            // 
            dtgSupplierItems.AllowUserToAddRows = false;
            dtgSupplierItems.AllowUserToDeleteRows = false;
            dtgSupplierItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtgSupplierItems.AutoGenerateColumns = false;
            dtgSupplierItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgSupplierItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgSupplierItems.Columns.AddRange(new DataGridViewColumn[]
            {
                colSupplierId,
                colSupplierName,
                colProductSupplied,
                colContactPerson,
                colPhone,
                colEmail,
                colSupplierAddress,
                colStatus,
                colSupplierNotesRemarks,
                colEditAction
            });
            dtgSupplierItems.Location = new Point(20, 86);
            dtgSupplierItems.MultiSelect = false;
            dtgSupplierItems.Name = "dtgSupplierItems";
            dtgSupplierItems.ReadOnly = true;
            dtgSupplierItems.RowHeadersVisible = false;
            dtgSupplierItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgSupplierItems.Size = new Size(1310, 654);
            dtgSupplierItems.TabIndex = 6;

            // Grid Columns (aligned with GetAll() DataTable columns)
            colSupplierId.DataPropertyName = "Id";
            colSupplierId.FillWeight = 55F;
            colSupplierId.HeaderText = "ID";
            colSupplierId.Name = "colSupplierId";
            colSupplierId.ReadOnly = true;

            colSupplierName.DataPropertyName = "SupplierName";
            colSupplierName.FillWeight = 140F;
            colSupplierName.HeaderText = "Supplier Name";
            colSupplierName.Name = "colSupplierName";
            colSupplierName.ReadOnly = true;

            colProductSupplied.DataPropertyName = "ProductsSupplied";
            colProductSupplied.FillWeight = 140F;
            colProductSupplied.HeaderText = "Product Supplied";
            colProductSupplied.Name = "colProductSupplied";
            colProductSupplied.ReadOnly = true;

            colContactPerson.DataPropertyName = "ContactPerson";
            colContactPerson.FillWeight = 125F;
            colContactPerson.HeaderText = "Contact Person";
            colContactPerson.Name = "colContactPerson";
            colContactPerson.ReadOnly = true;

            colPhone.DataPropertyName = "ContactNumber";
            colPhone.FillWeight = 110F;
            colPhone.HeaderText = "Phone";
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;

            colEmail.DataPropertyName = "Email";
            colEmail.FillWeight = 135F;
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;

            colSupplierAddress.DataPropertyName = "Address";
            colSupplierAddress.FillWeight = 135F;
            colSupplierAddress.HeaderText = "Address";
            colSupplierAddress.Name = "colSupplierAddress";
            colSupplierAddress.ReadOnly = true;

            colStatus.DataPropertyName = "Status";
            colStatus.FillWeight = 80F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;

            colSupplierNotesRemarks.DataPropertyName = "Notes";
            colSupplierNotesRemarks.FillWeight = 130F;
            colSupplierNotesRemarks.HeaderText = "Notes";
            colSupplierNotesRemarks.Name = "colSupplierNotesRemarks";
            colSupplierNotesRemarks.ReadOnly = true;

            colEditAction.FillWeight = 70F;
            colEditAction.HeaderText = "Edit";
            colEditAction.Name = "colEditAction";
            colEditAction.ReadOnly = true;
            colEditAction.Text = "Edit";
            colEditAction.UseColumnTextForButtonValue = true;

            // 
            // ucSupplier
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(pnlMainCard);
            Name = "ucSupplier";
            Size = new Size(1400, 800);

            pnlMainCard.ResumeLayout(false);
            pnlMainCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgSupplierItems).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMainCard;
        private Label lblTitle;
        private Label lblSubtitle;
        private TextBox txtSearch;
        private CheckBox chkShowArchived;
        private Button btnClearSearch;
        private Button btnAddSupplier;
        private DataGridView dtgSupplierItems;
        private DataGridViewTextBoxColumn colSupplierId;
        private DataGridViewTextBoxColumn colSupplierName;
        private DataGridViewTextBoxColumn colProductSupplied;
        private DataGridViewTextBoxColumn colContactPerson;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colEmail;
        private DataGridViewTextBoxColumn colSupplierAddress;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colSupplierNotesRemarks;
        private DataGridViewButtonColumn colEditAction;
    }
}