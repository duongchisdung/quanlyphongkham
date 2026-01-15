using QLphongkham.Control;
using QLphongkham.view;
using QLphongkham.View;
using System;
using System.Windows.Forms;

namespace QLphongkham.View
{
    public partial class LoginForm : Form
    {

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Có thể để trống hoặc khởi tạo gì đó
        }
        private UserCtrl userCtrl = new UserCtrl();
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text.Trim();
            string role = userCtrl.Authenticate(user, pass);

            if (role == null)
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!");
                return;
            }

            MessageBox.Show("Đăng nhập thành công với quyền: " + role);

            this.Hide();
            qlpk mainForm = new qlpk();

            // Gọi phương thức phân quyền trong qlpk
            mainForm.SetRole(role);

            mainForm.ShowDialog();
            this.Close();
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
