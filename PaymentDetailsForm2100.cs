using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WasteManagementSystem
{
    public partial class PaymentDetailsForm2100 : Form
    {
        public PaymentDetailsForm2100()
        {
            InitializeComponent();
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
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Account Number is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Exit the method if Account Number is empty
            }

            // Validate if the Password field is empty
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Password is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Exit the method if Password is empty
            }

            // Validate if the Amount field is empty
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Amount is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Exit the method if Amount is empty
            }

            // Validate if the Amount is a valid decimal number and equals 500
            if (!decimal.TryParse(textBox3.Text, out decimal amount))
            {
                MessageBox.Show("Please enter a valid number for the Amount!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Exit the method if Amount is not a valid number
            }

            if (amount != 2100)
            {
                MessageBox.Show("Amount must be exactly 2100 for the payment!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Exit the method if Amount is not equal to 500
            }

            // Proceed with payment confirmation or logic
            MessageBox.Show("Payment Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Hide();
            StandardWasteSubmissionRequestForm form4 = new StandardWasteSubmissionRequestForm();
            form4.ShowDialog();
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
