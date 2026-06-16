using System;
using System.Data;
using System.Windows.Forms;
using WindowsFormsApp5.examDataSet1TableAdapters;

namespace WindowsFormsApp5
{
    public partial class LoginForm : Form
    {
        private readonly adminTableAdapter adminAdapter = new adminTableAdapter();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (login == "" || password == "")
            {
                MessageBox.Show("Введите логин и пароль.", "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                examDataSet1.adminDataTable admins = adminAdapter.GetData();

                foreach (DataRow row in admins.Rows)
                {
                    string dbLogin = Convert.ToString(row["login"]);
                    string dbPassword = Convert.ToString(row["password"]);

                    if (dbLogin == login && dbPassword == password)
                    {
                        DialogResult = DialogResult.OK;
                        Close();
                        return;
                    }
                }

                MessageBox.Show("Неверный логин или пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка подключения к базе данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
