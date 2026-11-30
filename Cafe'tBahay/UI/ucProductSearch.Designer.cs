using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class ucProductSearch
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
            dtgSearchResults = new DataGridView();
            pnlFilterStrip = new Panel();
            lblSearchKeyword = new Label();
            txtSearchKeyword = new TextBox();
            lblCategoryFilter = new Label();
            cmbCategoryFilter = new ComboBox();
            lblSupplierFilter = new Label();
            cmbSupplierFilter = new ComboBox();
            btnReset = new Button();
            lblItemCount = new Label();
            lblSubtitle = new Label();
            lblViewOnlyBadge = new Label();
            lblTitle = new Label();
            pnlMainCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgSearchResults).BeginInit();
            pnlFilterStrip.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMainCard
            // 
            pnlMainCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMainCard.BackColor = Color.White;
            pnlMainCard.Controls.Add(dtgSearchResults);
            pnlMainCard.Controls.Add(pnlFilterStrip);
            pnlMainCard.Controls.Add(lblItemCount);
            pnlMainCard.Controls.Add(lblSubtitle);
            pnlMainCard.Controls.Add(lblViewOnlyBadge);
            pnlMainCard.Controls.Add(lblTitle);
            pnlMainCard.Location = new Point(24, 23);
            pnlMainCard.Name = "pnlMainCard";
            pnlMainCard.Size = new Size(1658, 901);
            pnlMainCard.TabIndex = 0;
            // 
            // dtgSearchResults
            // 
            dtgSearchResults.AllowUserToAddRows = false;
            dtgSearchResults.AllowUserToDeleteRows = false;
            dtgSearchResults.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtgSearchResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgSearchResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgSearchResults.Location = new Point(20, 206);
            dtgSearchResults.MultiSelect = false;
            dtgSearchResults.Name = "dtgSearchResults";
            dtgSearchResults.ReadOnly = true;
            dtgSearchResults.RowHeadersVisible = false;
            dtgSearchResults.RowHeadersWidth = 45;
            dtgSearchResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgSearchResults.Size = new Size(1616, 672);
            dtgSearchResults.TabIndex = 5;
            // 
            // pnlFilterStrip
            // 
            pnlFilterStrip.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFilterStrip.BackColor = Color.FromArgb(248, 250, 252);
            pnlFilterStrip.Controls.Add(lblSearchKeyword);
            pnlFilterStrip.Controls.Add(txtSearchKeyword);
            pnlFilterStrip.Controls.Add(lblCategoryFilter);
            pnlFilterStrip.Controls.Add(cmbCategoryFilter);
            pnlFilterStrip.Controls.Add(lblSupplierFilter);
            pnlFilterStrip.Controls.Add(cmbSupplierFilter);
            pnlFilterStrip.Controls.Add(btnReset);
            pnlFilterStrip.Location = new Point(20, 93);
            pnlFilterStrip.Name = "pnlFilterStrip";
            pnlFilterStrip.Size = new Size(1616, 95);
            pnlFilterStrip.TabIndex = 4;
            // 
            // lblSearchKeyword
            // 
            lblSearchKeyword.AutoSize = true;
            lblSearchKeyword.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblSearchKeyword.ForeColor = Color.FromArgb(71, 85, 105);
            lblSearchKeyword.Location = new Point(14, 16);
            lblSearchKeyword.Name = "lblSearchKeyword";
            lblSearchKeyword.Size = new Size(136, 15);
            lblSearchKeyword.TabIndex = 0;
            lblSearchKeyword.Text = "SEARCH NAME OR SIZE";
            // 
            // txtSearchKeyword
            // 
            txtSearchKeyword.Font = new Font("Segoe UI", 9.5F);
            txtSearchKeyword.Location = new Point(14, 39);
            txtSearchKeyword.Name = "txtSearchKeyword";
            txtSearchKeyword.PlaceholderText = "e.g., Paper Cup, 16oz, Arabica, Oat...";
            txtSearchKeyword.Size = new Size(495, 26);
            txtSearchKeyword.TabIndex = 0;
            // 
            // lblCategoryFilter
            // 
            lblCategoryFilter.AutoSize = true;
            lblCategoryFilter.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblCategoryFilter.ForeColor = Color.FromArgb(71, 85, 105);
            lblCategoryFilter.Location = new Point(523, 16);
            lblCategoryFilter.Name = "lblCategoryFilter";
            lblCategoryFilter.Size = new Size(67, 15);
            lblCategoryFilter.TabIndex = 1;
            lblCategoryFilter.Text = "CATEGORY";
            // 
            // cmbCategoryFilter
            // 
            cmbCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoryFilter.Font = new Font("Segoe UI", 9.5F);
            cmbCategoryFilter.FormattingEnabled = true;
            cmbCategoryFilter.Location = new Point(523, 39);
            cmbCategoryFilter.Name = "cmbCategoryFilter";
            cmbCategoryFilter.Size = new Size(315, 27);
            cmbCategoryFilter.TabIndex = 1;
            // 
            // lblSupplierFilter
            // 
            lblSupplierFilter.AutoSize = true;
            lblSupplierFilter.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblSupplierFilter.ForeColor = Color.FromArgb(71, 85, 105);
            lblSupplierFilter.Location = new Point(852, 16);
            lblSupplierFilter.Name = "lblSupplierFilter";
            lblSupplierFilter.Size = new Size(61, 15);
            lblSupplierFilter.TabIndex = 2;
            lblSupplierFilter.Text = "SUPPLIER";
            // 
            // cmbSupplierFilter
            // 
            cmbSupplierFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplierFilter.Font = new Font("Segoe UI", 9.5F);
            cmbSupplierFilter.FormattingEnabled = true;
            cmbSupplierFilter.Location = new Point(852, 39);
            cmbSupplierFilter.Name = "cmbSupplierFilter";
            cmbSupplierFilter.Size = new Size(326, 27);
            cmbSupplierFilter.TabIndex = 2;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.White;
            btnReset.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 9.5F);
            btnReset.ForeColor = Color.FromArgb(31, 41, 55);
            btnReset.Location = new Point(1192, 36);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(102, 32);
            btnReset.TabIndex = 3;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            // 
            // lblItemCount
            // 
            lblItemCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblItemCount.AutoSize = true;
            lblItemCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblItemCount.ForeColor = Color.FromArgb(71, 85, 105);
            lblItemCount.Location = new Point(1546, 27);
            lblItemCount.Name = "lblItemCount";
            lblItemCount.Size = new Size(90, 19);
            lblItemCount.TabIndex = 3;
            lblItemCount.Text = "0 product(s)";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(22, 57);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(533, 19);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Look up active cafe supplies by product name, category, or supplier. View-only access.";
            // 
            // lblViewOnlyBadge
            // 
            lblViewOnlyBadge.AutoSize = true;
            lblViewOnlyBadge.BackColor = Color.FromArgb(241, 245, 249);
            lblViewOnlyBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblViewOnlyBadge.ForeColor = Color.FromArgb(71, 85, 105);
            lblViewOnlyBadge.Location = new Point(202, 27);
            lblViewOnlyBadge.Name = "lblViewOnlyBadge";
            lblViewOnlyBadge.Padding = new Padding(6, 3, 6, 3);
            lblViewOnlyBadge.Size = new Size(219, 23);
            lblViewOnlyBadge.TabIndex = 1;
            lblViewOnlyBadge.Text = "View-Only • Shared with Cashier";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(187, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Product Search";
            // 
            // ucProductSearch
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(pnlMainCard);
            Name = "ucProductSearch";
            Size = new Size(1706, 947);
            pnlMainCard.ResumeLayout(false);
            pnlMainCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgSearchResults).EndInit();
            pnlFilterStrip.ResumeLayout(false);
            pnlFilterStrip.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMainCard;
        private Label lblTitle;
        private Label lblViewOnlyBadge;
        private Label lblSubtitle;
        private Label lblItemCount;
        private Panel pnlFilterStrip;
        private Label lblSearchKeyword;
        private TextBox txtSearchKeyword;
        private Label lblCategoryFilter;
        private ComboBox cmbCategoryFilter;
        private Label lblSupplierFilter;
        private ComboBox cmbSupplierFilter;
        private Button btnReset;
        private DataGridView dtgSearchResults;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colSupplier;
        private DataGridViewTextBoxColumn colSize;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colCurrentStock;
        private DataGridViewTextBoxColumn colStockStatus;
    }
}