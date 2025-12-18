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
    public partial class PaymentMethodForm2100 : Form
    {
        public PaymentMethodForm2100()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            PaymentDetailsForm2100 form = new PaymentDetailsForm2100();
            form.ShowDialog();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            BuySubscriptionForm form4 = new BuySubscriptionForm();
            form4.ShowDialog();

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string selectedPaymentMethod = string.Empty;

            // Determine which radio button is selected
            if (radioButton1.Checked)
                selectedPaymentMethod = "Bkash";
            else if (radioButton2.Checked)
                selectedPaymentMethod = "Nagad";
            else if (radioButton3.Checked)
                selectedPaymentMethod = "Rocket";

            if (!string.IsNullOrEmpty(selectedPaymentMethod))
            {
                MessageBox.Show($"Payment Method Selected: {selectedPaymentMethod}", "Payment Method", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Please select a payment method.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            this.Hide();
            PaymentDetailsForm2100 form4 = new PaymentDetailsForm2100();
            form4.ShowDialog();

        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
