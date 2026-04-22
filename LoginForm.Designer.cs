using System.Drawing;
using System.Windows.Forms;

namespace PizzaOrderingSystemDB
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;
        private Panel panelLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.btnExit = new Button();
            this.panelLogin = new Panel();
            
            this.panelLogin.SuspendLayout();
            this.SuspendLayout();
            
            // panelLogin
            this.panelLogin.BackColor = Color.White;
            this.panelLogin.Controls.Add(this.lblTitle);
            this.panelLogin.Controls.Add(this.lblSubtitle);
            this.panelLogin.Controls.Add(this.lblUsername);
            this.panelLogin.Controls.Add(this.lblPassword);
            this.panelLogin.Controls.Add(this.txtUsername);
            this.panelLogin.Controls.Add(this.txtPassword);
            this.panelLogin.Controls.Add(this.btnLogin);
            this.panelLogin.Controls.Add(this.btnExit);
            this.panelLogin.Location = new Point(50, 40);
            this.panelLogin.Size = new Size(400, 450);
            this.panelLogin.BorderStyle = BorderStyle.FixedSingle;
            
            // lblTitle
            this.lblTitle.Font = new Font("Arial Black", 22F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(0, 51, 102); // Navy blue
            this.lblTitle.Location = new Point(20, 30);
            this.lblTitle.Size = new Size(360, 50);
            this.lblTitle.Text = "GREENWICH";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            
            // lblSubtitle
            this.lblSubtitle.Font = new Font("Arial", 12F, FontStyle.Bold);
            this.lblSubtitle.ForeColor = Color.FromArgb(51, 51, 51);
            this.lblSubtitle.Location = new Point(20, 85);
            this.lblSubtitle.Size = new Size(360, 30);
            this.lblSubtitle.Text = "Pizza Ordering System";
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            
            // Info label
            Label lblInfo = new Label();
            lblInfo.Font = new Font("Arial", 9F);
            lblInfo.ForeColor = Color.Gray;
            lblInfo.Location = new Point(20, 120);
            lblInfo.Size = new Size(360, 40);
            lblInfo.Text = "Admin: admin/admin123\nStaff: staff/staff123";
            lblInfo.TextAlign = ContentAlignment.MiddleCenter;
            this.panelLogin.Controls.Add(lblInfo);
            
            // lblUsername
            this.lblUsername.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.lblUsername.ForeColor = Color.FromArgb(51, 51, 51);
            this.lblUsername.Location = new Point(50, 180);
            this.lblUsername.Size = new Size(100, 25);
            this.lblUsername.Text = "Username:";
            this.lblUsername.TextAlign = ContentAlignment.MiddleLeft;
            
            // txtUsername
            this.txtUsername.Font = new Font("Arial", 12F);
            this.txtUsername.Location = new Point(50, 210);
            this.txtUsername.Size = new Size(300, 30);
            
            // lblPassword
            this.lblPassword.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.lblPassword.ForeColor = Color.FromArgb(51, 51, 51);
            this.lblPassword.Location = new Point(50, 260);
            this.lblPassword.Size = new Size(100, 25);
            this.lblPassword.Text = "Password:";
            this.lblPassword.TextAlign = ContentAlignment.MiddleLeft;
            
            // txtPassword
            this.txtPassword.Font = new Font("Arial", 12F);
            this.txtPassword.Location = new Point(50, 290);
            this.txtPassword.Size = new Size(300, 30);
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.KeyPress += txtPassword_KeyPress;
            
            // btnLogin
            this.btnLogin.BackColor = Color.FromArgb(0, 51, 102); // Navy blue
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Font = new Font("Arial", 12F, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Location = new Point(50, 350);
            this.btnLogin.Size = new Size(140, 45);
            this.btnLogin.Text = "LOGIN";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.Click += btnLogin_Click;
            
            // btnExit
            this.btnExit.BackColor = Color.FromArgb(150, 150, 150);
            this.btnExit.FlatStyle = FlatStyle.Flat;
            this.btnExit.Font = new Font("Arial", 12F, FontStyle.Bold);
            this.btnExit.ForeColor = Color.White;
            this.btnExit.Location = new Point(210, 350);
            this.btnExit.Size = new Size(140, 45);
            this.btnExit.Text = "EXIT";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Cursor = Cursors.Hand;
            this.btnExit.Click += btnExit_Click;
            
            // LoginForm
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(0, 51, 102); // Navy blue
            this.ClientSize = new Size(500, 530);
            this.Controls.Add(this.panelLogin);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Greenwich Pizza - Login";
            
            this.panelLogin.ResumeLayout(false);
            this.panelLogin.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
