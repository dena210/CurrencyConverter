using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public class LoginForm : From 
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;

        public LoginForm()
        {
            this.Text = "Currency Converter - Login";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            Label lblTitle = new Label();
            lblTitle.Text = "تسجيل الدخول";
            lblTitle.Location = new Point(120, 25);
            lblTitle.Size = new Size(150, 35);
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);

            Label lblUsername = new Label();
            lblUsername.Text = "اسم المستخدم:";
            lblUsername.Location = new Point(250, 90);
            lblUsername.Size = new Size(100, 25);

            txtUsername = new TextBox();
            txtUsername.Location = new Point(80, 90);
            txtUsername.Size = new Size(160, 25);

            Label lblPassword = new Label();
            lblPassword.Text = "كلمة المرور:";
            lblPassword.Location = new Point(250, 130);
            lblPassword.Size = new Size(100, 25);

            txtPassword = new TextBox();
            txtPassword.Location = new Point(80, 130);
            txtPassword.Size = new Size(160, 25);
            txtPassword.UseSystemPasswordChar = true;

            btnLogin = new Button();
            btnLogin.Text = "دخول";
            btnLogin.Location = new Point(140, 185);
            btnLogin.Size = new Size(100, 35);
            btnLogin.Click += BtnLogin_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUsername);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);

            this.AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "Admin" &&
                txtPassword.Text == "123")
            {
                MainForm main = new MainForm();
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
