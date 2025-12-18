using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WasteManagementSystem
{
    public partial class PointOfSaleForm : Form
    {
        private DataTable orderedProductsTable = new DataTable();
        private PrintDocument printDocument = new PrintDocument();
        private StringBuilder receiptContent = new StringBuilder();


        public PointOfSaleForm()
        {
            InitializeComponent();

            // Initialize components and load data
            InitializeOrderedProductsTable();
            LoadProductData();
            CalculateTotalPriceAndChange();

            // Set up ComboBox for product categories
            comboBox1.Items.Add("Plastic");
            comboBox1.Items.Add("Metal");
            comboBox1.Items.Add("Liquid");
            comboBox1.Items.Add("Organic");
            comboBox1.SelectedIndex = 0;
        }

        private void LoadProductData()
        {
            string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

            // Query to fetch available products
            string query = "SELECT PRODUCT_ID, PRODUCT_NAME, CREATED_FROM, PRICE, STOCK " +
                           "FROM [dbo].[PRODUCT] WHERE STOCK > 0";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        // Bind the data to the DataGridView
                        dataGridView1.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading product data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeOrderedProductsTable()
        {
            // Define columns for ordered products
            orderedProductsTable.Columns.Add("PRODUCT_ID", typeof(int));
            orderedProductsTable.Columns.Add("PRODUCT_NAME", typeof(string));
            orderedProductsTable.Columns.Add("CREATED_FROM", typeof(string));
            orderedProductsTable.Columns.Add("PRICE", typeof(decimal));
            orderedProductsTable.Columns.Add("QUANTITY", typeof(int));
            orderedProductsTable.Columns.Add("STOCK", typeof(int)); // Include stock

            // Bind the DataTable to the DataGridView
            dataGridView2.DataSource = orderedProductsTable;
        }



        private void button1_Click(object sender, EventArgs e)
        {
            // Confirm logout
            var result = MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Redirect to the Login form
                CashierLoginForm loginForm = new CashierLoginForm(); // Assuming Form1 is your Login form
                loginForm.Show();

                // Close the current form
                this.Close();
            } 
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProductManagementForm form = new ProductManagementForm();
            form.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            // Open Form12 (Dashboard)
            CashierDashboardForm dashboardForm = new CashierDashboardForm();
            dashboardForm.Show();

            // Close or hide current form (Form14)
            this.Close(); // Use this.Hide() if you don't want to close the current form
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Open Form14 (Order)
            PointOfSaleForm orderForm = new PointOfSaleForm();
            orderForm.Show();

            // Close or hide current form
            this.Close();
        }

      

        private void button4_Click(object sender, EventArgs e)
        {
            // Ensure a product is selected
            if (dataGridView1.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow selectedRow in dataGridView1.SelectedRows)
                {
                    int selectedQuantity = (int)numericUpDown1.Value; 
                    int availableStock = Convert.ToInt32(selectedRow.Cells["STOCK"].Value); 

                    // Validate quantity
                    if (selectedQuantity <= 0 || selectedQuantity > availableStock)
                    {
                        MessageBox.Show("Please enter a valid quantity within the available stock.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    
                    DataRow newRow = orderedProductsTable.NewRow();
                    newRow["PRODUCT_ID"] = selectedRow.Cells["PRODUCT_ID"].Value;
                    newRow["PRODUCT_NAME"] = selectedRow.Cells["PRODUCT_NAME"].Value;
                    newRow["CREATED_FROM"] = selectedRow.Cells["CREATED_FROM"].Value;
                    newRow["PRICE"] = selectedRow.Cells["PRICE"].Value;
                    newRow["QUANTITY"] = selectedQuantity;
                    newRow["STOCK"] = availableStock - selectedQuantity; 

                    orderedProductsTable.Rows.Add(newRow);
                }
            }
            else
            {
                MessageBox.Show("Please select at least one product.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

            if (orderedProductsTable.Rows.Count == 0)
            {
                MessageBox.Show("No products have been ordered. Please add products first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            foreach (DataRow row in orderedProductsTable.Rows)
                            {
                                // Insert into ORDERS table
                                string insertQuery = "INSERT INTO ORDERS (PRODUCT_ID, PRODUCT_NAME, CREATED_FROM, PRICE, QUANTITY) " +
                                                     "VALUES (@ProductId, @ProductName, @CreatedFrom, @Price, @Quantity)";

                                using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection, transaction))
                                {
                                    insertCommand.Parameters.AddWithValue("@ProductId", row["PRODUCT_ID"]);
                                    insertCommand.Parameters.AddWithValue("@ProductName", row["PRODUCT_NAME"]);
                                    insertCommand.Parameters.AddWithValue("@CreatedFrom", row["CREATED_FROM"]);
                                    insertCommand.Parameters.AddWithValue("@Price", row["PRICE"]);
                                    insertCommand.Parameters.AddWithValue("@Quantity", row["QUANTITY"]);

                                    insertCommand.ExecuteNonQuery();
                                }

                                // Update STOCK in the PRODUCT table
                                string updateQuery = "UPDATE PRODUCT SET STOCK = STOCK - @Quantity WHERE PRODUCT_ID = @ProductId";

                                using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection, transaction))
                                {
                                    updateCommand.Parameters.AddWithValue("@Quantity", row["QUANTITY"]);
                                    updateCommand.Parameters.AddWithValue("@ProductId", row["PRODUCT_ID"]);

                                    updateCommand.ExecuteNonQuery();
                                }
                            }

                            // Commit the transaction
                            transaction.Commit();
                            MessageBox.Show("Order saved successfully and stock updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Clear ordered products after saving
                            orderedProductsTable.Clear();
                            LoadProductData(); // Refresh available products
                        }
                        catch
                        {
                            // Rollback transaction on error
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving order: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

            // Get input values
            string productId = textBox2.Text.Trim();
            string productName = textBox3.Text.Trim();
            string createdFrom = comboBox1.SelectedIndex != -1 ? comboBox1.SelectedItem.ToString() : null;

            // Build the WHERE clause dynamically based on provided inputs
            List<string> conditions = new List<string>();

            if (!string.IsNullOrEmpty(productId))
            {
                conditions.Add("PRODUCT_ID = @ProductId");
            }

            if (!string.IsNullOrEmpty(productName))
            {
                conditions.Add("PRODUCT_NAME LIKE @ProductName");
            }

            if (!string.IsNullOrEmpty(createdFrom))
            {
                conditions.Add("CREATED_FROM = @CreatedFrom");
            }

            if (conditions.Count == 0)
            {
                MessageBox.Show("Please provide at least one search criterion.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = $"SELECT PRODUCT_ID, PRODUCT_NAME, CREATED_FROM, PRICE, STOCK " +
                           $"FROM [dbo].[PRODUCT] WHERE {string.Join(" AND ", conditions)}";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameters only for the inputs provided
                        if (!string.IsNullOrEmpty(productId))
                        {
                            command.Parameters.AddWithValue("@ProductId", productId);
                        }

                        if (!string.IsNullOrEmpty(productName))
                        {
                            command.Parameters.AddWithValue("@ProductName", $"%{productName}%");
                        }

                        if (!string.IsNullOrEmpty(createdFrom))
                        {
                            command.Parameters.AddWithValue("@CreatedFrom", createdFrom);
                        }

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable searchResults = new DataTable();
                            adapter.Fill(searchResults);

                            // Bind search results to the DataGridView
                            dataGridView1.DataSource = searchResults;

                            if (searchResults.Rows.Count == 0)
                            {
                                MessageBox.Show("No products found matching the search criteria.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void button11_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = -1;
            LoadProductData(); // Reload all products
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Check if any row is selected in dataGridView2
            if (dataGridView2.SelectedRows.Count > 0)
            {
                // Confirm the deletion with the user
                DialogResult result = MessageBox.Show("Are you sure you want to delete the selected row?",
                                                      "Confirm Deletion",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Loop through all selected rows and remove them
                    foreach (DataGridViewRow selectedRow in dataGridView2.SelectedRows)
                    {
                        if (!selectedRow.IsNewRow) // Ensure the selected row is not a new row
                        {
                            // Remove from the data source
                            dataGridView2.Rows.Remove(selectedRow);
                        }
                    }

                    MessageBox.Show("Selected row(s) deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a row to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void CalculateTotalPriceAndChange()
        {
            decimal totalPrice = 0;

            // Calculate total price
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells["PRICE"].Value != null && row.Cells["QUANTITY"].Value != null)
                {
                    decimal price = Convert.ToDecimal(row.Cells["PRICE"].Value);
                    int quantity = Convert.ToInt32(row.Cells["QUANTITY"].Value);
                    totalPrice += price * quantity;
                }
            }

            // Display the total price
            label15.Text = $"Total Price: {totalPrice:C}";

            // Get the paid amount from the TextBox
            decimal paidAmount = 0;
            if (decimal.TryParse(textBox1.Text, out paidAmount))
            {
                // Calculate remaining change or balance
                decimal remainingChange = paidAmount - totalPrice;

                if (remainingChange >= 0)
                {
                    label16.Text = $"Change: {remainingChange:C}";
                    label16.ForeColor = Color.Green;
                }
                else
                {
                    label16.Text = $"Balance Due: {-remainingChange:C}";
                    label16.ForeColor = Color.Red;
                }
            }
            else
            {
                label16.Text = "Enter a valid paid amount.";
                label16.ForeColor = Color.Orange;
            }
        }

        private void label15_Click(object sender, EventArgs e)
        {
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Recalculate the remaining change when the paid amount changes
            CalculateTotalPriceAndChange();
        }


        private void PrintReceipt(object sender, PrintPageEventArgs e)
        {
            // Set up the font and brush for printing
            Font font = new Font("Courier New", 10);
            Brush brush = Brushes.Black;

            // Define the starting position for printing
            float x = 10;
            float y = 10;
            float lineHeight = font.GetHeight(e.Graphics) + 2; // Adjust line spacing

            // Loop through each line of the receipt content and print it
            foreach (string line in receiptContent.ToString().Split(new string[] { Environment.NewLine }, StringSplitOptions.None))
            {
                e.Graphics.DrawString(line, font, brush, x, y);
                y += lineHeight; // Move to the next line
            }

            // Indicate whether there are more pages to print (in case of multiple pages)
            e.HasMorePages = false; // We assume there's only one page for simplicity
        }

        private void DisplayReceipt()
        {
            // Clear any previous content from the receipt
            receiptContent.Clear();

            // Check if there are ordered products
            if (orderedProductsTable.Rows.Count == 0)
            {
                MessageBox.Show("No products ordered.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Add receipt header
            receiptContent.AppendLine("Receipt");
            receiptContent.AppendLine("-------------------------------------------------");
            receiptContent.AppendLine("Product Name     Quantity    Price    Total");

            // Add ordered products
            decimal totalPrice = 0;
            foreach (DataRow row in orderedProductsTable.Rows)
            {
                string productName = row["PRODUCT_NAME"].ToString();
                int quantity = Convert.ToInt32(row["QUANTITY"]);
                decimal price = Convert.ToDecimal(row["PRICE"]);
                decimal total = price * quantity;

                // Add product details to receipt content
                receiptContent.AppendLine($"{productName,-15} {quantity,-10} {price:C} {total:C}");
                totalPrice += total;
            }

            receiptContent.AppendLine("-------------------------------------------------");
            receiptContent.AppendLine($"Total Price: {totalPrice:C}");

            // Add payment details
            decimal paidAmount = 0;
            if (decimal.TryParse(textBox1.Text, out paidAmount))
            {
                decimal remainingChange = paidAmount - totalPrice;
                if (remainingChange >= 0)
                {
                    receiptContent.AppendLine($"Paid Amount: {paidAmount:C}");
                    receiptContent.AppendLine($"Change: {remainingChange:C}");
                }
                else
                {
                    receiptContent.AppendLine($"Paid Amount: {paidAmount:C}");
                    receiptContent.AppendLine($"Balance Due: {-remainingChange:C}");
                }
            }
            else
            {
                receiptContent.AppendLine("Invalid payment amount.");
            }

            receiptContent.AppendLine("-------------------------------------------------");
            receiptContent.AppendLine("Thank you for your purchase!");

            // Assign the PrintPage event handler
            printDocument.PrintPage += new PrintPageEventHandler(PrintReceipt);

            // Show print preview dialog
            PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();
            printPreviewDialog.Document = printDocument;
            printPreviewDialog.ShowDialog();
        }
        private void button7_Click(object sender, EventArgs e)
        {
            // Confirm payment and notify the user
            decimal totalPrice = decimal.Parse(label15.Text.Replace("Total Price: $", ""));
            decimal paidAmount = 0;
            if (decimal.TryParse(textBox1.Text, out paidAmount))
            {
                decimal remainingChange = paidAmount - totalPrice;

                if (remainingChange >= 0)
                {
                    MessageBox.Show($"Payment successful! Your change is {remainingChange:C}.", "Payment Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Display receipt using PrintDocument
                    DisplayReceipt();

                    textBox1.Clear();
                    label15.Text = "Total Price: $0.00";
                    label16.Text = string.Empty;
                }
                else
                {
                    MessageBox.Show($"Insufficient payment. Balance due: {-remainingChange:C}.", "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid amount for payment.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
           
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Open Form13 (Add)
            ProductManagementForm addForm = new ProductManagementForm();
            addForm.Show();

            // Close or hide current form (Form14)
            this.Close(); // Use this.Hide() if you don't want to close the current form
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
