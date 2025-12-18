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
    public partial class BuySubscriptionForm : Form
    {
        public BuySubscriptionForm()
        {
            InitializeComponent();
        }

        private void label27_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            this.Hide();
            CleaningRequestForm form4 = new CleaningRequestForm();
            form4.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            PaymentMethodForm500 form4 = new PaymentMethodForm500();
            form4.ShowDialog();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            PaymentMethodForm2100 form4 = new PaymentMethodForm2100();
            form4.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            PaymentMethodForm5600 form4 = new PaymentMethodForm5600();
            form4.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            this.Hide();
            PaymentMethodForm200 form4 = new PaymentMethodForm200();
            form4.ShowDialog();
        }
    }
}
