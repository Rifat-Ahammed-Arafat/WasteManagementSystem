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
    public partial class PaymentDetailsForm2100 : Form
    {
        private const string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";
        
        public PaymentDetailsForm2100()
        {
            InitializeComponent();
        }

        private bool UpdateUserSubscriptionStatus(string username)
        {
            string query = "UPDATE [dbo].[Registration] SET IsPremium = 0 WHERE USERNAME = @Username";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        connection.Open();
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database error during subscription update: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            StandardWasteSubmissionRequestForm form = new StandardWasteSubmissionRequestForm();
            form.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            StandardWasteSubmissionRequestForm form4 = new StandardWasteSubmissionRequestForm();
            form4.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            PaymentMethodForm2100 form4 = new PaymentMethodForm2100();
            form4.ShowDialog();

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                textBox2.UseSystemPasswordChar = true;
            }
            else
            {
                textBox2.UseSystemPasswordChar = false;
            }
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("All fields must be filled!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBox3.Text, out decimal amount))
            {
                MessageBox.Show("Please enter a valid number for the Amount!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (amount != 2100)
            {
                MessageBox.Show("Amount must be exactly 2100 for the payment!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = CurrentUser.LoggedInUsername;

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Username not found. Please log in again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (UpdateUserSubscriptionStatus(username))
            {
                MessageBox.Show("Payment Successful! You are now a Standard subscriber.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                StandardWasteSubmissionRequestForm form4 = new StandardWasteSubmissionRequestForm();
                form4.ShowDialog();
            }
            else
            {
                MessageBox.Show("Payment Successful, but failed to update subscription status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            PaymentMethodForm2100 form4 = new PaymentMethodForm2100();
            form4.ShowDialog();
        }
    }
}
