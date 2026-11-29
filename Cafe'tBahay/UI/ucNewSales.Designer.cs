using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class ucNewSales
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
            pnlLeftCard = new Panel();
            dtgCart = new DataGridView();
            lstProductSuggestions = new ListBox();
            numQuantity = new NumericUpDown();
            lblQuantity = new Label();
            txtProductCode = new TextBox();
            lblProductCode = new Label();
            txtCustomer = new TextBox();
            lblCustomer = new Label();
            lblCartCount = new Label();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlSummaryPanel = new Panel();
            btnClearCart = new Button();
            btnCompleteSale = new Button();
            lblChangeValue = new Label();
            lblChangeTitle = new Label();
            numPayment = new NumericUpDown();
            lblPayment = new Label();
            pnlGrandTotalBox = new Panel();
            lblGrandTotalValue = new Label();
            lblGrandTotalTitle = new Label();
            lblDiscountAmount = new Label();
            lblDiscountTitle = new Label();
            numDiscountPercent = new NumericUpDown();
            lblDiscountPercentTitle = new Label();
            lblSubTotalValue = new Label();
            lblSubTotalTitle = new Label();
            lblSummaryHeader = new Label();
            btnPreviewLastReceipt = new Button();
            btnReloadList = new Button();
            lblShiftSales = new Label();

            pnlMainCard.SuspendLayout();
            pnlLeftCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgCart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            pnlSummaryPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPayment).BeginInit();
            pnlGrandTotalBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDiscountPercent).BeginInit();
            SuspendLayout();

            // 
            // pnlMainCard
            // 
            pnlMainCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMainCard.BackColor = Color.FromArgb(244, 246, 249);
            pnlMainCard.Controls.Add(pnlSummaryPanel);
            pnlMainCard.Controls.Add(pnlLeftCard);
            pnlMainCard.Location = new Point(16, 14);
            pnlMainCard.Name = "pnlMainCard";
            pnlMainCard.Size = new Size(1640, 973);
            pnlMainCard.TabIndex = 0;

            // 
            // pnlLeftCard
            // 
            pnlLeftCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlLeftCard.BackColor = Color.White;
            pnlLeftCard.Controls.Add(lstProductSuggestions);
            pnlLeftCard.Controls.Add(dtgCart);
            pnlLeftCard.Controls.Add(lblCartCount);
            pnlLeftCard.Controls.Add(numQuantity);
            pnlLeftCard.Controls.Add(lblQuantity);
            pnlLeftCard.Controls.Add(txtProductCode);
            pnlLeftCard.Controls.Add(lblProductCode);
            pnlLeftCard.Controls.Add(txtCustomer);
            pnlLeftCard.Controls.Add(lblCustomer);
            pnlLeftCard.Controls.Add(btnPreviewLastReceipt);
            pnlLeftCard.Controls.Add(btnReloadList);
            pnlLeftCard.Controls.Add(lblShiftSales);
            pnlLeftCard.Controls.Add(lblSubtitle);
            pnlLeftCard.Controls.Add(lblTitle);
            pnlLeftCard.Location = new Point(0, 0);
            pnlLeftCard.Name = "pnlLeftCard";
            pnlLeftCard.Size = new Size(1238, 973);
            pnlLeftCard.TabIndex = 0;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(27, 36, 48);
            lblTitle.Location = new Point(24, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "POS — New Sale";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(26, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Wholesale Café & Supplies • Stock deducts only when sale is completed";

            // 
            // lblShiftSales
            // 
            lblShiftSales.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblShiftSales.AutoSize = true;
            lblShiftSales.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblShiftSales.ForeColor = Color.FromArgb(27, 36, 48);
            lblShiftSales.Location = new Point(980, 24);
            lblShiftSales.Name = "lblShiftSales";
            lblShiftSales.Text = "Today's Shift Sales: ₱0.00 (0 sales)";

            // 
            // btnReloadList
            // 
            btnReloadList.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReloadList.BackColor = Color.White;
            btnReloadList.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnReloadList.FlatStyle = FlatStyle.Flat;
            btnReloadList.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnReloadList.ForeColor = Color.FromArgb(27, 36, 48);
            btnReloadList.Location = new Point(988, 52);
            btnReloadList.Name = "btnReloadList";
            btnReloadList.Size = new Size(105, 30);
            btnReloadList.TabIndex = 10;
            btnReloadList.Text = "Reload Stock";
            btnReloadList.UseVisualStyleBackColor = false;

            // 
            // btnPreviewLastReceipt
            // 
            btnPreviewLastReceipt.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPreviewLastReceipt.BackColor = Color.White;
            btnPreviewLastReceipt.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnPreviewLastReceipt.FlatStyle = FlatStyle.Flat;
            btnPreviewLastReceipt.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnPreviewLastReceipt.ForeColor = Color.FromArgb(27, 36, 48);
            btnPreviewLastReceipt.Location = new Point(1101, 52);
            btnPreviewLastReceipt.Name = "btnPreviewLastReceipt";
            btnPreviewLastReceipt.Size = new Size(113, 30);
            btnPreviewLastReceipt.TabIndex = 11;
            btnPreviewLastReceipt.Text = "Last Receipt";
            btnPreviewLastReceipt.UseVisualStyleBackColor = false;

            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCustomer.ForeColor = Color.FromArgb(51, 65, 85);
            lblCustomer.Location = new Point(26, 98);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Text = "Customer Name";

            // 
            // txtCustomer
            // 
            txtCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCustomer.Font = new Font("Segoe UI", 10F);
            txtCustomer.Location = new Point(230, 94);
            txtCustomer.Name = "txtCustomer";
            txtCustomer.PlaceholderText = "Walk-In / Guest or Partner Café...";
            txtCustomer.Size = new Size(984, 30);
            txtCustomer.TabIndex = 0;

            // 
            // lblProductCode
            // 
            lblProductCode.AutoSize = true;
            lblProductCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblProductCode.ForeColor = Color.FromArgb(51, 65, 85);
            lblProductCode.Location = new Point(26, 138);
            lblProductCode.Name = "lblProductCode";
            lblProductCode.Text = "Enter Product Code or Name";

            // 
            // txtProductCode
            // 
            txtProductCode.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtProductCode.Font = new Font("Segoe UI", 10F);
            txtProductCode.Location = new Point(230, 134);
            txtProductCode.Name = "txtProductCode";
            txtProductCode.PlaceholderText = "Type ID, name, size (or e.g. 2*103) and press Enter...";
            txtProductCode.Size = new Size(812, 30);
            txtProductCode.TabIndex = 1;

            // 
            // lblQuantity
            // 
            lblQuantity.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblQuantity.ForeColor = Color.FromArgb(51, 65, 85);
            lblQuantity.Location = new Point(1054, 138);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Text = "Qty:";

            // 
            // numQuantity
            // 
            numQuantity.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numQuantity.DecimalPlaces = 2;
            numQuantity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            numQuantity.Location = new Point(1092, 134);
            numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 131072 }); // 0.01
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(122, 30);
            numQuantity.TabIndex = 2;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // 
            // lstProductSuggestions
            // 
            lstProductSuggestions.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lstProductSuggestions.BackColor = Color.White;
            lstProductSuggestions.BorderStyle = BorderStyle.FixedSingle;
            lstProductSuggestions.Font = new Font("Segoe UI", 9.5F);
            lstProductSuggestions.ForeColor = Color.FromArgb(27, 36, 48);
            lstProductSuggestions.IntegralHeight = false;
            lstProductSuggestions.Location = new Point(230, 165);
            lstProductSuggestions.Name = "lstProductSuggestions";
            lstProductSuggestions.Size = new Size(812, 145);
            lstProductSuggestions.TabIndex = 3;
            lstProductSuggestions.Visible = false;

            // 
            // lblCartCount
            // 
            lblCartCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCartCount.AutoSize = true;
            lblCartCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCartCount.ForeColor = Color.FromArgb(100, 116, 139);
            lblCartCount.Location = new Point(1145, 174);
            lblCartCount.Name = "lblCartCount";
            lblCartCount.Text = "0 items";

            // 
            // dtgCart
            // 
            dtgCart.AllowUserToAddRows = false;
            dtgCart.AllowUserToDeleteRows = false;
            dtgCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtgCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgCart.BackgroundColor = Color.White;
            dtgCart.BorderStyle = BorderStyle.FixedSingle;
            dtgCart.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dtgCart.ColumnHeadersHeight = 40;
            dtgCart.GridColor = Color.FromArgb(226, 232, 240);
            dtgCart.Location = new Point(24, 198);
            dtgCart.MultiSelect = false;
            dtgCart.Name = "dtgCart";
            dtgCart.ReadOnly = false;
            dtgCart.RowHeadersVisible = false;
            dtgCart.RowTemplate.Height = 42;
            dtgCart.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dtgCart.Size = new Size(1190, 751);
            dtgCart.TabIndex = 4;

            // 
            // pnlSummaryPanel
            // 
            pnlSummaryPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlSummaryPanel.BackColor = Color.FromArgb(27, 36, 48);
            pnlSummaryPanel.Controls.Add(btnClearCart);
            pnlSummaryPanel.Controls.Add(btnCompleteSale);
            pnlSummaryPanel.Controls.Add(lblChangeValue);
            pnlSummaryPanel.Controls.Add(lblChangeTitle);
            pnlSummaryPanel.Controls.Add(numPayment);
            pnlSummaryPanel.Controls.Add(lblPayment);
            pnlSummaryPanel.Controls.Add(pnlGrandTotalBox);
            pnlSummaryPanel.Controls.Add(lblDiscountAmount);
            pnlSummaryPanel.Controls.Add(lblDiscountTitle);
            pnlSummaryPanel.Controls.Add(numDiscountPercent);
            pnlSummaryPanel.Controls.Add(lblDiscountPercentTitle);
            pnlSummaryPanel.Controls.Add(lblSubTotalValue);
            pnlSummaryPanel.Controls.Add(lblSubTotalTitle);
            pnlSummaryPanel.Controls.Add(lblSummaryHeader);
            pnlSummaryPanel.Location = new Point(1252, 0);
            pnlSummaryPanel.Name = "pnlSummaryPanel";
            pnlSummaryPanel.Size = new Size(388, 973);
            pnlSummaryPanel.TabIndex = 1;

            // 
            // lblSummaryHeader
            // 
            lblSummaryHeader.AutoSize = true;
            lblSummaryHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSummaryHeader.ForeColor = Color.White;
            lblSummaryHeader.Location = new Point(24, 24);
            lblSummaryHeader.Name = "lblSummaryHeader";
            lblSummaryHeader.Text = "Order Summary";

            // 
            // lblSubTotalTitle
            // 
            lblSubTotalTitle.AutoSize = true;
            lblSubTotalTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSubTotalTitle.ForeColor = Color.FromArgb(203, 213, 225);
            lblSubTotalTitle.Location = new Point(24, 84);
            lblSubTotalTitle.Name = "lblSubTotalTitle";
            lblSubTotalTitle.Text = "SubTotal";

            // 
            // lblSubTotalValue
            // 
            lblSubTotalValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSubTotalValue.AutoSize = true;
            lblSubTotalValue.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSubTotalValue.ForeColor = Color.White;
            lblSubTotalValue.Location = new Point(268, 84);
            lblSubTotalValue.Name = "lblSubTotalValue";
            lblSubTotalValue.Text = "₱0.00";

            // 
            // lblDiscountPercentTitle
            // 
            lblDiscountPercentTitle.AutoSize = true;
            lblDiscountPercentTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDiscountPercentTitle.ForeColor = Color.FromArgb(203, 213, 225);
            lblDiscountPercentTitle.Location = new Point(24, 132);
            lblDiscountPercentTitle.Name = "lblDiscountPercentTitle";
            lblDiscountPercentTitle.Text = "Discount %";

            // 
            // numDiscountPercent
            // 
            numDiscountPercent.DecimalPlaces = 2;
            numDiscountPercent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            numDiscountPercent.Location = new Point(244, 128);
            numDiscountPercent.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numDiscountPercent.Name = "numDiscountPercent";
            numDiscountPercent.Size = new Size(120, 29);
            numDiscountPercent.TabIndex = 5;

            // 
            // lblDiscountTitle
            // 
            lblDiscountTitle.AutoSize = true;
            lblDiscountTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDiscountTitle.ForeColor = Color.FromArgb(203, 213, 225);
            lblDiscountTitle.Location = new Point(24, 180);
            lblDiscountTitle.Name = "lblDiscountTitle";
            lblDiscountTitle.Text = "Discount";

            // 
            // lblDiscountAmount
            // 
            lblDiscountAmount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDiscountAmount.AutoSize = true;
            lblDiscountAmount.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDiscountAmount.ForeColor = Color.FromArgb(248, 113, 113);
            lblDiscountAmount.Location = new Point(268, 180);
            lblDiscountAmount.Name = "lblDiscountAmount";
            lblDiscountAmount.Text = "₱0.00";

            // 
            // pnlGrandTotalBox
            // 
            pnlGrandTotalBox.BackColor = Color.White;
            pnlGrandTotalBox.Controls.Add(lblGrandTotalValue);
            pnlGrandTotalBox.Controls.Add(lblGrandTotalTitle);
            pnlGrandTotalBox.Location = new Point(24, 232);
            pnlGrandTotalBox.Name = "pnlGrandTotalBox";
            pnlGrandTotalBox.Size = new Size(340, 126);
            pnlGrandTotalBox.TabIndex = 6;

            // 
            // lblGrandTotalTitle
            // 
            lblGrandTotalTitle.AutoSize = true;
            lblGrandTotalTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblGrandTotalTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblGrandTotalTitle.Location = new Point(16, 12);
            lblGrandTotalTitle.Name = "lblGrandTotalTitle";
            lblGrandTotalTitle.Text = "GRAND TOTAL";

            // 
            // lblGrandTotalValue
            // 
            lblGrandTotalValue.AutoSize = true;
            lblGrandTotalValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblGrandTotalValue.ForeColor = Color.FromArgb(27, 36, 48);
            lblGrandTotalValue.Location = new Point(14, 48);
            lblGrandTotalValue.Name = "lblGrandTotalValue";
            lblGrandTotalValue.Text = "₱0.00";

            // 
            // lblPayment
            // 
            lblPayment.AutoSize = true;
            lblPayment.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPayment.ForeColor = Color.FromArgb(203, 213, 225);
            lblPayment.Location = new Point(24, 386);
            lblPayment.Name = "lblPayment";
            lblPayment.Text = "Payment (₱)";

            // 
            // lblChangeTitle
            // 
            lblChangeTitle.AutoSize = true;
            lblChangeTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblChangeTitle.ForeColor = Color.FromArgb(203, 213, 225);
            lblChangeTitle.Location = new Point(214, 386);
            lblChangeTitle.Name = "lblChangeTitle";
            lblChangeTitle.Text = "Change";

            // 
            // numPayment
            // 
            numPayment.BackColor = Color.White;
            numPayment.DecimalPlaces = 2;
            numPayment.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            numPayment.ForeColor = Color.FromArgb(27, 36, 48);
            numPayment.Location = new Point(24, 414);
            numPayment.Maximum = new decimal(new int[] { -1530494977, 23283064, 0, 0 });
            numPayment.Name = "numPayment";
            numPayment.Size = new Size(176, 36);
            numPayment.TabIndex = 7;

            // 
            // lblChangeValue
            // 
            lblChangeValue.AutoSize = true;
            lblChangeValue.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblChangeValue.ForeColor = Color.FromArgb(74, 222, 128);
            lblChangeValue.Location = new Point(212, 416);
            lblChangeValue.Name = "lblChangeValue";
            lblChangeValue.Text = "₱0.00";

            // 
            // btnCompleteSale
            // 
            btnCompleteSale.BackColor = Color.FromArgb(22, 101, 52);
            btnCompleteSale.FlatAppearance.BorderSize = 0;
            btnCompleteSale.FlatStyle = FlatStyle.Flat;
            btnCompleteSale.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCompleteSale.ForeColor = Color.White;
            btnCompleteSale.Location = new Point(24, 486);
            btnCompleteSale.Name = "btnCompleteSale";
            btnCompleteSale.Size = new Size(216, 48);
            btnCompleteSale.TabIndex = 8;
            btnCompleteSale.Text = "COMPLETE SALE";
            btnCompleteSale.UseVisualStyleBackColor = false;

            // 
            // btnClearCart
            // 
            btnClearCart.BackColor = Color.White;
            btnClearCart.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.FromArgb(27, 36, 48);
            btnClearCart.Location = new Point(250, 486);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(114, 48);
            btnClearCart.TabIndex = 9;
            btnClearCart.Text = "CLEAR";
            btnClearCart.UseVisualStyleBackColor = false;

            // 
            // ucNewSales
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            Controls.Add(pnlMainCard);
            Name = "ucNewSales";
            Size = new Size(1672, 1001);

            pnlMainCard.ResumeLayout(false);
            pnlLeftCard.ResumeLayout(false);
            pnlLeftCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgCart).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            pnlSummaryPanel.ResumeLayout(false);
            pnlSummaryPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPayment).EndInit();
            pnlGrandTotalBox.ResumeLayout(false);
            pnlGrandTotalBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDiscountPercent).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMainCard;
        private Panel pnlLeftCard;
        private Panel pnlSummaryPanel;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblShiftSales;
        private Button btnReloadList;
        private Button btnPreviewLastReceipt;
        private Label lblCustomer;
        private TextBox txtCustomer;
        private Label lblProductCode;
        private TextBox txtProductCode;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private ListBox lstProductSuggestions;
        private Label lblCartCount;
        private DataGridView dtgCart;
        private Label lblSummaryHeader;
        private Label lblSubTotalTitle;
        private Label lblSubTotalValue;
        private Label lblDiscountPercentTitle;
        private NumericUpDown numDiscountPercent;
        private Label lblDiscountTitle;
        private Label lblDiscountAmount;
        private Panel pnlGrandTotalBox;
        private Label lblGrandTotalTitle;
        private Label lblGrandTotalValue;
        private Label lblPayment;
        private Label lblChangeTitle;
        private NumericUpDown numPayment;
        private Label lblChangeValue;
        private Button btnCompleteSale;
        private Button btnClearCart;
    }
}