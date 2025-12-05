using System;
using System.Windows.Forms;

namespace StudentManagementWindowsForms
{
    public partial class LoginForm : Form
    {
       
        public UserRole SelectedRole { get; private set; }
        public string Username { get; private set; }
        public string Password { get; private set; }

       
       

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Используйте TextBox и ComboBox, созданные в дизайнере
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Username = txtUsername.Text;
            Password = txtPassword.Text;
            SelectedRole = cmbRole.SelectedIndex == 0 ? UserRole.Admin : UserRole.Teacher;

            // Проверяем учетные данные
            if ((SelectedRole == UserRole.Admin && Username == "admin" && Password == "admin123") ||
                (SelectedRole == UserRole.Teacher && Username == "teacher" && Password == "teacher123"))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Неверные учетные данные", "Ошибка входа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private Label label1;
        private Label label2;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Button btnLogin;
        private Button btnCancel;
        private ComboBox cmbRole;
    }
}