using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WasteManagementSystem
{
    public partial class AdminDashboardForm : Form
    {


        public AdminDashboardForm()
        {
           InitializeComponent();
            DisplayTotalPrice();
            LoadDataIntoDataGridView();
            LoadDataIntoDataGridView1();
        }

        private void LoadDataIntoDataGridView()
        {
            try
            {
                
                string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

             
                string query = @"SELECT [SUBSCRIPTION_ID], [USERNAME], [SUBMISSION_DATE], [WASTE_TYPE], [CLEANING]
                                 FROM [dbo].[RequestFromPremium]";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                   
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

               
                    dataGridView2.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDataIntoDataGridView1()
        {
            try
            {
              
                string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

                
                string query = @"SELECT [SUBSCRIPTION_ID], [USERNAME], [SUBMISSION_DATE], [WASTE_ID]
                                 FROM [dbo].[RequestFromStandard]";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

              
                    dataGridView1.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            UserManagementForm form10 = new UserManagementForm();
            form10.ShowDialog();

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            OrderViewForm form10 = new OrderViewForm();
            form10.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdminLoginForm form10 = new AdminLoginForm();
            form10.ShowDialog();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click_1(object sender, EventArgs e)
        {
            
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

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
