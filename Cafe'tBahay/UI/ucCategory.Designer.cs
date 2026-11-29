using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class ucCategory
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
            dgvCategories = new DataGridView();
            colCategoryCategoryID = new DataGridViewTextBoxColumn();
            colCategoryCatName = new DataGridViewTextBoxColumn();
            colCategoryDescription = new DataGridViewTextBoxColumn();
            colCategoryNotesRemarks = new DataGridViewTextBoxColumn();
            colCategoryStatus = new DataGridViewTextBoxColumn();
            colEditAction = new DataGridViewButtonColumn();
            btnAddCategory = new Button();
            btnClear = new Button();
            txtSearch = new TextBox();
            lblSectionSub = new Label();
            lblSectionTitle = new Label();
            pnlMainCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // pnlMainCard
            // 
            pnlMainCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMainCard.BackColor = Color.White;
            pnlMainCard.Controls.Add(dgvCategories);
            pnlMainCard.Controls.Add(btnAddCategory);
            pnlMainCard.Controls.Add(btnClear);
            pnlMainCard.Controls.Add(txtSearch);
            pnlMainCard.Controls.Add(lblSectionSub);
            pnlMainCard.Controls.Add(lblSectionTitle);
            pnlMainCard.Location = new Point(26, 18);
            pnlMainCard.Name = "pnlMainCard";
            pnlMainCard.Size = new Size(1228, 682);
            pnlMainCard.TabIndex = 0;
            // 
            // dgvCategories
            // 
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Columns.AddRange(new DataGridViewColumn[]
            {
                colCategoryCategoryID,
                colCategoryCatName,
                colCategoryDescription,
                colCategoryNotesRemarks,
                colCategoryStatus,
                colEditAction
            });
            dgvCategories.Location = new Point(26, 118);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(1175, 542);
            dgvCategories.TabIndex = 4;
            // 
            // colCategoryCategoryID
            // 
            colCategoryCategoryID.DataPropertyName = "Id";
            colCategoryCategoryID.FillWeight = 10F;
            colCategoryCategoryID.HeaderText = "ID";
            colCategoryCategoryID.MinimumWidth = 6;
            colCategoryCategoryID.Name = "colCategoryCategoryID";
            colCategoryCategoryID.ReadOnly = true;
            // 
            // colCategoryCatName
            // 
            colCategoryCatName.DataPropertyName = "Name";
            colCategoryCatName.FillWeight = 22F;
            colCategoryCatName.HeaderText = "NAME";
            colCategoryCatName.MinimumWidth = 6;
            colCategoryCatName.Name = "colCategoryCatName";
            colCategoryCatName.ReadOnly = true;
            // 
            // colCategoryDescription
            // 
            colCategoryDescription.DataPropertyName = "Description";
            colCategoryDescription.FillWeight = 30F;
            colCategoryDescription.HeaderText = "DESCRIPTION";
            colCategoryDescription.MinimumWidth = 6;
            colCategoryDescription.Name = "colCategoryDescription";
            colCategoryDescription.ReadOnly = true;
            // 
            // colCategoryNotesRemarks
            // 
            colCategoryNotesRemarks.DataPropertyName = "Notes";
            colCategoryNotesRemarks.FillWeight = 16F;
            colCategoryNotesRemarks.HeaderText = "NOTES / REMARKS";
            colCategoryNotesRemarks.MinimumWidth = 6;
            colCategoryNotesRemarks.Name = "colCategoryNotesRemarks";
            colCategoryNotesRemarks.ReadOnly = true;
            // 
            // colCategoryStatus
            // 
            colCategoryStatus.DataPropertyName = "Status";
            colCategoryStatus.FillWeight = 10F;
            colCategoryStatus.HeaderText = "STATUS";
            colCategoryStatus.MinimumWidth = 6;
            colCategoryStatus.Name = "colCategoryStatus";
            colCategoryStatus.ReadOnly = true;
            // 
            // colEditAction
            // 
            colEditAction.FillWeight = 12F;
            colEditAction.HeaderText = "ACTIONS";
            colEditAction.MinimumWidth = 6;
            colEditAction.Name = "colEditAction";
            colEditAction.ReadOnly = true;
            colEditAction.Text = "Edit";
            colEditAction.UseColumnTextForButtonValue = true;
            // 
            // btnAddCategory
            // 
            btnAddCategory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddCategory.BackColor = Color.FromArgb(27, 36, 48);
            btnAddCategory.FlatAppearance.BorderSize = 0;
            btnAddCategory.FlatStyle = FlatStyle.Flat;
            btnAddCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddCategory.ForeColor = Color.White;
            btnAddCategory.Location = new Point(1031, 49);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(170, 36);
            btnAddCategory.TabIndex = 3;
            btnAddCategory.Text = "+ Add Category";
            btnAddCategory.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.BackColor = Color.White;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.ForeColor = Color.FromArgb(17, 24, 39);
            btnClear.Location = new Point(808, 59);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(105, 30);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear Search";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(533, 59);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(256, 26);
            txtSearch.TabIndex = 1;
            // 
            // lblSectionSub
            // 
            lblSectionSub.AutoSize = true;
            lblSectionSub.Font = new Font("Segoe UI", 9F);
            lblSectionSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblSectionSub.Location = new Point(26, 53);
            lblSectionSub.MaximumSize = new Size(707, 0);
            lblSectionSub.Name = "lblSectionSub";
            lblSectionSub.Size = new Size(336, 19);
            lblSectionSub.TabIndex = 1;
            lblSectionSub.Text = "Manage product categories synced with the database";
            // 
            // lblSectionTitle
            // 
            lblSectionTitle.AutoSize = true;
            lblSectionTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblSectionTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblSectionTitle.Location = new Point(26, 22);
            lblSectionTitle.Name = "lblSectionTitle";
            lblSectionTitle.Size = new Size(192, 28);
            lblSectionTitle.TabIndex = 0;
            lblSectionTitle.Text = "Category Database";
            // 
            // ucCategory
            // 
            AutoScaleDimensions = new SizeF(106F, 106F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 246, 249);
            Controls.Add(pnlMainCard);
            Name = "ucCategory";
            Size = new Size(1281, 718);
            pnlMainCard.ResumeLayout(false);
            pnlMainCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlMainCard;
        private System.Windows.Forms.Label lblSectionTitle;
        private System.Windows.Forms.Label lblSectionSub;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnAddCategory;
        private System.Windows.Forms.DataGridView dgvCategories;
        private DataGridViewTextBoxColumn colCategoryCategoryID;
        private DataGridViewTextBoxColumn colCategoryCatName;
        private DataGridViewTextBoxColumn colCategoryDescription;
        private DataGridViewTextBoxColumn colCategoryNotesRemarks;
        private DataGridViewTextBoxColumn colCategoryStatus;
        private DataGridViewButtonColumn colEditAction;
    }
}