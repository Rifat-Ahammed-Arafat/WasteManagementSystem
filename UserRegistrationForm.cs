using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WasteManagementSystem
{
    public partial class UserRegistrationForm : Form
    {
        public UserRegistrationForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {




            string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";

           
            string USERNAME = textBox2.Text.Trim();
            string PASSWORD = textBox3.Text.Trim();
            string EMAIL = textBox4.Text.Trim();
            string PHONE_NUMBER = textBox5.Text.Trim();
            string ADDRESS = richTextBox1.Text.Trim();

          
            if (string.IsNullOrWhiteSpace(USERNAME) || string.IsNullOrWhiteSpace(PASSWORD) ||
                string.IsNullOrWhiteSpace(EMAIL) || string.IsNullOrWhiteSpace(PHONE_NUMBER) || string.IsNullOrWhiteSpace(ADDRESS))
            {
                MessageBox.Show("All fields must be filled out.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            string checkQuery = "SELECT COUNT(*) FROM Registration WHERE USERNAME = @USERNAME";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@USERNAME", USERNAME);

                        int userExists = (int)checkCommand.ExecuteScalar();

                        if (userExists > 0)
                        {
                            MessageBox.Show("Username already exists. Please choose a different username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    
                    string insertQuery = "INSERT INTO Registration (USERNAME, PASSWORD, EMAIL, PHONE_NUMBER, ADDRESS) " +
                                         "VALUES (@USERNAME, @PASSWORD, @EMAIL, @PHONE_NUMBER, @ADDRESS)";

                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@USERNAME", USERNAME);
                        insertCommand.Parameters.AddWithValue("@PASSWORD", PASSWORD);
                        insertCommand.Parameters.AddWithValue("@EMAIL", EMAIL);
                        insertCommand.Parameters.AddWithValue("@PHONE_NUMBER", PHONE_NUMBER);
                        insertCommand.Parameters.AddWithValue("@ADDRESS", ADDRESS);

                        int rowsAffected = insertCommand.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Profile created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Hide();
                            UserLogin f1 = new UserLogin();
                            f1.Show();
                        }
                        else
                        {
                            MessageBox.Show("Failed to create the profile. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
           
        }




        

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                textBox3.UseSystemPasswordChar = true;
            }
            else
            {
                textBox3.UseSystemPasswordChar = false;
            }



        }

        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            UserLogin form1 = new UserLogin();
            form1.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

            this.Hide();
            UserLogin form = new UserLogin();
            form.ShowDialog();

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
