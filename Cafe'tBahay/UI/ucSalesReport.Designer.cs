using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class ucSalesReport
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
            dtgTopProducts = new DataGridView();
            lblTopProductsTitle = new Label();
            dtgTransactions = new DataGridView();
            lblTransactionsTitle = new Label();
            pnlSummaryRow = new Panel();
            pnlTotalProfitCard = new Panel();
            lblTotalProfitValue = new Label();
            lblTotalProfitTitle = new Label();
            pnlVoidedCountCard = new Panel();
            lblVoidedValue = new Label();
            lblVoidedTitle = new Label();
            pnlCompletedCountCard = new Panel();
            lblCompletedValue = new Label();
            lblCompletedTitle = new Label();
            pnlTotalSalesCard = new Panel();
            lblTotalSalesValue = new Label();
            lblTotalSalesTitle = new Label();
            btnFilter = new Button();
            dtpToDate = new DateTimePicker();
            lblToDate = new Label();
            dtpFromDate = new DateTimePicker();
            lblFromDate = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlMainCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgTopProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtgTransactions).BeginInit();
            pnlSummaryRow.SuspendLayout();
            pnlTotalProfitCard.SuspendLayout();
            pnlVoidedCountCard.SuspendLayout();
            pnlCompletedCountCard.SuspendLayout();
            pnlTotalSalesCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMainCard
            // 
            pnlMainCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMainCard.BackColor = Color.White;
            pnlMainCard.Controls.Add(dtgTopProducts);
            pnlMainCard.Controls.Add(lblTopProductsTitle);
            pnlMainCard.Controls.Add(dtgTransactions);
            pnlMainCard.Controls.Add(lblTransactionsTitle);
            pnlMainCard.Controls.Add(pnlSummaryRow);
            pnlMainCard.Controls.Add(btnFilter);
            pnlMainCard.Controls.Add(dtpToDate);
            pnlMainCard.Controls.Add(lblToDate);
            pnlMainCard.Controls.Add(dtpFromDate);
            pnlMainCard.Controls.Add(lblFromDate);
            pnlMainCard.Controls.Add(lblSubtitle);
            pnlMainCard.Controls.Add(lblTitle);
            pnlMainCard.Location = new Point(20, 18);
            pnlMainCard.Name = "pnlMainCard";
            pnlMainCard.Size = new Size(1392, 873);
            pnlMainCard.TabIndex = 0;
            // 
            // dtgTopProducts
            // 
            dtgTopProducts.AllowUserToAddRows = false;
            dtgTopProducts.AllowUserToDeleteRows = false;
            dtgTopProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dtgTopProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgTopProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgTopProducts.Location = new Point(956, 236);
            dtgTopProducts.MultiSelect = false;
            dtgTopProducts.Name = "dtgTopProducts";
            dtgTopProducts.ReadOnly = true;
            dtgTopProducts.RowHeadersVisible = false;
            dtgTopProducts.RowHeadersWidth = 45;
            dtgTopProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgTopProducts.Size = new Size(416, 612);
            dtgTopProducts.TabIndex = 5;
            // 
            // lblTopProductsTitle
            // 
            lblTopProductsTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTopProductsTitle.AutoSize = true;
            lblTopProductsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTopProductsTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblTopProductsTitle.Location = new Point(956, 214);
            lblTopProductsTitle.Name = "lblTopProductsTitle";
            lblTopProductsTitle.Size = new Size(238, 19);
            lblTopProductsTitle.TabIndex = 6;
            lblTopProductsTitle.Text = "TOP-SELLING PRODUCTS (PERIOD)";
            // 
            // dtgTransactions
            // 
            dtgTransactions.AllowUserToAddRows = false;
            dtgTransactions.AllowUserToDeleteRows = false;
            dtgTransactions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtgTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgTransactions.Location = new Point(20, 236);
            dtgTransactions.MultiSelect = false;
            dtgTransactions.Name = "dtgTransactions";
            dtgTransactions.ReadOnly = true;
            dtgTransactions.RowHeadersVisible = false;
            dtgTransactions.RowHeadersWidth = 45;
            dtgTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgTransactions.Size = new Size(920, 612);
            dtgTransactions.TabIndex = 4;
            // 
            // lblTransactionsTitle
            // 
            lblTransactionsTitle.AutoSize = true;
            lblTransactionsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTransactionsTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblTransactionsTitle.Location = new Point(20, 214);
            lblTransactionsTitle.Name = "lblTransactionsTitle";
            lblTransactionsTitle.Size = new Size(116, 19);
            lblTransactionsTitle.TabIndex = 7;
            lblTransactionsTitle.Text = "TRANSACTIONS";
            // 
            // pnlSummaryRow
            // 
            pnlSummaryRow.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlSummaryRow.BackColor = SystemColors.ButtonFace;
            pnlSummaryRow.Controls.Add(pnlTotalProfitCard);
            pnlSummaryRow.Controls.Add(pnlVoidedCountCard);
            pnlSummaryRow.Controls.Add(pnlCompletedCountCard);
            pnlSummaryRow.Controls.Add(pnlTotalSalesCard);
            pnlSummaryRow.Location = new Point(20, 72);
            pnlSummaryRow.Name = "pnlSummaryRow";
            pnlSummaryRow.Size = new Size(1352, 134);
            pnlSummaryRow.TabIndex = 3;
            // 
            // pnlTotalProfitCard
            // 
            pnlTotalProfitCard.BackColor = Color.FromArgb(248, 250, 252);
            pnlTotalProfitCard.Controls.Add(lblTotalProfitValue);
            pnlTotalProfitCard.Controls.Add(lblTotalProfitTitle);
            pnlTotalProfitCard.Location = new Point(1016, 16);
            pnlTotalProfitCard.Name = "pnlTotalProfitCard";
            pnlTotalProfitCard.Size = new Size(323, 102);
            pnlTotalProfitCard.TabIndex = 3;
            // 
            // lblTotalProfitValue
            // 
            lblTotalProfitValue.AutoSize = true;
            lblTotalProfitValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotalProfitValue.ForeColor = Color.FromArgb(22, 101, 52);
            lblTotalProfitValue.Location = new Point(16, 48);
            lblTotalProfitValue.Name = "lblTotalProfitValue";
            lblTotalProfitValue.Size = new Size(78, 32);
            lblTotalProfitValue.TabIndex = 0;
            lblTotalProfitValue.Text = "₱0.00";
            // 
            // lblTotalProfitTitle
            // 
            lblTotalProfitTitle.AutoSize = true;
            lblTotalProfitTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblTotalProfitTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalProfitTitle.Location = new Point(16, 16);
            lblTotalProfitTitle.Name = "lblTotalProfitTitle";
            lblTotalProfitTitle.Size = new Size(132, 15);
            lblTotalProfitTitle.TabIndex = 1;
            lblTotalProfitTitle.Text = "TOTAL NET PROFIT";
            // 
            // pnlVoidedCountCard
            // 
            pnlVoidedCountCard.BackColor = Color.FromArgb(248, 250, 252);
            pnlVoidedCountCard.Controls.Add(lblVoidedValue);
            pnlVoidedCountCard.Controls.Add(lblVoidedTitle);
            pnlVoidedCountCard.Location = new Point(682, 16);
            pnlVoidedCountCard.Name = "pnlVoidedCountCard";
            pnlVoidedCountCard.Size = new Size(323, 102);
            pnlVoidedCountCard.TabIndex = 2;
            // 
            // lblVoidedValue
            // 
            lblVoidedValue.AutoSize = true;
            lblVoidedValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblVoidedValue.ForeColor = Color.FromArgb(185, 28, 28);
            lblVoidedValue.Location = new Point(16, 48);
            lblVoidedValue.Name = "lblVoidedValue";
            lblVoidedValue.Size = new Size(28, 32);
            lblVoidedValue.TabIndex = 0;
            lblVoidedValue.Text = "0";
            // 
            // lblVoidedTitle
            // 
            lblVoidedTitle.AutoSize = true;
            lblVoidedTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblVoidedTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblVoidedTitle.Location = new Point(16, 16);
            lblVoidedTitle.Name = "lblVoidedTitle";
            lblVoidedTitle.Size = new Size(166, 15);
            lblVoidedTitle.TabIndex = 1;
            lblVoidedTitle.Text = "VOIDED RECEIPTS IN RANGE";
            // 
            // pnlCompletedCountCard
            // 
            pnlCompletedCountCard.BackColor = Color.FromArgb(248, 250, 252);
            pnlCompletedCountCard.Controls.Add(lblCompletedValue);
            pnlCompletedCountCard.Controls.Add(lblCompletedTitle);
            pnlCompletedCountCard.Location = new Point(348, 16);
            pnlCompletedCountCard.Name = "pnlCompletedCountCard";
            pnlCompletedCountCard.Size = new Size(323, 102);
            pnlCompletedCountCard.TabIndex = 1;
            // 
            // lblCompletedValue
            // 
            lblCompletedValue.AutoSize = true;
            lblCompletedValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblCompletedValue.ForeColor = Color.FromArgb(17, 24, 39);
            lblCompletedValue.Location = new Point(16, 48);
            lblCompletedValue.Name = "lblCompletedValue";
            lblCompletedValue.Size = new Size(28, 32);
            lblCompletedValue.TabIndex = 0;
            lblCompletedValue.Text = "0";
            // 
            // lblCompletedTitle
            // 
            lblCompletedTitle.AutoSize = true;
            lblCompletedTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblCompletedTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblCompletedTitle.Location = new Point(16, 16);
            lblCompletedTitle.Name = "lblCompletedTitle";
            lblCompletedTitle.Size = new Size(130, 15);
            lblCompletedTitle.TabIndex = 1;
            lblCompletedTitle.Text = "COMPLETED RECEIPTS";
            // 
            // pnlTotalSalesCard
            // 
            pnlTotalSalesCard.BackColor = Color.FromArgb(248, 250, 252);
            pnlTotalSalesCard.Controls.Add(lblTotalSalesValue);
            pnlTotalSalesCard.Controls.Add(lblTotalSalesTitle);
            pnlTotalSalesCard.Location = new Point(13, 16);
            pnlTotalSalesCard.Name = "pnlTotalSalesCard";
            pnlTotalSalesCard.Size = new Size(324, 102);
            pnlTotalSalesCard.TabIndex = 0;
            // 
            // lblTotalSalesValue
            // 
            lblTotalSalesValue.AutoSize = true;
            lblTotalSalesValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotalSalesValue.ForeColor = Color.FromArgb(17, 24, 39);
            lblTotalSalesValue.Location = new Point(16, 48);
            lblTotalSalesValue.Name = "lblTotalSalesValue";
            lblTotalSalesValue.Size = new Size(78, 32);
            lblTotalSalesValue.TabIndex = 0;
            lblTotalSalesValue.Text = "₱0.00";
            // 
            // lblTotalSalesTitle
            // 
            lblTotalSalesTitle.AutoSize = true;
            lblTotalSalesTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblTotalSalesTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblTotalSalesTitle.Location = new Point(16, 16);
            lblTotalSalesTitle.Name = "lblTotalSalesTitle";
            lblTotalSalesTitle.Size = new Size(151, 15);
            lblTotalSalesTitle.TabIndex = 1;
            lblTotalSalesTitle.Text = "TOTAL COMPLETED SALES";
            // 
            // btnFilter
            // 
            btnFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFilter.BackColor = Color.FromArgb(20, 28, 43);
            btnFilter.FlatAppearance.BorderSize = 0;
            btnFilter.FlatStyle = FlatStyle.Flat;
            btnFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(1242, 23);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(130, 32);
            btnFilter.TabIndex = 2;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = false;
            // 
            // dtpToDate
            // 
            dtpToDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpToDate.Font = new Font("Segoe UI", 9.5F);
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(1075, 25);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(155, 26);
            dtpToDate.TabIndex = 1;
            // 
            // lblToDate
            // 
            lblToDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblToDate.AutoSize = true;
            lblToDate.Font = new Font("Segoe UI", 9.5F);
            lblToDate.ForeColor = Color.FromArgb(71, 85, 105);
            lblToDate.Location = new Point(1048, 29);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(23, 19);
            lblToDate.TabIndex = 8;
            lblToDate.Text = "To";
            // 
            // dtpFromDate
            // 
            dtpFromDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpFromDate.Font = new Font("Segoe UI", 9.5F);
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(882, 25);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(155, 26);
            dtpFromDate.TabIndex = 0;
            // 
            // lblFromDate
            // 
            lblFromDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblFromDate.AutoSize = true;
            lblFromDate.Font = new Font("Segoe UI", 9.5F);
            lblFromDate.ForeColor = Color.FromArgb(71, 85, 105);
            lblFromDate.Location = new Point(840, 29);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(41, 19);
            lblFromDate.TabIndex = 9;
            lblFromDate.Text = "From";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(22, 50);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(591, 19);
            lblSubtitle.TabIndex = 10;
            lblSubtitle.Text = "Filter transactions by date range, review top-selling items, or void completed sales (Admin only)";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(156, 32);
            lblTitle.TabIndex = 11;
            lblTitle.Text = "Sales Report";
            // 
            // ucSalesReport
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(pnlMainCard);
            Name = "ucSalesReport";
            Size = new Size(1432, 910);
            pnlMainCard.ResumeLayout(false);
            pnlMainCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgTopProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtgTransactions).EndInit();
            pnlSummaryRow.ResumeLayout(false);
            pnlTotalProfitCard.ResumeLayout(false);
            pnlTotalProfitCard.PerformLayout();
            pnlVoidedCountCard.ResumeLayout(false);
            pnlVoidedCountCard.PerformLayout();
            pnlCompletedCountCard.ResumeLayout(false);
            pnlCompletedCountCard.PerformLayout();
            pnlTotalSalesCard.ResumeLayout(false);
            pnlTotalSalesCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMainCard;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblFromDate;
        private DateTimePicker dtpFromDate;
        private Label lblToDate;
        private DateTimePicker dtpToDate;
        private Button btnFilter;
        private Panel pnlSummaryRow;
        private Panel pnlTotalSalesCard;
        private Label lblTotalSalesTitle;
        private Label lblTotalSalesValue;
        private Panel pnlCompletedCountCard;
        private Label lblCompletedTitle;
        private Label lblCompletedValue;
        private Panel pnlVoidedCountCard;
        private Label lblVoidedTitle;
        private Label lblVoidedValue;
        private Panel pnlTotalProfitCard;
        private Label lblTotalProfitTitle;
        private Label lblTotalProfitValue;
        private Label lblTransactionsTitle;
        private DataGridView dtgTransactions;
        private Label lblTopProductsTitle;
        private DataGridView dtgTopProducts;
    }
}