using System;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;

namespace UI
{
    public partial class CashierDashboard : Form
    {
        private readonly System.Windows.Forms.Timer _clockTimer;

        public CashierDashboard()
        {
            InitializeComponent();
            LoadCashierHeaderInfo();

            _clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _clockTimer.Tick += (s, e) => UpdateDateTimeLabel();
            _clockTimer.Start();
            UpdateDateTimeLabel();

            SetActiveNavButton(btnNewSale);
            lblTitle.Text = "Cashier Dashboard • New Sale";
            ShowPage(new ucNewSales());
        }

        private void LoadCashierHeaderInfo()
        {
            string cashierName = "Cashier";
            string role = "CASHIER";

            try
            {
                PropertyInfo sessProp = typeof(AppServices).GetProperty("Session");
                object session = sessProp?.GetValue(null);
                if (session != null)
                {
                    foreach (string nameProp in new[] { "FullName", "Username", "UserName", "Name" })
                    {
                        var p = session.GetType().GetProperty(nameProp);
                        if (p != null)
                        {
                            object val = p.GetValue(session);
                            if (val != null && !string.IsNullOrWhiteSpace(val.ToString()))
                            {
                                cashierName = val.ToString();
                                break;
                            }
                        }
                    }

                    foreach (string roleProp in new[] { "Role", "UserRole", "CurrentRole" })
                    {
                        var p = session.GetType().GetProperty(roleProp);
                        if (p != null)
                        {
                            object val = p.GetValue(session);
                            if (val != null && !string.IsNullOrWhiteSpace(val.ToString()))
                            {
                                role = val.ToString().ToUpperInvariant();
                                break;
                            }
                        }
                    }
                }
            }
            catch
            {
                // Keep default labels if session properties differ
            }

            lblCashierInfo.Text = $"{cashierName} ({role})";
        }

        private void UpdateDateTimeLabel()
        {
            lblDateTime.Text = DateTime.Now.ToString("MMM dd, yyyy • hh:mm:ss tt", CultureInfo.InvariantCulture);
        }

        private void SetActiveNavButton(Button activeBtn)
        {
            btnNewSale.BackColor = activeBtn == btnNewSale
                ? Color.FromArgb(96, 96, 96)
                : Color.FromArgb(64, 64, 64);

            btnSearch.BackColor = activeBtn == btnSearch
                ? Color.FromArgb(96, 96, 96)
                : Color.FromArgb(64, 64, 64);
        }

        private void ShowPage(UserControl page)
        {
            pnlCashier.Controls.Clear();

            page.Dock = DockStyle.Fill;
            pnlCashier.Controls.Add(page);

            page.Show();
        }

        private void btnNewSale_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnNewSale);
            lblTitle.Text = "Cashier Dashboard • New Sale";
            ShowPage(new ucNewSales());
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnSearch);
            lblTitle.Text = "Cashier Dashboard • Product Search";
            ShowPage(new ucProductSearch());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _clockTimer?.Stop();
            this.Close();
        }
    }
}