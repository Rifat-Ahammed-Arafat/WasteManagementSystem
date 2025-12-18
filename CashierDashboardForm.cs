using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WasteManagementSystem
{
    public partial class CashierDashboardForm : Form
    {
        public CashierDashboardForm()
        {
            InitializeComponent();
            DisplayTotalPrice();
            LoadOrdersData();
        }
        private void LoadOrdersData()
        {
            string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";
            string query = "SELECT ORDER_ID, PRODUCT_ID, PRODUCT_NAME, CREATED_FROM, PRICE, QUANTITY FROM [dbo].[ORDERS]";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        
                        dataGridView1.DataSource = dataTable;

                        
                        dataGridView1.Columns["ORDER_ID"].HeaderText = "Order ID";
                        dataGridView1.Columns["PRODUCT_ID"].HeaderText = "Product ID";
                        dataGridView1.Columns["PRODUCT_NAME"].HeaderText = "Product Name";
                        dataGridView1.Columns["CREATED_FROM"].HeaderText = "Created From";
                        dataGridView1.Columns["PRICE"].HeaderText = "Price";
                        dataGridView1.Columns["QUANTITY"].HeaderText = "Quantity";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading orders data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProductManagementForm form = new ProductManagementForm();
            form.ShowDialog();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to log out?",
                    "Logout Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        
                        CashierLoginForm loginForm = new CashierLoginForm();
                        this.Hide(); 
                        loginForm.ShowDialog();
                        this.Close(); 
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred during logout: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    
                    return;
                }
            }
        }
        private void DisplayTotalPrice()
        {
            string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

            
            string query = "SELECT SUM(PRICE * QUANTITY) AS totalPrice FROM [dbo].[ORDERS]";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            decimal totalPrice = Convert.ToDecimal(result);

                            
                            labelPrice.Text = $" {totalPrice:C2}"; 
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving product price: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            CashierLoginForm form = new CashierLoginForm();
            form.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            PointOfSaleForm form = new PointOfSaleForm();
            form.ShowDialog();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
