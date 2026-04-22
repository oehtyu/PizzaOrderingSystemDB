using System;
using System.Drawing;
using System.Windows.Forms;

namespace PizzaOrderingSystemDB
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            // Greenwich colors: Navy blue background
            this.BackColor = Color.FromArgb(0, 51, 102); // Navy blue
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Login Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user = DataManager.ValidateLogin(username, password);

            if (user != null)
            {
                DataManager.CurrentUser = user;
                
                // Show appropriate form based on role
                if (user.Role == "Admin")
                {
                    AdminDashboard adminForm = new AdminDashboard();
                    this.Hide();
                    adminForm.ShowDialog();
                    this.Close();
                }
                else if (user.Role == "Staff")
                {
                    SalesForm salesForm = new SalesForm();
                    this.Hide();
                    salesForm.ShowDialog();
                    this.Close();
                }
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }
    }
}
