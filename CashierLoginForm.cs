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
    public partial class CashierLoginForm : Form
    {
        public CashierLoginForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection();
            string CASHIERID = textBox1.Text;
            string PASSWORD = textBox2.Text;


            if (string.IsNullOrWhiteSpace(CASHIERID) || string.IsNullOrWhiteSpace(PASSWORD))
            {
                MessageBox.Show("Please enter both CASHIERID and PASSWORD.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = "data source=DESKTOP-3LGATT9\\SQLEXPRESS; database=PROJECT; integrated security=SSPI";


            string query = "SELECT COUNT(*) FROM CASHIER_LOGIN WHERE CASHIERID = @CASHIERID AND PASSWORD COLLATE SQL_Latin1_General_CP1_CS_AS = @PASSWORD";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CASHIERID", CASHIERID);
                    command.Parameters.AddWithValue("@PASSWORD", PASSWORD);

                    connection.Open();

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        CashierDashboardForm f3 = new CashierDashboardForm();
                        f3.Show();

                    }
                    else
                    {
                        MessageBox.Show("Invalid CASHIERID or PASSWORD.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }


                }
            }



            /* if (CashierID == "123" & Password == "123")
             {
                 MessageBox.Show(" Login Successfull");

                 this.Hide();
                 Form12 form1 = new Form12();
                 form1.ShowDialog();

             }
             else
             {
                 MessageBox.Show(" Wrong CashierID or Password");
             }
            */


        }
       
        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void button3_Click(object sender, EventArgs e)
        {
               Application.Exit();
        }

        private void Form17_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            this.Hide();
            RoleSelectionForm form = new RoleSelectionForm();
            form.ShowDialog();
        }
    }
}
