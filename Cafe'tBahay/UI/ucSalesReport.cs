using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;


namespace UI
{
    public partial class ucSalesReport : UserControl
    {
        public ucSalesReport()
        {
            InitializeComponent();
            dtpFromDate.Value = DateTime.Today.AddDays(-30);
            dtpToDate.Value = DateTime.Today;

            ConfigureGrids();
            btnFilter.Click += (s, e) => UiToolkit.Safe(LoadSalesReport);
            dtgTransactions.CellContentClick += DtgTransactions_CellContentClick;

            UiToolkit.Safe(LoadSalesReport);
        }

        private void ConfigureGrids()
        {
            dtgTransactions.AutoGenerateColumns = false;
            dtgTransactions.ReadOnly = true;
            dtgTransactions.Columns.Clear();
            dtgTransactions.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "colReceiptNo", HeaderText = "Receipt No.", DataPropertyName = "ReceiptNo", ReadOnly = true, FillWeight = 150F },
                new DataGridViewTextBoxColumn { Name = "colDate", HeaderText = "Date", DataPropertyName = "Date", ReadOnly = true, FillWeight = 135F },
                new DataGridViewTextBoxColumn { Name = "colCashier", HeaderText = "Cashier", DataPropertyName = "Cashier", ReadOnly = true, FillWeight = 150F },
                new DataGridViewTextBoxColumn
                {
                    Name = "colTotal",
                    HeaderText = "Total (₱)",
                    DataPropertyName = "Total",
                    ReadOnly = true,
                    FillWeight = 115F,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "₱#,##0.00" }
                },
                new DataGridViewTextBoxColumn { Name = "colStatus", HeaderText = "Status", DataPropertyName = "Status", ReadOnly = true, FillWeight = 100F }
            });

            if (IsCurrentUserAdmin())
            {
                dtgTransactions.Columns.Add(new DataGridViewButtonColumn
                {
                    Name = "colVoidAction",
                    HeaderText = "Admin Action",
                    ReadOnly = true,
                    Text = "Void Sale",
                    UseColumnTextForButtonValue = true,
                    FillWeight = 105F
                });
            }

            dtgTopProducts.AutoGenerateColumns = false;
            dtgTopProducts.ReadOnly = true;
            dtgTopProducts.Columns.Clear();
            dtgTopProducts.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "colProduct", HeaderText = "Product", DataPropertyName = "Product", ReadOnly = true, FillWeight = 180F },
                new DataGridViewTextBoxColumn { Name = "colSold", HeaderText = "Sold", DataPropertyName = "Sold", ReadOnly = true, FillWeight = 75F },
                new DataGridViewTextBoxColumn
                {
                    Name = "colRevenue",
                    HeaderText = "Revenue",
                    DataPropertyName = "Revenue",
                    ReadOnly = true,
                    FillWeight = 105F,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "₱#,##0.00" }
                }
            });
        }

        private void LoadSalesReport()
        {
            if (dtpFromDate.Value.Date > dtpToDate.Value.Date)
                throw new ArgumentException("End date must not be before start date.");

            TimeZoneInfo tz;
            try { tz = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time"); }
            catch (TimeZoneNotFoundException) { tz = TimeZoneInfo.Local; }

            DateTime fromUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(dtpFromDate.Value.Date, DateTimeKind.Unspecified), tz);
            DateTime toUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(dtpToDate.Value.Date.AddDays(1), DateTimeKind.Unspecified), tz);

            DataTable salesTable = AppServices.Reports.Sales(fromUtc, toUtc);
            dtgTransactions.DataSource = salesTable;
            dtgTransactions.ClearSelection();

            decimal completedTotal = 0m;
            int completedCount = 0;
            int voidedCount = 0;

            if (salesTable != null)
            {
                foreach (DataRow row in salesTable.Rows)
                {
                    string status = HasColumn(row, "Status") ? Convert.ToString(row["Status"]) : "Completed";
                    bool isVoided = string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase) ||
                                    string.Equals(status, "Void", StringComparison.OrdinalIgnoreCase);

                    if (isVoided)
                    {
                        voidedCount++;
                    }
                    else
                    {
                        completedCount++;
                        if (HasColumn(row, "Total") && row["Total"] != DBNull.Value)
                            completedTotal += Convert.ToDecimal(row["Total"]);
                    }
                }
            }

            lblTotalSalesValue.Text = $"₱{completedTotal:N2}";
            lblCompletedValue.Text = completedCount.ToString();
            lblVoidedValue.Text = voidedCount.ToString();

            LoadTopSellingProducts(fromUtc, toUtc);
        }

        private void LoadTopSellingProducts(DateTime fromUtc, DateTime toUtc)
        {
            DataTable topTable = null;
            object reportsService = AppServices.Reports;
            if (reportsService != null)
            {
                MethodInfo topMethod = reportsService.GetType().GetMethod("TopSellingProducts")
                    ?? reportsService.GetType().GetMethod("TopProducts");
                if (topMethod != null && topMethod.GetParameters().Length == 2)
                {
                    topTable = topMethod.Invoke(reportsService, new object[] { fromUtc, toUtc }) as DataTable;
                }
            }

            dtgTopProducts.DataSource = topTable;
            dtgTopProducts.ClearSelection();
        }

        private void DtgTransactions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !IsCurrentUserAdmin()) return;
            if (dtgTransactions.Columns[e.ColumnIndex].Name != "colVoidAction") return;
            if (!(dtgTransactions.Rows[e.RowIndex].DataBoundItem is DataRowView rowView)) return;

            string receiptNo = HasColumn(rowView.Row, "ReceiptNo") ? Convert.ToString(rowView["ReceiptNo"]) : "";
            string status = HasColumn(rowView.Row, "Status") ? Convert.ToString(rowView["Status"]) : "Completed";

            if (string.Equals(status, "Voided", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, "This sale is already voided.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(this, $"Void receipt {receiptNo}?", "Confirm Void Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            UiToolkit.Safe(() =>
            {
                object saleId = HasColumn(rowView.Row, "Id") ? rowView["Id"] : (HasColumn(rowView.Row, "SaleId") ? rowView["SaleId"] : null);
                TryVoidSale(saleId, receiptNo);
                LoadSalesReport();
                UiToolkit.Info("Sale voided.");
            });
        }

        private static void TryVoidSale(object saleId, string receiptNo)
        {
            object appServicesType = typeof(AppServices);
            PropertyInfo salesProp = ((Type)appServicesType).GetProperty("Sales");
            object salesService = salesProp?.GetValue(null);
            if (salesService != null)
            {
                MethodInfo voidMethod = salesService.GetType().GetMethod("VoidSale")
                    ?? salesService.GetType().GetMethod("Void");
                if (voidMethod != null)
                {
                    var parms = voidMethod.GetParameters();
                    if (parms.Length == 1)
                    {
                        object arg = parms[0].ParameterType == typeof(int) && saleId != null && saleId != DBNull.Value
                            ? (object)Convert.ToInt32(saleId)
                            : receiptNo;
                        voidMethod.Invoke(salesService, new[] { arg });
                    }
                }
            }
        }

        private static bool IsCurrentUserAdmin()
        {
            try
            {
                object session = AppServices.Session;
                if (session != null)
                {
                    foreach (string propName in new[] { "Role", "UserRole", "CurrentRole" })
                    {
                        var prop = session.GetType().GetProperty(propName);
                        if (prop != null)
                        {
                            string role = Convert.ToString(prop.GetValue(session));
                            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                                return true;
                        }
                    }
                }
            }
            catch
            {
                // Default to non-admin if session role is not exposed
            }
            return false;
        }

        private static bool HasColumn(DataRow row, string col) =>
            row != null && row.Table != null && row.Table.Columns.Contains(col);
    }
}