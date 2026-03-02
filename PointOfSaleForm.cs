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

            InitializeOrderedProductsTable();
            LoadProductData();
            CalculateTotalPriceAndChange();

            comboBox1.Items.Add("Plastic");
            comboBox1.Items.Add("Metal");
            comboBox1.Items.Add("Liquid");
            comboBox1.Items.Add("Organic");
            comboBox1.SelectedIndex = 0;
        }

        private void LoadProductData()
        {
            string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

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
            orderedProductsTable.Columns.Add("PRODUCT_ID", typeof(int));
            orderedProductsTable.Columns.Add("PRODUCT_NAME", typeof(string));
            orderedProductsTable.Columns.Add("CREATED_FROM", typeof(string));
            orderedProductsTable.Columns.Add("PRICE", typeof(decimal));
            orderedProductsTable.Columns.Add("QUANTITY", typeof(int));
            orderedProductsTable.Columns.Add("STOCK", typeof(int));

            dataGridView2.DataSource = orderedProductsTable;
        }



        private void button1_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                CashierLoginForm loginForm = new CashierLoginForm();
                loginForm.Show();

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
            CashierDashboardForm dashboardForm = new CashierDashboardForm();
            dashboardForm.Show();

            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            PointOfSaleForm orderForm = new PointOfSaleForm();
            orderForm.Show();

            this.Close();
        }

      

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow selectedRow in dataGridView1.SelectedRows)
                {
                    int selectedQuantity = (int)numericUpDown1.Value; 
                    int availableStock = Convert.ToInt32(selectedRow.Cells["STOCK"].Value); 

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

                                string updateQuery = "UPDATE PRODUCT SET STOCK = STOCK - @Quantity WHERE PRODUCT_ID = @ProductId";

                                using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection, transaction))
                                {
                                    updateCommand.Parameters.AddWithValue("@Quantity", row["QUANTITY"]);
                                    updateCommand.Parameters.AddWithValue("@ProductId", row["PRODUCT_ID"]);

                                    updateCommand.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                            MessageBox.Show("Order saved successfully and stock updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            orderedProductsTable.Clear();
                            LoadProductData();
                        }
                        catch
                        {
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

            string productId = textBox2.Text.Trim();
            string productName = textBox3.Text.Trim();
            string createdFrom = comboBox1.SelectedIndex != -1 ? comboBox1.SelectedItem.ToString() : null;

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
            LoadProductData();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete the selected row?",
                                                      "Confirm Deletion",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    foreach (DataGridViewRow selectedRow in dataGridView2.SelectedRows)
                    {
                        if (!selectedRow.IsNewRow)
                        {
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

            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                if (row.Cells["PRICE"].Value != null && row.Cells["QUANTITY"].Value != null)
                {
                    decimal price = Convert.ToDecimal(row.Cells["PRICE"].Value);
                    int quantity = Convert.ToInt32(row.Cells["QUANTITY"].Value);
                    totalPrice += price * quantity;
                }
            }

            label15.Text = $"Total Price: {totalPrice:C}";

            decimal paidAmount = 0;
            if (decimal.TryParse(textBox1.Text, out paidAmount))
            {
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
            CalculateTotalPriceAndChange();
        }


        private void PrintReceipt(object sender, PrintPageEventArgs e)
        {
            Font font = new Font("Courier New", 10);
            Brush brush = Brushes.Black;

            float x = 10;
            float y = 10;
            float lineHeight = font.GetHeight(e.Graphics) + 2;

            foreach (string line in receiptContent.ToString().Split(new string[] { Environment.NewLine }, StringSplitOptions.None))
            {
                e.Graphics.DrawString(line, font, brush, x, y);
                y += lineHeight;
            }

            e.HasMorePages = false;
        }

        private void DisplayReceipt()
        {
            receiptContent.Clear();

            if (orderedProductsTable.Rows.Count == 0)
            {
                MessageBox.Show("No products ordered.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            receiptContent.AppendLine("Receipt");
            receiptContent.AppendLine("-------------------------------------------------");
            receiptContent.AppendLine("Product Name     Quantity    Price    Total");

            decimal totalPrice = 0;
            foreach (DataRow row in orderedProductsTable.Rows)
            {
                string productName = row["PRODUCT_NAME"].ToString();
                int quantity = Convert.ToInt32(row["QUANTITY"]);
                decimal price = Convert.ToDecimal(row["PRICE"]);
                decimal total = price * quantity;

                receiptContent.AppendLine($"{productName,-15} {quantity,-10} {price:C} {total:C}");
                totalPrice += total;
            }

            receiptContent.AppendLine("-------------------------------------------------");
            receiptContent.AppendLine($"Total Price: {totalPrice:C}");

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

            printDocument.PrintPage += new PrintPageEventHandler(PrintReceipt);

            PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();
            printPreviewDialog.Document = printDocument;
            printPreviewDialog.ShowDialog();
        }
        private void button7_Click(object sender, EventArgs e)
        {
            decimal totalPrice = decimal.Parse(label15.Text.Replace("Total Price: $", ""));
            decimal paidAmount = 0;
            if (decimal.TryParse(textBox1.Text, out paidAmount))
            {
                decimal remainingChange = paidAmount - totalPrice;

                if (remainingChange >= 0)
                {
                    MessageBox.Show($"Payment successful! Your change is {remainingChange:C}.", "Payment Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
            ProductManagementForm addForm = new ProductManagementForm();
            addForm.Show();

            this.Close();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
