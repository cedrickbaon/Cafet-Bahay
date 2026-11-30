using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    public partial class UcProductMaintenance : UserControl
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
            btnClearSearch = new Button();
            btnAddProduct = new Button();
            dtgProducts = new DataGridView();
            colProductId = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colSupplier = new DataGridViewTextBoxColumn();
            colSize = new DataGridViewTextBoxColumn();
            colUnit = new DataGridViewTextBoxColumn();
            colPackSize = new DataGridViewTextBoxColumn();
            colCostPrice = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colStock = new DataGridViewTextBoxColumn();
            colReorder = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colEditAction = new DataGridViewButtonColumn();

            pnlMainCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgProducts).BeginInit();
            SuspendLayout();

            // 
            // pnlMainCard
            // 
            pnlMainCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMainCard.BackColor = Color.White;
            pnlMainCard.Controls.Add(dtgProducts);
            pnlMainCard.Controls.Add(btnAddProduct);
            pnlMainCard.Controls.Add(btnClearSearch);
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
            lblTitle.Size = new Size(232, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Product Maintenance";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(22, 50);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(495, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Each size/variant is its own row (e.g., Paper Cup 12oz and Paper Cup 16oz). Decimals supported for kg/L stock.";

            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.Location = new Point(845, 24);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search product, size, unit, status...";
            txtSearch.Size = new Size(255, 24);
            txtSearch.TabIndex = 2;

            // 
            // btnClearSearch
            // 
            btnClearSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearSearch.BackColor = Color.White;
            btnClearSearch.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnClearSearch.FlatStyle = FlatStyle.Flat;
            btnClearSearch.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            btnClearSearch.ForeColor = Color.FromArgb(31, 41, 55);
            btnClearSearch.Location = new Point(1108, 22);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(76, 28);
            btnClearSearch.TabIndex = 3;
            btnClearSearch.Text = "Clear";
            btnClearSearch.UseVisualStyleBackColor = false;

            // 
            // btnAddProduct
            // 
            btnAddProduct.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddProduct.BackColor = Color.FromArgb(20, 28, 43);
            btnAddProduct.FlatAppearance.BorderSize = 0;
            btnAddProduct.FlatStyle = FlatStyle.Flat;
            btnAddProduct.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            btnAddProduct.ForeColor = Color.White;
            btnAddProduct.Location = new Point(1192, 22);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(140, 28);
            btnAddProduct.TabIndex = 4;
            btnAddProduct.Text = "+ Add Product";
            btnAddProduct.UseVisualStyleBackColor = false;

            // 
            // dtgProducts
            // 
            dtgProducts.AllowUserToAddRows = false;
            dtgProducts.AllowUserToDeleteRows = false;
            dtgProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dtgProducts.AutoGenerateColumns = false;
            dtgProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgProducts.Columns.AddRange(new DataGridViewColumn[]
            {
                colProductId,
                colProductName,
                colCategory,
                colSupplier,
                colSize,
                colUnit,
                colPackSize,
                colCostPrice,
                colPrice,
                colStock,
                colReorder,
                colStatus,
                colEditAction
            });
            dtgProducts.Location = new Point(20, 86);
            dtgProducts.MultiSelect = false;
            dtgProducts.Name = "dtgProducts";
            dtgProducts.ReadOnly = true;
            dtgProducts.RowHeadersVisible = false;
            dtgProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgProducts.Size = new Size(1310, 654);
            dtgProducts.TabIndex = 5;

            colProductId.DataPropertyName = "Id";
            colProductId.FillWeight = 50F;
            colProductId.HeaderText = "ID";
            colProductId.Name = "colProductId";
            colProductId.ReadOnly = true;

            colProductName.DataPropertyName = "Name";
            colProductName.FillWeight = 140F;
            colProductName.HeaderText = "Name";
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;

            colCategory.DataPropertyName = "CategoryName";
            colCategory.FillWeight = 115F;
            colCategory.HeaderText = "Category";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;

            colSupplier.DataPropertyName = "SupplierName";
            colSupplier.FillWeight = 130F;
            colSupplier.HeaderText = "Supplier";
            colSupplier.Name = "colSupplier";
            colSupplier.ReadOnly = true;

            colSize.DataPropertyName = "Size";
            colSize.FillWeight = 80F;
            colSize.HeaderText = "Size";
            colSize.Name = "colSize";
            colSize.ReadOnly = true;

            colUnit.DataPropertyName = "Unit";
            colUnit.FillWeight = 65F;
            colUnit.HeaderText = "Unit";
            colUnit.Name = "colUnit";
            colUnit.ReadOnly = true;

            colPackSize.DataPropertyName = "PackSize";
            colPackSize.FillWeight = 110F;
            colPackSize.HeaderText = "Pack Size";
            colPackSize.Name = "colPackSize";
            colPackSize.ReadOnly = true;

            colCostPrice.DataPropertyName = "CostPrice";
            colCostPrice.DefaultCellStyle = new DataGridViewCellStyle { Format = "₱#,##0.00" };
            colCostPrice.FillWeight = 95F;
            colCostPrice.HeaderText = "Cost Price (₱)";
            colCostPrice.Name = "colCostPrice";
            colCostPrice.ReadOnly = true;

            colPrice.DataPropertyName = "Price";
            colPrice.DefaultCellStyle = new DataGridViewCellStyle { Format = "₱#,##0.00" };
            colPrice.FillWeight = 95F;
            colPrice.HeaderText = "Selling Price (₱)";
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;

            colStock.DataPropertyName = "StockQuantity";
            colStock.FillWeight = 85F;
            colStock.HeaderText = "Stock";
            colStock.Name = "colStock";
            colStock.ReadOnly = true;

            colReorder.DataPropertyName = "ReorderLevel";
            colReorder.FillWeight = 85F;
            colReorder.HeaderText = "Reorder";
            colReorder.Name = "colReorder";
            colReorder.ReadOnly = true;

            colStatus.DataPropertyName = "Status";
            colStatus.FillWeight = 75F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;

            colEditAction.FillWeight = 65F;
            colEditAction.HeaderText = "Edit";
            colEditAction.Name = "colEditAction";
            colEditAction.ReadOnly = true;
            colEditAction.Text = "Edit";
            colEditAction.UseColumnTextForButtonValue = true;

            // 
            // UcProductMaintenance
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(pnlMainCard);
            Name = "UcProductMaintenance";
            Size = new Size(1400, 800);

            pnlMainCard.ResumeLayout(false);
            pnlMainCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMainCard;
        private Label lblTitle;
        private Label lblSubtitle;
        private TextBox txtSearch;
        private Button btnClearSearch;
        private Button btnAddProduct;
        private DataGridView dtgProducts;
        private DataGridViewTextBoxColumn colProductId;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colSupplier;
        private DataGridViewTextBoxColumn colSize;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colPackSize;
        private DataGridViewTextBoxColumn colCostPrice;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colStock;
        private DataGridViewTextBoxColumn colReorder;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewButtonColumn colEditAction;
    }
}