using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;

namespace Talabat
{
    public partial class OrderManagement : Form
    {

        string ordb = "Data source=orcl;User Id=TALABAT;Password=Talabat123;";

        OracleConnection conn;
        OracleDataAdapter da;
        DataSet ds;


        public OrderManagement()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            conn = new OracleConnection(ordb);
            conn.Open();

            txtOrderCustomerID.Focus();

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OracleCommandBuilder builder = new OracleCommandBuilder(da);

            da.Update(ds);

            MessageBox.Show("Changes updated successfully");
        }

        private void btnLoadOrders_Click(object sender, EventArgs e)
        {
            da = new OracleDataAdapter(
                "SELECT ORDER_ID, CUSTOMER_ID, RESTAURANT_ID, ORDER_DATE, " +
                "TOTAL_AMOUNT, ORDER_STATUS, DELIVERY_ADDRESS " +
                "FROM ORDERS " +
                "WHERE CUSTOMER_ID = :id",
                conn);

            da.SelectCommand.Parameters.Add(
                "id",
                OracleDbType.Decimal).Value =
                Convert.ToDecimal(txtOrderCustomerID.Text);

            ds = new DataSet();

            da.Fill(ds);

            dgvOrders.DataSource = ds.Tables[0];
        }
    }
}
