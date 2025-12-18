using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;


namespace WasteManagementSystem
{
    public partial class PasswordRecoveryForm : Form
    {
        string randomCode;
        public static string to;
        public PasswordRecoveryForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            to = textBox1.Text; // Email entered by the user
            if (string.IsNullOrWhiteSpace(to))
            {
                MessageBox.Show("Please enter your email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string from = "youremail@gmail.com"; // Replace with your sender email
            string pass = "yourapppassword";     // Replace with your app password
            randomCode = new Random().Next(999999).ToString();
            string messageBody = "Your reset code is " + randomCode;

            MailMessage message = new MailMessage();
            message.To.Add(to);
            message.From = new MailAddress(from);
            message.Body = messageBody;
            message.Subject = "Password Reset Code";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com");
            smtp.EnableSsl = true;
            smtp.Port = 587;
            smtp.Credentials = new NetworkCredential(from, pass);

            try
            {
                smtp.Send(message);
                MessageBox.Show("Code sent successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sending email: {ex.Message}");
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
            UserLogin form = new UserLogin();
            form.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (randomCode == textBox2.Text)
            {
                to = textBox1.Text;
                ResetPasswordForm resetPasswordForm = new ResetPasswordForm();
                this.Hide();
                resetPasswordForm.Show();
            }
            else
            {
                MessageBox.Show("Invalid verification code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
