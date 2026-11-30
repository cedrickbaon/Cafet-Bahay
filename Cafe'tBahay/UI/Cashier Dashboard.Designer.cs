using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    partial class CashierDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel pnlCashier;

        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCashierInfo;
        private System.Windows.Forms.Label lblDateTime;

        private System.Windows.Forms.Button btnNewSale;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            lblLogo = new Label();
            lblSubtitle = new Label();
            btnNewSale = new Button();
            btnSearch = new Button();
            btnLogout = new Button();
            panelHeader = new Panel();
            lblTitle = new Label();
            lblCashierInfo = new Label();
            lblDateTime = new Label();
            pnlCashier = new Panel();

            panelSidebar.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();

            // 
            // panelSidebar
            // 
            panelSidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panelSidebar.BackColor = Color.FromArgb(45, 45, 45);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(lblSubtitle);
            panelSidebar.Controls.Add(btnNewSale);
            panelSidebar.Controls.Add(btnSearch);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(225, 1057);
            panelSidebar.TabIndex = 0;

            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(22, 36);
            lblLogo.Name = "lblLogo";
            lblLogo.Text = "CAFÉ'T BAHAY";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.White;
            lblSubtitle.Location = new Point(22, 74);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Cashier POS System";

            // 
            // btnNewSale
            // 
            btnNewSale.BackColor = Color.FromArgb(64, 64, 64);
            btnNewSale.FlatStyle = FlatStyle.Flat;
            btnNewSale.ForeColor = Color.White;
            btnNewSale.Location = new Point(22, 130);
            btnNewSale.Name = "btnNewSale";
            btnNewSale.Size = new Size(180, 38);
            btnNewSale.TabIndex = 0;
            btnNewSale.Text = "New Sale";
            btnNewSale.UseVisualStyleBackColor = false;
            btnNewSale.Click += btnNewSale_Click;

            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(64, 64, 64);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(22, 182);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(180, 38);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Product Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.BackColor = Color.DarkRed;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(22, 995);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(180, 38);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // 
            // panelHeader
            // 
            panelHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelHeader.BackColor = SystemColors.Control;
            panelHeader.Controls.Add(lblDateTime);
            panelHeader.Controls.Add(lblCashierInfo);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Location = new Point(225, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1476, 68);
            panelHeader.TabIndex = 1;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Cashier Dashboard";

            // 
            // lblCashierInfo
            // 
            lblCashierInfo.AutoSize = true;
            lblCashierInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblCashierInfo.Location = new Point(22, 40);
            lblCashierInfo.Name = "lblCashierInfo";
            lblCashierInfo.Text = "Cashier (CASHIER)";

            // 
            // lblDateTime
            // 
            lblDateTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDateTime.AutoSize = true;
            lblDateTime.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDateTime.Location = new Point(1220, 24);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Text = "";

            // 
            // pnlCashier
            // 
            pnlCashier.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlCashier.BackColor = SystemColors.ButtonHighlight;
            pnlCashier.Location = new Point(225, 68);
            pnlCashier.Name = "pnlCashier";
            pnlCashier.Size = new Size(1476, 989);
            pnlCashier.TabIndex = 2;

            // 
            // CashierDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1701, 1057);
            Controls.Add(pnlCashier);
            Controls.Add(panelHeader);
            Controls.Add(panelSidebar);
            Name = "CashierDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Café't Bahay | Cashier Dashboard";
            WindowState = FormWindowState.Maximized;

            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }
    }
}