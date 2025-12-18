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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace WasteManagementSystem
{
    public partial class StandardWasteSubmissionRequestForm : Form
    {
        public StandardWasteSubmissionRequestForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            UserLogin form = new UserLogin();
            form.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
            CleaningRequestForm form = new CleaningRequestForm();
            form.ShowDialog();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            DateTime submissionDate = dateTimePicker1.Value;

            // Get the selected waste types
            List<int> wasteIDs = new List<int>();
            if (checkBox1.Checked) wasteIDs.Add(1); // Example ID for Metal
            if (checkBox2.Checked) wasteIDs.Add(2); // Example ID for Plastic
            if (checkBox3.Checked) wasteIDs.Add(3); // Example ID for Organic
            if (checkBox4.Checked) wasteIDs.Add(4); // Example ID for Liquid

            // Validate input
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter your username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (wasteIDs.Count == 0)
            {
                MessageBox.Show("Please select at least one waste type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if the username exists in the table
            if (!DoesUserHaveSubscription(username))
            {
                MessageBox.Show("The user does not have a valid subscription.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Insert data into the table
            try
            {
                string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";
                string query = "INSERT INTO [dbo].[RequestFromStandard] (USERNAME, SUBMISSION_DATE, WASTE_ID) " +
                               "VALUES (@Username, @SubmissionDate, @WasteID)";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    foreach (int wasteID in wasteIDs)
                    {
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Username", username);
                            command.Parameters.AddWithValue("@SubmissionDate", submissionDate);
                            command.Parameters.AddWithValue("@WasteID", wasteID);

                            command.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Submission saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear the form after submission
                ClearForm();
                this.Hide();
                CleaningRequestForm form = new CleaningRequestForm();
                form.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private bool DoesUserHaveSubscription(string username)
        {
            string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

            try
            {
                string query = "SELECT COUNT(*) FROM [dbo].[RequestFromStandard] WHERE USERNAME = @Username";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);

                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ClearForm()
        {
            textBox1.Clear();
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
           
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
