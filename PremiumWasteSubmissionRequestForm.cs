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
    public partial class PremiumWasteSubmissionRequestForm : Form
    {
        private const string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

        public PremiumWasteSubmissionRequestForm()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
            CleaningRequestForm form = new CleaningRequestForm();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            UserLogin form = new UserLogin();
            form.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = CurrentUser.LoggedInUsername;

            DateTime submissionDate = dateTimePicker1.Value;

            List<string> wasteTypes = new List<string>();
            if (checkBox1.Checked) wasteTypes.Add("Metal");
            if (checkBox2.Checked) wasteTypes.Add("Plastic");
            if (checkBox3.Checked) wasteTypes.Add("Organic");
            if (checkBox4.Checked) wasteTypes.Add("Liquid");

            bool cleaningRequested = checkBox5.Checked;

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please log in again. Username not found.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (wasteTypes.Count == 0)
            {
                MessageBox.Show("Please select at least one waste type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DoesUserHaveSubscription(username))
            {
                MessageBox.Show("The user does not have a Premium subscription. Please buy a subscription first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string query = "INSERT INTO [dbo].[RequestFromPremium] (USERNAME, SUBMISSION_DATE, WASTE_TYPE, CLEANING) " +
                               "VALUES (@Username, @SubmissionDate, @WasteType, @Cleaning)";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    foreach (string wasteType in wasteTypes)
                    {
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Username", username);
                            command.Parameters.AddWithValue("@SubmissionDate", submissionDate);
                            command.Parameters.AddWithValue("@WasteType", wasteType);
                            command.Parameters.AddWithValue("@Cleaning", cleaningRequested ? 1 : 0);

                            command.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Submission saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
            try
            {
                string query = "SELECT COUNT(*) FROM [dbo].[Registration] WHERE USERNAME = @Username AND IsPremium = 1";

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
                MessageBox.Show($"An error occurred while checking subscription status: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ClearForm()
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
        }
    }
}
