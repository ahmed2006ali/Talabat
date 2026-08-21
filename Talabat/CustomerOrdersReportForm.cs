using System;
using System.Data;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;

namespace Talabat
{
    public partial class CustomerOrdersReportForm : Form
    {
        public CustomerOrdersReportForm(DataSet ds, string customerId)
        {
            InitializeComponent();

            try
            {
                ReportDocument rd = new ReportDocument();
                rd.Load(System.IO.Path.Combine(Application.StartupPath, "CustomerOrdersReport.rpt"));
                rd.SetDataSource(ds);

                if (!string.IsNullOrWhiteSpace(customerId))
                {
                    decimal cid;
                    if (decimal.TryParse(customerId, out cid))
                    {
                        try { rd.SetParameterValue("CustomerID", cid); } catch { /* ignore if parameter missing */ }
                    }
                }

                crystalReportViewer1.ReportSource = rd;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load CustomerOrdersReport.rpt: " + ex.Message);
            }
        }
    }
}
