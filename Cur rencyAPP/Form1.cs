using System;
using System.Windows.Forms;

namespace Cur_rencyAPP
{
    public partial class Form1 : AppForm
    {
        TextBox txtUser;
        TextBox txtPassword;

        public Form1()
        {
            InitializeComponent();

            Setup("نظام تحويل العملات", 500, 310);

            AddLabel("اسم المستخدم", 335, 80, 140);

            txtUser = AddControl(
                new TextBox(), 50, 80, 270);

            AddLabel("كلمة المرور", 335, 135, 140);

            txtPassword = AddControl(
                new TextBox(), 50, 135, 270);

            txtPassword.UseSystemPasswordChar = true;

            Button btnLogin = AddButton(
                "تسجيل الدخول", 50, 205, 400, Login);

            AcceptButton = btnLogin;
        }

        private void Login()
        {
            if (txtUser.Text == "Admin" &&
                txtPassword.Text == "123")
            {
                Hide();

                using (MainForm main = new MainForm())
                {
                    if (main.ShowDialog() != DialogResult.OK)
                    {
                        Close();
                        return;
                    }
                }

                txtUser.Clear();
                txtPassword.Clear();

                Show();
                txtUser.Focus();
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة");

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}