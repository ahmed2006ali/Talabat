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
    public partial class Form1 : Form
    {
        
        string ordb = "Data source=orcl;User Id=TALABAT;Password=Talabat123;";
        OracleConnection conn;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            conn = new OracleConnection(ordb);
            conn.Open();

            txtCustomerID.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            OracleCommand cmd = new OracleCommand();

            cmd.Connection = conn;

            cmd.CommandText =
                "SELECT FULL_NAME, PHONE, EMAIL, ADDRESS " +
                "FROM CUSTOMERS " +
                "WHERE CUSTOMER_ID = :id";

            cmd.Parameters.Add("id", txtCustomerID.Text);

            OracleDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtName.Text = dr["FULL_NAME"].ToString();
                txtPhone.Text = dr["PHONE"].ToString();
                txtEmail.Text = dr["EMAIL"].ToString();
                txtAddress.Text = dr["ADDRESS"].ToString();
            }
            else
            {
                MessageBox.Show("Customer not found");
            }

            dr.Close();
        }

        private void txtCustomerID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddress_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            OracleCommand cmd = new OracleCommand();

            cmd.Connection = conn;

            cmd.CommandText =
                "INSERT INTO CUSTOMERS " +
                "(CUSTOMER_ID, FULL_NAME, PHONE, EMAIL, ADDRESS, PASSWORD) " +
                "VALUES " +
                "((SELECT NVL(MAX(CUSTOMER_ID), 0) + 1 FROM CUSTOMERS), " +
                ":name, :phone, :email, :address, :password)";

            cmd.Parameters.Add("name", txtAddName.Text);
            cmd.Parameters.Add("phone", txtAddPhone.Text);
            cmd.Parameters.Add("email", txtAddEmail.Text);
            cmd.Parameters.Add("address", txtAddAddress.Text);
            cmd.Parameters.Add("password", txtAddPassword.Text);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Customer added successfully");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OracleCommand cmd = new OracleCommand();

            cmd.Connection = conn;

            cmd.CommandText = "GET_CUSTOMER_BY_ID";

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("P_CUSTOMER_ID", OracleDbType.Decimal).Value =
                Convert.ToDecimal(txtCustomerID.Text);

            cmd.Parameters.Add("P_FULL_NAME", OracleDbType.Varchar2, 100).Direction =
                ParameterDirection.Output;

            cmd.Parameters.Add("P_PHONE", OracleDbType.Varchar2, 20).Direction =
                ParameterDirection.Output;

            cmd.Parameters.Add("P_EMAIL", OracleDbType.Varchar2, 100).Direction =
                ParameterDirection.Output;

            cmd.Parameters.Add("P_ADDRESS", OracleDbType.Varchar2, 200).Direction =
                ParameterDirection.Output;

            cmd.ExecuteNonQuery();

            txtName.Text = cmd.Parameters["P_FULL_NAME"].Value.ToString();
            txtPhone.Text = cmd.Parameters["P_PHONE"].Value.ToString();
            txtEmail.Text = cmd.Parameters["P_EMAIL"].Value.ToString();
            txtAddress.Text = cmd.Parameters["P_ADDRESS"].Value.ToString();
        }

        private void btnViewOrders_Click(object sender, EventArgs e)
        {
            OracleCommand cmd = new OracleCommand();

            cmd.Connection = conn;

            cmd.CommandText = "GET_ORDERS_BY_CUSTOMER";

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("P_CUSTOMER_ID", OracleDbType.Decimal).Value =
                Convert.ToDecimal(txtCustomerID.Text);

            cmd.Parameters.Add("P_RESULT", OracleDbType.RefCursor).Direction =
                ParameterDirection.Output;

            OracleDataAdapter da = new OracleDataAdapter(cmd);

            DataSet ds = new DataSet();

            da.Fill(ds);

            dgvOrders.DataSource = ds.Tables[0];
        }

        private void btnOpenOrders_Click(object sender, EventArgs e)
        {
            OrderManagement form2 = new OrderManagement();
            form2.Show();
        }

        private void btnCustomerOrdersReport_Click(object sender, EventArgs e)
        {
            try
            {
                OracleCommand cmd = new OracleCommand();

                cmd.Connection = conn;

                cmd.CommandText = "GET_ORDERS_BY_CUSTOMER";

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("P_CUSTOMER_ID", OracleDbType.Decimal).Value =
                    Convert.ToDecimal(txtCustomerID.Text);

                cmd.Parameters.Add("P_RESULT", OracleDbType.RefCursor).Direction =
                    ParameterDirection.Output;

                OracleDataAdapter da = new OracleDataAdapter(cmd);

                DataSet ds = new DataSet();

                da.Fill(ds);
                if (ds.Tables.Count > 0)
                {
                    ds.Tables[0].TableName = "Oracle";
                    ds.DataSetName = "DataSet1";
                }

                CustomerOrdersReportForm rptForm = new CustomerOrdersReportForm(ds, txtCustomerID.Text);
                rptForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report data: " + ex.Message);
            }
        }

        private void btnRestaurantSalesReport_Click(object sender, EventArgs e)
        {
            try
            {
                RestaurantIdInputForm inputForm = new RestaurantIdInputForm();
                string input = null;
                if (inputForm.ShowDialog(this) == System.Windows.Forms.DialogResult.OK)
                {
                    input = inputForm.RestaurantId;
                }

                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;

                if (string.IsNullOrWhiteSpace(input))
                {
                    cmd.CommandText = "SELECT ORDER_ID, CUSTOMER_ID, RESTAURANT_ID, ORDER_DATE, TOTAL_AMOUNT, ORDER_STATUS, DELIVERY_ADDRESS FROM ORDERS";
                    cmd.CommandType = CommandType.Text;
                }
                else
                {
                    cmd.CommandText = "SELECT ORDER_ID, CUSTOMER_ID, RESTAURANT_ID, ORDER_DATE, TOTAL_AMOUNT, ORDER_STATUS, DELIVERY_ADDRESS FROM ORDERS WHERE RESTAURANT_ID = :rid";
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add("rid", OracleDbType.Decimal).Value = Convert.ToDecimal(input);
                }

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                int restaurantId = 0;
                if (!string.IsNullOrWhiteSpace(input))
                {
                    int.TryParse(input, out restaurantId);
                }

                RestaurantSalesReportForm rptForm = new RestaurantSalesReportForm(ds, restaurantId);
                rptForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading restaurant report data: " + ex.Message);
            }
        }
    }
}
