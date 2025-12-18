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
    public partial class PaymentDetailsForm500 : Form
    {
        private const string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";
        public PaymentDetailsForm500()
        {
            InitializeComponent();
        }

        private void Form9_Load(object sender, EventArgs e)
        {

        }

        private bool UpdateUserSubscriptionStatus(string username)
        {
            // Registration টেবিলের IsPremium কলামটিকে 1 (Premium) এ আপডেট করা হচ্ছে।
            string query = "UPDATE [dbo].[Registration] SET IsPremium = 1 WHERE USERNAME = @Username";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        connection.Open();
                        // যদি কমপক্ষে একটি সারি আপডেট হয়, তবে true রিটার্ন করবে
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ডাটাবেসে সাবস্ক্রিপশন আপডেট করার সময় ত্রুটি: {ex.Message}", "ত্রুটি", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            PremiumWasteSubmissionRequestForm form = new PremiumWasteSubmissionRequestForm();
            form.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            PaymentMethodForm500 form = new PaymentMethodForm500();
            form.ShowDialog();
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

        private void button1_Click_1(object sender, EventArgs e)
        {
            // 1. ইনপুট যাচাই (Validation)
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("সমস্ত ফিল্ড পূরণ করতে হবে!", "যাচাইকরণ ত্রুটি", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBox3.Text, out decimal amount) || amount != 500)
            {
                MessageBox.Show("পেমেন্টের পরিমাণ অবশ্যই 500 হতে হবে!", "যাচাইকরণ ত্রুটি", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. ইউজারনেম অ্যাক্সেস
            string username = CurrentUser.LoggedInUsername; // ⭐ গ্লোবাল ক্লাস থেকে ইউজারনেম নেওয়া হলো

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("লগইন করা ইউজারনেম পাওয়া যায়নি। দয়া করে আবার লগইন করুন।", "ত্রুটি", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. সাবস্ক্রিপশন স্ট্যাটাস আপডেট
            if (UpdateUserSubscriptionStatus(username))
            {
                // আপডেট সফল
                MessageBox.Show("পেমেন্ট সফল! আপনি এখন একজন প্রিমিয়াম সাবস্ক্রাইবার।", "সফলতা", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                PremiumWasteSubmissionRequestForm form4 = new PremiumWasteSubmissionRequestForm();
                form4.ShowDialog();
            }
            else
            {
                // পেমেন্ট সফল কিন্তু ডাটাবেস আপডেট ব্যর্থ
                MessageBox.Show("পেমেন্ট সফল হয়েছে, কিন্তু সাবস্ক্রিপশন স্ট্যাটাস আপডেট করা যায়নি। সাপোর্টে যোগাযোগ করুন।", "ত্রুটি", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
           
        
           

        

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            PaymentMethodForm500 form4 = new PaymentMethodForm500();
            form4.ShowDialog();

        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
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

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
