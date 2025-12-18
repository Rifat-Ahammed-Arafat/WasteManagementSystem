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
            // ⭐ সংশোধন ১: ইউজারনেম গ্লোবাল ক্লাস থেকে নেওয়া হলো ⭐
            string username = CurrentUser.LoggedInUsername;

            // যদি ফর্মে একটি textBox1 থাকে এবং আপনি সেটি ব্যবহার করতে চান:
            // string username = textBox1.Text.Trim(); 

            DateTime submissionDate = dateTimePicker1.Value;

            // Get the selected waste types
            List<string> wasteTypes = new List<string>();
            if (checkBox1.Checked) wasteTypes.Add("Metal");
            if (checkBox2.Checked) wasteTypes.Add("Plastic");
            if (checkBox3.Checked) wasteTypes.Add("Organic");
            if (checkBox4.Checked) wasteTypes.Add("Liquid");

            bool cleaningRequested = checkBox5.Checked;

            // Validate input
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

            // ⭐ সংশোধন ২: Registration টেবিল ব্যবহার করে সাবস্ক্রিপশন চেক করা ⭐
            if (!DoesUserHaveSubscription(username))
            {
                MessageBox.Show("The user does not have a Premium subscription. Please buy a subscription first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Proceed with data insertion
            try
            {
                string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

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
                            command.Parameters.AddWithValue("@Cleaning", cleaningRequested ? 1 : 0); // Store 1 for true, 0 for false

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
                // ✅ সংশোধন: Registration টেবিল থেকে IsPremium = 1 স্ট্যাটাস চেক করা।
                string query = "SELECT COUNT(*) FROM [dbo].[Registration] WHERE USERNAME = @Username AND IsPremium = 1";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);

                        int count = (int)command.ExecuteScalar();
                        return count > 0; // যদি IsPremium = 1 থাকে, তবে true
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
            // textBox1.Clear(); // যদি গ্লোবাল ইউজারনেম ব্যবহার হয়, তবে টেক্সটবক্স ক্লিয়ার না করাই ভালো
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            // checkBox6.Checked = true; // যেহেতু এর কাজ অজানা, এটি বাদ দেওয়া যেতে পারে
        }

    }
}
