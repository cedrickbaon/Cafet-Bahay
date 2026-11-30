namespace UI
{
    partial class ucDashboard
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
            pnlKpiRow = new Panel();
            pnlKpiLow = new Panel();
            lnkReviewLow = new LinkLabel();
            lblLowSub = new Label();
            lblLowUnit = new Label();
            lblLowCount = new Label();
            lblLowCaption = new Label();
            pnlKpiProfit = new Panel();
            cmbProfitFilter = new ComboBox();
            lblProfitCompare = new Label();
            lblProfitValue = new Label();
            lblProfitCaption = new Label();
            pnlKpiTx = new Panel();
            lblTxUnit = new Label();
            lblTxCount = new Label();
            lblTxCaption = new Label();
            pnlKpiSales = new Panel();
            lblSalesValue = new Label();
            lblSalesCaption = new Label();
            pnlTopProductsCard = new Panel();
            dgvTopProducts = new DataGridView();
            cmbCategoryFilter = new ComboBox();
            lblTopProdSub = new Label();
            lblTopProdTitle = new Label();
            pnlLowStockCard = new Panel();
            flpLowStock = new FlowLayoutPanel();
            btnToggleCritical = new Button();
            lblLowStockSub = new Label();
            lblLowStockCountBadge = new Label();
            lblLowStockTitle = new Label();
            pnlKpiRow.SuspendLayout();
            pnlKpiLow.SuspendLayout();
            pnlKpiProfit.SuspendLayout();
            pnlKpiTx.SuspendLayout();
            pnlKpiSales.SuspendLayout();
            pnlTopProductsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).BeginInit();
            pnlLowStockCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlKpiRow
            // 
            pnlKpiRow.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlKpiRow.BackColor = Color.Transparent;
            pnlKpiRow.Controls.Add(pnlKpiLow);
            pnlKpiRow.Controls.Add(pnlKpiProfit);
            pnlKpiRow.Controls.Add(pnlKpiTx);
            pnlKpiRow.Controls.Add(pnlKpiSales);
            pnlKpiRow.Location = new Point(24, 16);
            pnlKpiRow.Name = "pnlKpiRow";
            pnlKpiRow.Size = new Size(1112, 136);
            pnlKpiRow.TabIndex = 0;
            // 
            // pnlKpiLow
            // 
            pnlKpiLow.BackColor = Color.White;
            pnlKpiLow.Controls.Add(lnkReviewLow);
            pnlKpiLow.Controls.Add(lblLowSub);
            pnlKpiLow.Controls.Add(lblLowUnit);
            pnlKpiLow.Controls.Add(lblLowCount);
            pnlKpiLow.Controls.Add(lblLowCaption);
            pnlKpiLow.Location = new Point(842, 0);
            pnlKpiLow.Name = "pnlKpiLow";
            pnlKpiLow.Size = new Size(270, 136);
            pnlKpiLow.TabIndex = 3;
            // 
            // lnkReviewLow
            // 
            lnkReviewLow.AutoSize = true;
            lnkReviewLow.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lnkReviewLow.LinkColor = Color.FromArgb(27, 40, 56);
            lnkReviewLow.Location = new Point(190, 98);
            lnkReviewLow.Name = "lnkReviewLow";
            lnkReviewLow.Size = new Size(66, 17);
            lnkReviewLow.TabIndex = 4;
            lnkReviewLow.TabStop = true;
            lnkReviewLow.Text = "Review →";
            // 
            // lblLowSub
            // 
            lblLowSub.AutoSize = true;
            lblLowSub.Font = new Font("Segoe UI", 8.5F);
            lblLowSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblLowSub.Location = new Point(18, 98);
            lblLowSub.Name = "lblLowSub";
            lblLowSub.Size = new Size(174, 17);
            lblLowSub.TabIndex = 3;
            lblLowSub.Text = "0 critical • 0 below threshold";
            // 
            // lblLowUnit
            // 
            lblLowUnit.AutoSize = true;
            lblLowUnit.Font = new Font("Segoe UI", 10.5F);
            lblLowUnit.ForeColor = Color.FromArgb(100, 116, 139);
            lblLowUnit.Location = new Point(55, 59);
            lblLowUnit.Name = "lblLowUnit";
            lblLowUnit.Size = new Size(48, 21);
            lblLowUnit.TabIndex = 2;
            lblLowUnit.Text = "items";
            // 
            // lblLowCount
            // 
            lblLowCount.AutoSize = true;
            lblLowCount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblLowCount.ForeColor = Color.FromArgb(120, 25, 20);
            lblLowCount.Location = new Point(16, 46);
            lblLowCount.Name = "lblLowCount";
            lblLowCount.Size = new Size(35, 41);
            lblLowCount.TabIndex = 1;
            lblLowCount.Text = "0";
            // 
            // lblLowCaption
            // 
            lblLowCaption.AutoSize = true;
            lblLowCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLowCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblLowCaption.Location = new Point(18, 16);
            lblLowCaption.Name = "lblLowCaption";
            lblLowCaption.Size = new Size(126, 17);
            lblLowCaption.TabIndex = 0;
            lblLowCaption.Text = "LOW-STOCK ITEMS";
            // 
            // pnlKpiProfit
            // 
            pnlKpiProfit.BackColor = Color.White;
            pnlKpiProfit.Controls.Add(cmbProfitFilter);
            pnlKpiProfit.Controls.Add(lblProfitCompare);
            pnlKpiProfit.Controls.Add(lblProfitValue);
            pnlKpiProfit.Controls.Add(lblProfitCaption);
            pnlKpiProfit.Location = new Point(562, 0);
            pnlKpiProfit.Name = "pnlKpiProfit";
            pnlKpiProfit.Size = new Size(270, 136);
            pnlKpiProfit.TabIndex = 2;
            // 
            // cmbProfitFilter
            // 
            cmbProfitFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProfitFilter.Font = new Font("Segoe UI", 8F);
            cmbProfitFilter.FormattingEnabled = true;
            cmbProfitFilter.Items.AddRange(new object[] { "All Time", "Today", "This Week", "This Month", "This Year" });
            cmbProfitFilter.Location = new Point(150, 12);
            cmbProfitFilter.Name = "cmbProfitFilter";
            cmbProfitFilter.Size = new Size(106, 23);
            cmbProfitFilter.TabIndex = 3;
            // 
            // lblProfitCompare
            // 
            lblProfitCompare.AutoSize = true;
            lblProfitCompare.Font = new Font("Segoe UI", 8.5F);
            lblProfitCompare.ForeColor = Color.FromArgb(100, 116, 139);
            lblProfitCompare.Location = new Point(18, 98);
            lblProfitCompare.Name = "lblProfitCompare";
            lblProfitCompare.Size = new Size(0, 17);
            lblProfitCompare.TabIndex = 2;
            // 
            // lblProfitValue
            // 
            lblProfitValue.AutoSize = true;
            lblProfitValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblProfitValue.ForeColor = Color.FromArgb(22, 101, 52);
            lblProfitValue.Location = new Point(16, 46);
            lblProfitValue.Name = "lblProfitValue";
            lblProfitValue.Size = new Size(96, 41);
            lblProfitValue.TabIndex = 1;
            lblProfitValue.Text = "₱0.00";
            // 
            // lblProfitCaption
            // 
            lblProfitCaption.AutoSize = true;
            lblProfitCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblProfitCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblProfitCaption.Location = new Point(18, 16);
            lblProfitCaption.Name = "lblProfitCaption";
            lblProfitCaption.Size = new Size(53, 17);
            lblProfitCaption.TabIndex = 0;
            lblProfitCaption.Text = "PROFIT";
            // 
            // pnlKpiTx
            // 
            pnlKpiTx.BackColor = Color.White;
            pnlKpiTx.Controls.Add(lblTxUnit);
            pnlKpiTx.Controls.Add(lblTxCount);
            pnlKpiTx.Controls.Add(lblTxCaption);
            pnlKpiTx.Location = new Point(282, 0);
            pnlKpiTx.Name = "pnlKpiTx";
            pnlKpiTx.Size = new Size(270, 136);
            pnlKpiTx.TabIndex = 1;
            // 
            // lblTxUnit
            // 
            lblTxUnit.AutoSize = true;
            lblTxUnit.Font = new Font("Segoe UI", 10.5F);
            lblTxUnit.ForeColor = Color.FromArgb(100, 116, 139);
            lblTxUnit.Location = new Point(55, 59);
            lblTxUnit.Name = "lblTxUnit";
            lblTxUnit.Size = new Size(55, 21);
            lblTxUnit.TabIndex = 2;
            lblTxUnit.Text = "orders";
            // 
            // lblTxCount
            // 
            lblTxCount.AutoSize = true;
            lblTxCount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTxCount.ForeColor = Color.FromArgb(17, 24, 39);
            lblTxCount.Location = new Point(16, 46);
            lblTxCount.Name = "lblTxCount";
            lblTxCount.Size = new Size(35, 41);
            lblTxCount.TabIndex = 1;
            lblTxCount.Text = "0";
            // 
            // lblTxCaption
            // 
            lblTxCaption.AutoSize = true;
            lblTxCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTxCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblTxCaption.Location = new Point(18, 16);
            lblTxCaption.Name = "lblTxCaption";
            lblTxCaption.Size = new Size(154, 17);
            lblTxCaption.TabIndex = 0;
            lblTxCaption.Text = "TRANSACTIONS TODAY";
            // 
            // pnlKpiSales
            // 
            pnlKpiSales.BackColor = Color.White;
            pnlKpiSales.Controls.Add(lblSalesValue);
            pnlKpiSales.Controls.Add(lblSalesCaption);
            pnlKpiSales.Location = new Point(0, 0);
            pnlKpiSales.Name = "pnlKpiSales";
            pnlKpiSales.Size = new Size(270, 136);
            pnlKpiSales.TabIndex = 0;
            // 
            // lblSalesValue
            // 
            lblSalesValue.AutoSize = true;
            lblSalesValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblSalesValue.ForeColor = Color.FromArgb(17, 24, 39);
            lblSalesValue.Location = new Point(16, 46);
            lblSalesValue.Name = "lblSalesValue";
            lblSalesValue.Size = new Size(96, 41);
            lblSalesValue.TabIndex = 1;
            lblSalesValue.Text = "₱0.00";
            // 
            // lblSalesCaption
            // 
            lblSalesCaption.AutoSize = true;
            lblSalesCaption.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSalesCaption.ForeColor = Color.FromArgb(100, 116, 139);
            lblSalesCaption.Location = new Point(18, 16);
            lblSalesCaption.Name = "lblSalesCaption";
            lblSalesCaption.Size = new Size(148, 17);
            lblSalesCaption.TabIndex = 0;
            lblSalesCaption.Text = "TODAY'S TOTAL SALES";
            // 
            // pnlTopProductsCard
            // 
            pnlTopProductsCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlTopProductsCard.BackColor = Color.White;
            pnlTopProductsCard.Controls.Add(dgvTopProducts);
            pnlTopProductsCard.Controls.Add(cmbCategoryFilter);
            pnlTopProductsCard.Controls.Add(lblTopProdSub);
            pnlTopProductsCard.Controls.Add(lblTopProdTitle);
            pnlTopProductsCard.Location = new Point(24, 168);
            pnlTopProductsCard.Name = "pnlTopProductsCard";
            pnlTopProductsCard.Size = new Size(735, 468);
            pnlTopProductsCard.TabIndex = 1;
            // 
            // dgvTopProducts
            // 
            dgvTopProducts.AllowUserToAddRows = false;
            dgvTopProducts.AllowUserToDeleteRows = false;
            dgvTopProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTopProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTopProducts.BackgroundColor = Color.White;
            dgvTopProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTopProducts.ColumnHeadersHeight = 36;
            dgvTopProducts.GridColor = Color.FromArgb(203, 213, 225);
            dgvTopProducts.Location = new Point(16, 66);
            dgvTopProducts.Name = "dgvTopProducts";
            dgvTopProducts.ReadOnly = true;
            dgvTopProducts.RowHeadersVisible = false;
            dgvTopProducts.RowHeadersWidth = 45;
            dgvTopProducts.RowTemplate.Height = 40;
            dgvTopProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTopProducts.Size = new Size(699, 384);
            dgvTopProducts.TabIndex = 3;
            // 
            // cmbCategoryFilter
            // 
            cmbCategoryFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoryFilter.Font = new Font("Segoe UI", 9F);
            cmbCategoryFilter.FormattingEnabled = true;
            cmbCategoryFilter.Location = new Point(565, 18);
            cmbCategoryFilter.Name = "cmbCategoryFilter";
            cmbCategoryFilter.Size = new Size(150, 25);
            cmbCategoryFilter.TabIndex = 2;
            // 
            // lblTopProdSub
            // 
            lblTopProdSub.AutoSize = true;
            lblTopProdSub.Font = new Font("Segoe UI", 8.5F);
            lblTopProdSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblTopProdSub.Location = new Point(20, 39);
            lblTopProdSub.Name = "lblTopProdSub";
            lblTopProdSub.Size = new Size(248, 17);
            lblTopProdSub.TabIndex = 1;
            lblTopProdSub.Text = "Highest revenue cafe supplies sold today";
            // 
            // lblTopProdTitle
            // 
            lblTopProdTitle.AutoSize = true;
            lblTopProdTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTopProdTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTopProdTitle.Location = new Point(20, 16);
            lblTopProdTitle.Name = "lblTopProdTitle";
            lblTopProdTitle.Size = new Size(176, 23);
            lblTopProdTitle.TabIndex = 0;
            lblTopProdTitle.Text = "Top-Selling Products";
            // 
            // pnlLowStockCard
            // 
            pnlLowStockCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlLowStockCard.BackColor = Color.White;
            pnlLowStockCard.Controls.Add(flpLowStock);
            pnlLowStockCard.Controls.Add(btnToggleCritical);
            pnlLowStockCard.Controls.Add(lblLowStockSub);
            pnlLowStockCard.Controls.Add(lblLowStockCountBadge);
            pnlLowStockCard.Controls.Add(lblLowStockTitle);
            pnlLowStockCard.Location = new Point(778, 168);
            pnlLowStockCard.Name = "pnlLowStockCard";
            pnlLowStockCard.Size = new Size(358, 468);
            pnlLowStockCard.TabIndex = 2;
            // 
            // flpLowStock
            // 
            flpLowStock.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpLowStock.AutoScroll = true;
            flpLowStock.FlowDirection = FlowDirection.TopDown;
            flpLowStock.Location = new Point(6, 64);
            flpLowStock.Name = "flpLowStock";
            flpLowStock.Size = new Size(346, 392);
            flpLowStock.TabIndex = 4;
            flpLowStock.WrapContents = false;
            // 
            // btnToggleCritical
            // 
            btnToggleCritical.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnToggleCritical.BackColor = Color.FromArgb(27, 40, 56);
            btnToggleCritical.FlatStyle = FlatStyle.Flat;
            btnToggleCritical.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnToggleCritical.ForeColor = Color.White;
            btnToggleCritical.Location = new Point(242, 11);
            btnToggleCritical.Name = "btnToggleCritical";
            btnToggleCritical.Size = new Size(102, 28);
            btnToggleCritical.TabIndex = 3;
            btnToggleCritical.Text = "Critical Only";
            btnToggleCritical.UseVisualStyleBackColor = false;
            // 
            // lblLowStockSub
            // 
            lblLowStockSub.AutoSize = true;
            lblLowStockSub.Font = new Font("Segoe UI", 8.5F);
            lblLowStockSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblLowStockSub.Location = new Point(18, 39);
            lblLowStockSub.Name = "lblLowStockSub";
            lblLowStockSub.Size = new Size(246, 17);
            lblLowStockSub.TabIndex = 2;
            lblLowStockSub.Text = "Items at or below minimum reorder level";
            // 
            // lblLowStockCountBadge
            // 
            lblLowStockCountBadge.BackColor = Color.FromArgb(254, 243, 199);
            lblLowStockCountBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLowStockCountBadge.ForeColor = Color.FromArgb(146, 64, 14);
            lblLowStockCountBadge.Location = new Point(166, 16);
            lblLowStockCountBadge.Name = "lblLowStockCountBadge";
            lblLowStockCountBadge.Size = new Size(28, 20);
            lblLowStockCountBadge.TabIndex = 1;
            lblLowStockCountBadge.Text = "0";
            lblLowStockCountBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLowStockTitle
            // 
            lblLowStockTitle.AutoSize = true;
            lblLowStockTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLowStockTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblLowStockTitle.Location = new Point(18, 16);
            lblLowStockTitle.Name = "lblLowStockTitle";
            lblLowStockTitle.Size = new Size(147, 23);
            lblLowStockTitle.TabIndex = 0;
            lblLowStockTitle.Text = "Low-Stock Alerts";
            // 
            // ucDashboard
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(244, 246, 249);
            Controls.Add(pnlLowStockCard);
            Controls.Add(pnlTopProductsCard);
            Controls.Add(pnlKpiRow);
            Name = "ucDashboard";
            Size = new Size(1160, 650);
            pnlKpiRow.ResumeLayout(false);
            pnlKpiLow.ResumeLayout(false);
            pnlKpiLow.PerformLayout();
            pnlKpiProfit.ResumeLayout(false);
            pnlKpiProfit.PerformLayout();
            pnlKpiTx.ResumeLayout(false);
            pnlKpiTx.PerformLayout();
            pnlKpiSales.ResumeLayout(false);
            pnlKpiSales.PerformLayout();
            pnlTopProductsCard.ResumeLayout(false);
            pnlTopProductsCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).EndInit();
            pnlLowStockCard.ResumeLayout(false);
            pnlLowStockCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlKpiRow;
        private System.Windows.Forms.Panel pnlKpiSales;
        private System.Windows.Forms.Label lblSalesCaption;
        private System.Windows.Forms.Label lblSalesValue;
        private System.Windows.Forms.Panel pnlKpiTx;
        private System.Windows.Forms.Label lblTxCaption;
        private System.Windows.Forms.Label lblTxCount;
        private System.Windows.Forms.Label lblTxUnit;
        private System.Windows.Forms.Panel pnlKpiProfit;
        private System.Windows.Forms.Label lblProfitCaption;
        private System.Windows.Forms.Label lblProfitValue;
        private System.Windows.Forms.Label lblProfitCompare;
        private System.Windows.Forms.ComboBox cmbProfitFilter;
        private System.Windows.Forms.Panel pnlKpiLow;
        private System.Windows.Forms.Label lblLowCaption;
        private System.Windows.Forms.Label lblLowCount;
        private System.Windows.Forms.Label lblLowUnit;
        private System.Windows.Forms.Label lblLowSub;
        private System.Windows.Forms.LinkLabel lnkReviewLow;
        private System.Windows.Forms.Panel pnlTopProductsCard;
        private System.Windows.Forms.Label lblTopProdTitle;
        private System.Windows.Forms.Label lblTopProdSub;
        private System.Windows.Forms.ComboBox cmbCategoryFilter;
        private System.Windows.Forms.DataGridView dgvTopProducts;
        private System.Windows.Forms.Panel pnlLowStockCard;
        private System.Windows.Forms.Label lblLowStockTitle;
        private System.Windows.Forms.Label lblLowStockCountBadge;
        private System.Windows.Forms.Label lblLowStockSub;
        private System.Windows.Forms.Button btnToggleCritical;
        private System.Windows.Forms.FlowLayoutPanel flpLowStock;
    }
}