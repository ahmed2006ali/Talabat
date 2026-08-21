using System;
using System.Data;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace Talabat
{
    public partial class RestaurantSalesReportForm : Form
    {
        public RestaurantSalesReportForm(DataSet ds, int restaurantId)
        {
            InitializeComponent();

            try
            {
                ReportDocument rd = new ReportDocument();
                rd.Load(System.IO.Path.Combine(Application.StartupPath, "RestaurantSalesReport.rpt"));
                rd.SetDataSource(ds);

                rd.SetParameterValue("RestaurantID", restaurantId);

                crystalReportViewer1.ReportSource = rd;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load RestaurantSalesReport.rpt: " + ex.Message);
            }
        }
    }
}