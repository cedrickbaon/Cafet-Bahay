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
            lblSummaryFooter = new Label();
            lblEmptyMessage = new Label();
            dtgReportGrid = new DataGridView();
            lblSectionTitle = new Label();
            pnlActionsStrip = new Panel();
            btnStockIn = new Button();
            btnStockAdjustment = new Button();
            btnMovementLog = new Button();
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
            lblActiveCount = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlMainCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgReportGrid).BeginInit();
            pnlActionsStrip.SuspendLayout();
            pnlFilterCard.SuspendLayout();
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
            pnlMainCard.Location = new Point(20, 18);
            pnlMainCard.Name = "pnlMainCard";
            pnlMainCard.Size = new Size(1392, 873);
            pnlMainCard.TabIndex = 0;
            // 
            // lblSummaryFooter
            // 
            lblSummaryFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblSummaryFooter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSummaryFooter.ForeColor = Color.FromArgb(17, 24, 39);
            lblSummaryFooter.Location = new Point(20, 827);
            lblSummaryFooter.Name = "lblSummaryFooter";
            lblSummaryFooter.Size = new Size(1352, 27);
            lblSummaryFooter.TabIndex = 0;
            // 
            // lblEmptyMessage
            // 
            lblEmptyMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblEmptyMessage.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEmptyMessage.ForeColor = Color.FromArgb(100, 116, 139);
            lblEmptyMessage.Location = new Point(20, 408);
            lblEmptyMessage.Name = "lblEmptyMessage";
            lblEmptyMessage.Size = new Size(1352, 36);
            lblEmptyMessage.TabIndex = 1;
            lblEmptyMessage.Text = "No records found";
            lblEmptyMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyMessage.Visible = false;
            // 
            // dtgReportGrid
            // 
            dtgReportGrid.AllowUserToAddRows = false;
            dtgReportGrid.AllowUserToDeleteRows = false;
            dtgReportGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtgReportGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgReportGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgReportGrid.Location = new Point(20, 315);
            dtgReportGrid.MultiSelect = false;
            dtgReportGrid.Name = "dtgReportGrid";
            dtgReportGrid.ReadOnly = true;
            dtgReportGrid.RowHeadersVisible = false;
            dtgReportGrid.RowHeadersWidth = 45;
            dtgReportGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgReportGrid.Size = new Size(1352, 503);
            dtgReportGrid.TabIndex = 3;
            // 
            // lblSectionTitle
            // 
            lblSectionTitle.AutoSize = true;
            lblSectionTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSectionTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblSectionTitle.Location = new Point(20, 281);
            lblSectionTitle.Name = "lblSectionTitle";
            lblSectionTitle.Size = new Size(160, 25);
            lblSectionTitle.TabIndex = 4;
            lblSectionTitle.Text = "Inventory Report";
            // 
            // pnlActionsStrip
            // 
            pnlActionsStrip.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlActionsStrip.Controls.Add(btnStockIn);
            pnlActionsStrip.Controls.Add(btnStockAdjustment);
            pnlActionsStrip.Controls.Add(btnMovementLog);
            pnlActionsStrip.Location = new Point(20, 224);
            pnlActionsStrip.Name = "pnlActionsStrip";
            pnlActionsStrip.Size = new Size(1352, 48);
            pnlActionsStrip.TabIndex = 2;
            // 
            // btnStockIn
            // 
            btnStockIn.BackColor = Color.FromArgb(22, 101, 52);
            btnStockIn.FlatAppearance.BorderSize = 0;
            btnStockIn.FlatStyle = FlatStyle.Flat;
            btnStockIn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnStockIn.ForeColor = Color.White;
            btnStockIn.Location = new Point(0, 5);
            btnStockIn.Name = "btnStockIn";
            btnStockIn.Size = new Size(135, 36);
            btnStockIn.TabIndex = 0;
            btnStockIn.Text = "+ Stock-In";
            btnStockIn.UseVisualStyleBackColor = false;
            // 
            // btnStockAdjustment
            // 
            btnStockAdjustment.BackColor = Color.FromArgb(124, 45, 18);
            btnStockAdjustment.FlatAppearance.BorderSize = 0;
            btnStockAdjustment.FlatStyle = FlatStyle.Flat;
            btnStockAdjustment.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnStockAdjustment.ForeColor = Color.White;
            btnStockAdjustment.Location = new Point(145, 5);
            btnStockAdjustment.Name = "btnStockAdjustment";
            btnStockAdjustment.Size = new Size(175, 36);
            btnStockAdjustment.TabIndex = 1;
            btnStockAdjustment.Text = "Stock Adjustment";
            btnStockAdjustment.UseVisualStyleBackColor = false;
            // 
            // btnMovementLog
            // 
            btnMovementLog.BackColor = Color.FromArgb(20, 28, 43);
            btnMovementLog.FlatAppearance.BorderSize = 0;
            btnMovementLog.FlatStyle = FlatStyle.Flat;
            btnMovementLog.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMovementLog.ForeColor = Color.White;
            btnMovementLog.Location = new Point(330, 5);
            btnMovementLog.Name = "btnMovementLog";
            btnMovementLog.Size = new Size(155, 36);
            btnMovementLog.TabIndex = 2;
            btnMovementLog.Text = "Movement Log";
            btnMovementLog.UseVisualStyleBackColor = false;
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
            pnlFilterCard.Location = new Point(20, 82);
            pnlFilterCard.Name = "pnlFilterCard";
            pnlFilterCard.Size = new Size(1352, 134);
            pnlFilterCard.TabIndex = 1;
            // 
            // lblReport
            // 
            lblReport.AutoSize = true;
            lblReport.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblReport.ForeColor = Color.FromArgb(71, 85, 105);
            lblReport.Location = new Point(14, 11);
            lblReport.Name = "lblReport";
            lblReport.Size = new Size(52, 15);
            lblReport.TabIndex = 0;
            lblReport.Text = "REPORT";
            // 
            // cmbReport
            // 
            cmbReport.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReport.Font = new Font("Segoe UI", 9.5F);
            cmbReport.FormattingEnabled = true;
            cmbReport.Items.AddRange(new object[] { "Inventory", "Sales" });
            cmbReport.Location = new Point(14, 32);
            cmbReport.Name = "cmbReport";
            cmbReport.Size = new Size(165, 27);
            cmbReport.TabIndex = 0;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblCategory.ForeColor = Color.FromArgb(71, 85, 105);
            lblCategory.Location = new Point(193, 11);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(67, 15);
            lblCategory.TabIndex = 1;
            lblCategory.Text = "CATEGORY";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 9.5F);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(193, 32);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(235, 27);
            cmbCategory.TabIndex = 1;
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblStock.ForeColor = Color.FromArgb(71, 85, 105);
            lblStock.Location = new Point(442, 11);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(45, 15);
            lblStock.TabIndex = 2;
            lblStock.Text = "STOCK";
            // 
            // cmbStock
            // 
            cmbStock.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStock.Font = new Font("Segoe UI", 9.5F);
            cmbStock.FormattingEnabled = true;
            cmbStock.Items.AddRange(new object[] { "All", "In Stock", "Low Stock", "Out of Stock" });
            cmbStock.Location = new Point(442, 32);
            cmbStock.Name = "cmbStock";
            cmbStock.Size = new Size(175, 27);
            cmbStock.TabIndex = 2;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(71, 85, 105);
            lblSearch.Location = new Point(631, 11);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(111, 15);
            lblSearch.TabIndex = 3;
            lblSearch.Text = "SEARCH PRODUCT";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(631, 32);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Type a product name...";
            txtSearch.Size = new Size(320, 26);
            txtSearch.TabIndex = 3;
            // 
            // lblFromDate
            // 
            lblFromDate.AutoSize = true;
            lblFromDate.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblFromDate.ForeColor = Color.FromArgb(71, 85, 105);
            lblFromDate.Location = new Point(14, 70);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(73, 15);
            lblFromDate.TabIndex = 4;
            lblFromDate.Text = "FROM DATE";
            // 
            // dtpFromDate
            // 
            dtpFromDate.Font = new Font("Segoe UI", 9.5F);
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(14, 91);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(165, 26);
            dtpFromDate.TabIndex = 4;
            // 
            // lblToDate
            // 
            lblToDate.AutoSize = true;
            lblToDate.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblToDate.ForeColor = Color.FromArgb(71, 85, 105);
            lblToDate.Location = new Point(193, 70);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(55, 15);
            lblToDate.TabIndex = 5;
            lblToDate.Text = "TO DATE";
            // 
            // dtpToDate
            // 
            dtpToDate.Font = new Font("Segoe UI", 9.5F);
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(193, 91);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(165, 26);
            dtpToDate.TabIndex = 5;
            // 
            // btnApplyFilters
            // 
            btnApplyFilters.BackColor = Color.FromArgb(20, 28, 43);
            btnApplyFilters.FlatAppearance.BorderSize = 0;
            btnApplyFilters.FlatStyle = FlatStyle.Flat;
            btnApplyFilters.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnApplyFilters.ForeColor = Color.White;
            btnApplyFilters.Location = new Point(378, 88);
            btnApplyFilters.Name = "btnApplyFilters";
            btnApplyFilters.Size = new Size(145, 32);
            btnApplyFilters.TabIndex = 6;
            btnApplyFilters.Text = "Apply Filters";
            btnApplyFilters.UseVisualStyleBackColor = false;
            // 
            // btnPrintPreview
            // 
            btnPrintPreview.BackColor = Color.White;
            btnPrintPreview.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnPrintPreview.FlatStyle = FlatStyle.Flat;
            btnPrintPreview.Font = new Font("Segoe UI", 9.5F);
            btnPrintPreview.ForeColor = Color.FromArgb(31, 41, 55);
            btnPrintPreview.Location = new Point(535, 88);
            btnPrintPreview.Name = "btnPrintPreview";
            btnPrintPreview.Size = new Size(145, 32);
            btnPrintPreview.TabIndex = 7;
            btnPrintPreview.Text = "Print Preview";
            btnPrintPreview.UseVisualStyleBackColor = false;
            // 
            // lblActiveCount
            // 
            lblActiveCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblActiveCount.AutoSize = true;
            lblActiveCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblActiveCount.ForeColor = Color.FromArgb(31, 41, 55);
            lblActiveCount.Location = new Point(1145, 25);
            lblActiveCount.Name = "lblActiveCount";
            lblActiveCount.Size = new Size(199, 19);
            lblActiveCount.TabIndex = 5;
            lblActiveCount.Text = "Active inventory products: 0";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(22, 50);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(407, 19);
            lblSubtitle.TabIndex = 6;
            lblSubtitle.Text = "Track stock levels, movements, adjustments, and sales summaries";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(20, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(303, 32);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "Cafe't Bahay — Inventory";
            // 
            // ucInventoryandSales
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(pnlMainCard);
            Name = "ucInventoryandSales";
            Size = new Size(1432, 910);
            pnlMainCard.ResumeLayout(false);
            pnlMainCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgReportGrid).EndInit();
            pnlActionsStrip.ResumeLayout(false);
            pnlFilterCard.ResumeLayout(false);
            pnlFilterCard.PerformLayout();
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