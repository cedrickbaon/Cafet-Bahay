using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class ucInventoryandSales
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
            lblActiveCount = new Label();
            pnlFilterCard = new Panel();
            lblReport = new Label();
            cmbReport = new ComboBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblStock = new Label();
            cmbStock = new ComboBox();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblFromDate = new Label();
            dtpFromDate = new DateTimePicker();
            lblToDate = new Label();
            dtpToDate = new DateTimePicker();
            btnApplyFilters = new Button();
            btnPrintPreview = new Button();
            pnlActionsStrip = new Panel();
            btnStockIn = new Button();
            btnStockAdjustment = new Button();
            btnMovementLog = new Button();
            lblSectionTitle = new Label();
            lblEmptyMessage = new Label();
            lblSummaryFooter = new Label();
            dtgReportGrid = new DataGridView();

            pnlMainCard.SuspendLayout();
            pnlFilterCard.SuspendLayout();
            pnlActionsStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgReportGrid).BeginInit();
            SuspendLayout();

            // 
            // pnlMainCard
            // 
            pnlMainCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMainCard.BackColor = Color.White;
            pnlMainCard.Controls.Add(lblSummaryFooter);
            pnlMainCard.Controls.Add(lblEmptyMessage);
            pnlMainCard.Controls.Add(dtgReportGrid);
            pnlMainCard.Controls.Add(lblSectionTitle);
            pnlMainCard.Controls.Add(pnlActionsStrip);
            pnlMainCard.Controls.Add(pnlFilterCard);
            pnlMainCard.Controls.Add(lblActiveCount);
            pnlMainCard.Controls.Add(lblSubtitle);
            pnlMainCard.Controls.Add(lblTitle);
            pnlMainCard.Location = new Point(20, 16);
            pnlMainCard.Name = "pnlMainCard";
            pnlMainCard.Size = new Size(1392, 770);
            pnlMainCard.TabIndex = 0;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(20, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Cafe't Bahay — Inventory & Sales Reports";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(22, 44);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Track stock levels, movements, adjustments, and sales summaries";

            // 
            // lblActiveCount
            // 
            lblActiveCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblActiveCount.AutoSize = true;
            lblActiveCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblActiveCount.ForeColor = Color.FromArgb(31, 41, 55);
            lblActiveCount.Location = new Point(1145, 22);
            lblActiveCount.Name = "lblActiveCount";
            lblActiveCount.Text = "Active inventory products: 0";

            // 
            // pnlFilterCard
            // 
            pnlFilterCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlFilterCard.BackColor = Color.FromArgb(248, 250, 252);
            pnlFilterCard.Controls.Add(lblReport);
            pnlFilterCard.Controls.Add(cmbReport);
            pnlFilterCard.Controls.Add(lblCategory);
            pnlFilterCard.Controls.Add(cmbCategory);
            pnlFilterCard.Controls.Add(lblStock);
            pnlFilterCard.Controls.Add(cmbStock);
            pnlFilterCard.Controls.Add(lblSearch);
            pnlFilterCard.Controls.Add(txtSearch);
            pnlFilterCard.Controls.Add(lblFromDate);
            pnlFilterCard.Controls.Add(dtpFromDate);
            pnlFilterCard.Controls.Add(lblToDate);
            pnlFilterCard.Controls.Add(dtpToDate);
            pnlFilterCard.Controls.Add(btnApplyFilters);
            pnlFilterCard.Controls.Add(btnPrintPreview);
            pnlFilterCard.Location = new Point(20, 72);
            pnlFilterCard.Name = "pnlFilterCard";
            pnlFilterCard.Size = new Size(1352, 118);
            pnlFilterCard.TabIndex = 1;

            // Row 1 of Filter Bar: Report, Category, Stock, Search
            lblReport.AutoSize = true;
            lblReport.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            lblReport.ForeColor = Color.FromArgb(71, 85, 105);
            lblReport.Location = new Point(14, 10);
            lblReport.Name = "lblReport";
            lblReport.Text = "REPORT";

            cmbReport.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReport.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            cmbReport.FormattingEnabled = true;
            cmbReport.Items.AddRange(new object[] { "Inventory", "Sales" });
            cmbReport.Location = new Point(14, 28);
            cmbReport.Name = "cmbReport";
            cmbReport.Size = new Size(165, 25);
            cmbReport.TabIndex = 0;

            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            lblCategory.ForeColor = Color.FromArgb(71, 85, 105);
            lblCategory.Location = new Point(193, 10);
            lblCategory.Name = "lblCategory";
            lblCategory.Text = "CATEGORY";

            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(193, 28);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(235, 25);
            cmbCategory.TabIndex = 1;

            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            lblStock.ForeColor = Color.FromArgb(71, 85, 105);
            lblStock.Location = new Point(442, 10);
            lblStock.Name = "lblStock";
            lblStock.Text = "STOCK";

            cmbStock.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStock.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            cmbStock.FormattingEnabled = true;
            cmbStock.Items.AddRange(new object[] { "All", "In Stock", "Low Stock", "Out of Stock" });
            cmbStock.Location = new Point(442, 28);
            cmbStock.Name = "cmbStock";
            cmbStock.Size = new Size(175, 25);
            cmbStock.TabIndex = 2;

            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            lblSearch.ForeColor = Color.FromArgb(71, 85, 105);
            lblSearch.Location = new Point(631, 10);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "SEARCH PRODUCT";

            txtSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.Location = new Point(631, 28);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Type a product name...";
            txtSearch.Size = new Size(320, 24);
            txtSearch.TabIndex = 3;

            // Row 2 of Filter Bar: From Date, To Date, Apply Filters, Print Preview
            lblFromDate.AutoSize = true;
            lblFromDate.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            lblFromDate.ForeColor = Color.FromArgb(71, 85, 105);
            lblFromDate.Location = new Point(14, 62);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Text = "FROM DATE";

            dtpFromDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(14, 80);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(165, 24);
            dtpFromDate.TabIndex = 4;

            lblToDate.AutoSize = true;
            lblToDate.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point);
            lblToDate.ForeColor = Color.FromArgb(71, 85, 105);
            lblToDate.Location = new Point(193, 62);
            lblToDate.Name = "lblToDate";
            lblToDate.Text = "TO DATE";

            dtpToDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(193, 80);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(165, 24);
            dtpToDate.TabIndex = 5;

            btnApplyFilters.BackColor = Color.FromArgb(20, 28, 43);
            btnApplyFilters.FlatAppearance.BorderSize = 0;
            btnApplyFilters.FlatStyle = FlatStyle.Flat;
            btnApplyFilters.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            btnApplyFilters.ForeColor = Color.White;
            btnApplyFilters.Location = new Point(378, 78);
            btnApplyFilters.Name = "btnApplyFilters";
            btnApplyFilters.Size = new Size(145, 28);
            btnApplyFilters.TabIndex = 6;
            btnApplyFilters.Text = "Apply Filters";
            btnApplyFilters.UseVisualStyleBackColor = false;

            btnPrintPreview.BackColor = Color.White;
            btnPrintPreview.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnPrintPreview.FlatStyle = FlatStyle.Flat;
            btnPrintPreview.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            btnPrintPreview.ForeColor = Color.FromArgb(31, 41, 55);
            btnPrintPreview.Location = new Point(535, 78);
            btnPrintPreview.Name = "btnPrintPreview";
            btnPrintPreview.Size = new Size(145, 28);
            btnPrintPreview.TabIndex = 7;
            btnPrintPreview.Text = "Print Preview";
            btnPrintPreview.UseVisualStyleBackColor = false;

            // 
            // pnlActionsStrip
            // 
            pnlActionsStrip.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlActionsStrip.Controls.Add(btnStockIn);
            pnlActionsStrip.Controls.Add(btnStockAdjustment);
            pnlActionsStrip.Controls.Add(btnMovementLog);
            pnlActionsStrip.Location = new Point(20, 198);
            pnlActionsStrip.Name = "pnlActionsStrip";
            pnlActionsStrip.Size = new Size(1352, 42);
            pnlActionsStrip.TabIndex = 2;

            btnStockIn.BackColor = Color.FromArgb(22, 101, 52);
            btnStockIn.FlatAppearance.BorderSize = 0;
            btnStockIn.FlatStyle = FlatStyle.Flat;
            btnStockIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            btnStockIn.ForeColor = Color.White;
            btnStockIn.Location = new Point(0, 4);
            btnStockIn.Name = "btnStockIn";
            btnStockIn.Size = new Size(135, 32);
            btnStockIn.TabIndex = 0;
            btnStockIn.Text = "+ Stock-In";
            btnStockIn.UseVisualStyleBackColor = false;

            btnStockAdjustment.BackColor = Color.FromArgb(124, 45, 18);
            btnStockAdjustment.FlatAppearance.BorderSize = 0;
            btnStockAdjustment.FlatStyle = FlatStyle.Flat;
            btnStockAdjustment.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            btnStockAdjustment.ForeColor = Color.White;
            btnStockAdjustment.Location = new Point(145, 4);
            btnStockAdjustment.Name = "btnStockAdjustment";
            btnStockAdjustment.Size = new Size(175, 32);
            btnStockAdjustment.TabIndex = 1;
            btnStockAdjustment.Text = "Stock Adjustment";
            btnStockAdjustment.UseVisualStyleBackColor = false;

            btnMovementLog.BackColor = Color.FromArgb(20, 28, 43);
            btnMovementLog.FlatAppearance.BorderSize = 0;
            btnMovementLog.FlatStyle = FlatStyle.Flat;
            btnMovementLog.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            btnMovementLog.ForeColor = Color.White;
            btnMovementLog.Location = new Point(330, 4);
            btnMovementLog.Name = "btnMovementLog";
            btnMovementLog.Size = new Size(155, 32);
            btnMovementLog.TabIndex = 2;
            btnMovementLog.Text = "Movement Log";
            btnMovementLog.UseVisualStyleBackColor = false;

            // 
            // lblSectionTitle
            // 
            lblSectionTitle.AutoSize = true;
            lblSectionTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblSectionTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblSectionTitle.Location = new Point(20, 248);
            lblSectionTitle.Name = "lblSectionTitle";
            lblSectionTitle.Text = "Inventory Report";

            // 
            // dtgReportGrid
            // 
            dtgReportGrid.AllowUserToAddRows = false;
            dtgReportGrid.AllowUserToDeleteRows = false;
            dtgReportGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtgReportGrid.AutoGenerateColumns = false;
            dtgReportGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgReportGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgReportGrid.Location = new Point(20, 278);
            dtgReportGrid.MultiSelect = false;
            dtgReportGrid.Name = "dtgReportGrid";
            dtgReportGrid.ReadOnly = true;
            dtgReportGrid.RowHeadersVisible = false;
            dtgReportGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgReportGrid.Size = new Size(1352, 444);
            dtgReportGrid.TabIndex = 3;

            // 
            // lblEmptyMessage
            // 
            lblEmptyMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblEmptyMessage.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblEmptyMessage.ForeColor = Color.FromArgb(100, 116, 139);
            lblEmptyMessage.Location = new Point(20, 360);
            lblEmptyMessage.Name = "lblEmptyMessage";
            lblEmptyMessage.Size = new Size(1352, 32);
            lblEmptyMessage.Text = "No records found";
            lblEmptyMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyMessage.Visible = false;

            // 
            // lblSummaryFooter
            // 
            lblSummaryFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblSummaryFooter.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblSummaryFooter.ForeColor = Color.FromArgb(17, 24, 39);
            lblSummaryFooter.Location = new Point(20, 730);
            lblSummaryFooter.Name = "lblSummaryFooter";
            lblSummaryFooter.Size = new Size(1352, 24);
            lblSummaryFooter.Text = "";

            // 
            // ucInventoryandSales
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(pnlMainCard);
            Name = "ucInventoryandSales";
            Size = new Size(1432, 803);

            pnlMainCard.ResumeLayout(false);
            pnlMainCard.PerformLayout();
            pnlFilterCard.ResumeLayout(false);
            pnlFilterCard.PerformLayout();
            pnlActionsStrip.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dtgReportGrid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMainCard;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblActiveCount;
        private Panel pnlFilterCard;
        private Label lblReport;
        private ComboBox cmbReport;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblStock;
        private ComboBox cmbStock;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblFromDate;
        private DateTimePicker dtpFromDate;
        private Label lblToDate;
        private DateTimePicker dtpToDate;
        private Button btnApplyFilters;
        private Button btnPrintPreview;
        private Panel pnlActionsStrip;
        private Button btnStockIn;
        private Button btnStockAdjustment;
        private Button btnMovementLog;
        private Label lblSectionTitle;
        private Label lblEmptyMessage;
        private Label lblSummaryFooter;
        private DataGridView dtgReportGrid;
    }
}