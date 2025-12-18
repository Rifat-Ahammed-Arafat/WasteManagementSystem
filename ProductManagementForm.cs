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
    public partial class ProductManagementForm : Form
    {
        public ProductManagementForm()
        {
            InitializeComponent();
            comboBox1.Items.Add("Plastic");
            comboBox1.Items.Add("Metal");
            comboBox1.Items.Add("Liquid");
            comboBox1.Items.Add("Organic");
            comboBox1.SelectedIndex = 0; 

            
            LoadProductData();

        }

        private void LoadProductData()
        {
            string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";
            string query = "SELECT PRODUCT_ID, PRODUCT_NAME, CREATED_FROM, PRICE, STOCK FROM [dbo].[PRODUCT]";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        
                        dataGridView1.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            CashierDashboardForm form = new CashierDashboardForm();
            form.ShowDialog();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            // Confirm logout
            var result = MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                
                RoleSelectionForm loginForm = new RoleSelectionForm(); 
                loginForm.Show();

                
                this.Close();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            CashierDashboardForm form = new CashierDashboardForm();
            form.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            PointOfSaleForm form = new PointOfSaleForm();
            form.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            
            string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

            // Get values from input fields
            string productName = textBox2.Text;
            string createdFrom = comboBox1.SelectedItem?.ToString(); 
            string priceText = textBox3.Text;
            string stockText = textBox4.Text;

            // Validate input
            if (string.IsNullOrWhiteSpace(productName) || string.IsNullOrWhiteSpace(createdFrom) ||
                string.IsNullOrWhiteSpace(priceText) || string.IsNullOrWhiteSpace(stockText))
            {
                MessageBox.Show("All fields are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price) || !int.TryParse(stockText, out int stock))
            {
                MessageBox.Show("Invalid price or stock value. Please enter valid numeric values.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // SQL query to insert product
            string query = "INSERT INTO [dbo].[PRODUCT] (PRODUCT_NAME, CREATED_FROM, PRICE, STOCK) " +
                           "VALUES (@ProductName, @CreatedFrom, @Price, @Stock)";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameters to prevent SQL injection
                        command.Parameters.AddWithValue("@ProductName", productName);
                        command.Parameters.AddWithValue("@CreatedFrom", createdFrom);
                        command.Parameters.AddWithValue("@Price", price);
                        command.Parameters.AddWithValue("@Stock", stock);

                        // Open the connection and execute the query
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Clear input fields after successful addition
                            textBox2.Clear();
                            textBox3.Clear();
                            textBox4.Clear();
                            comboBox1.SelectedIndex = 0; // Reset to default option

                            // Refresh the DataGridView to display the newly added product
                            LoadProductData();
                        }
                        else
                        {
                            MessageBox.Show("Failed to add the product. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            {
                // Ensure a product is selected in the DataGridView
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a product to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get the selected Product ID from the DataGridView
                int selectedProductId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PRODUCT_ID"].Value);

                // Confirm deletion
                var confirmResult = MessageBox.Show("Are you sure you want to delete this product?",
                                                     "Confirm Deletion",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Question);

                if (confirmResult != DialogResult.Yes)
                    return;

                // Connection string to the SQL Server database
                string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";
                string query = "DELETE FROM [dbo].[PRODUCT] WHERE PRODUCT_ID = @ProductId";

                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            // Add parameter to prevent SQL injection
                            command.Parameters.AddWithValue("@ProductId", selectedProductId);

                            // Open the connection and execute the query
                            connection.Open();
                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Reload the DataGridView to reflect changes
                                LoadProductData();
                            }
                            else
                            {
                                MessageBox.Show("Failed to delete the product. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Create an instance of the new form
            ProductManagementForm newForm = new ProductManagementForm();

            // Show the new form
            newForm.Show();

            // Optionally, hide the current form
            this.Hide(); // Use this.Close() if you want to close the current form
        }

      

        private void button4_Click(object sender, EventArgs e)
        {
            // Connection string to the SQL Server database
            string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

            // Get the search query from the TextBox
            string searchQuery = textBox5.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                MessageBox.Show("Please enter a search term.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // SQL query to search for the product by name
            string query = "SELECT PRODUCT_ID, PRODUCT_NAME, CREATED_FROM, PRICE, STOCK " +
                           "FROM [dbo].[PRODUCT] " +
                           "WHERE PRODUCT_NAME LIKE @SearchQuery";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameter to prevent SQL injection
                        command.Parameters.AddWithValue("@SearchQuery", "%" + searchQuery + "%");

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);

                            // Bind the filtered data to the DataGridView
                            dataGridView1.DataSource = dataTable;

                            if (dataTable.Rows.Count == 0)
                            {
                                MessageBox.Show("No matching products found.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while searching: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonRefresh_Click_Click(object sender, EventArgs e)
        {
            LoadProductData(); // Reuse the method to reload the data
            MessageBox.Show("Data refreshed successfully.", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // Connection string to the SQL Server database
            string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

            // Get values from input fields
            string productIdText = textBox1.Text; // TextBox for PRODUCT_ID
            string productName = textBox2.Text; // TextBox for PRODUCT_NAME
            string createdFrom = comboBox1.SelectedItem?.ToString(); // ComboBox for CREATED_FROM
            string priceText = textBox3.Text; // TextBox for PRICE
            string stockText = textBox4.Text; // TextBox for STOCK

            // Validate input
            if (string.IsNullOrWhiteSpace(productIdText) || string.IsNullOrWhiteSpace(productName) ||
                string.IsNullOrWhiteSpace(createdFrom) || string.IsNullOrWhiteSpace(priceText) ||
                string.IsNullOrWhiteSpace(stockText))
            {
                MessageBox.Show("All fields are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(productIdText, out int productId))
            {
                MessageBox.Show("Invalid Product ID. Please enter a valid numeric value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price) || !int.TryParse(stockText, out int stock))
            {
                MessageBox.Show("Invalid price or stock value. Please enter valid numeric values.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // SQL query to update the product
            string query = "UPDATE [dbo].[PRODUCT] " +
                           "SET PRODUCT_NAME = @ProductName, CREATED_FROM = @CreatedFrom, PRICE = @Price, STOCK = @Stock " +
                           "WHERE PRODUCT_ID = @ProductId";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameters to prevent SQL injection
                        command.Parameters.AddWithValue("@ProductId", productId);
                        command.Parameters.AddWithValue("@ProductName", productName);
                        command.Parameters.AddWithValue("@CreatedFrom", createdFrom);
                        command.Parameters.AddWithValue("@Price", price);
                        command.Parameters.AddWithValue("@Stock", stock);

                        // Open the connection and execute the query
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Reload data in DataGridView
                            LoadProductData();

                            // Clear input fields after successful update
                            textBox1.Clear();
                            textBox2.Clear();
                            textBox3.Clear();
                            textBox4.Clear();
                            comboBox1.SelectedIndex = 0; // Reset to default option
                        }
                        else
                        {
                            MessageBox.Show("Failed to update the product. Product ID not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
