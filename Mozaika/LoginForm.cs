using System;
using System.Drawing;
using System.Windows.Forms;

namespace MaterialInventoryApp
{
    public partial class LoginForm : Form
    {
        private DatabaseHelper dbHelper;

        public User LoggedInUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            InitializeDatabase();
            ApplyStyles();
        }

        private void InitializeDatabase()
        {
            string dbPath = "MozaikaDB.db";
            dbHelper = new DatabaseHelper(dbPath);
        }

        private void btnDebug_Click(object sender, EventArgs e)
        {
            try
            {
                // Показать всех пользователей
                var users = dbHelper.GetAllUsers();
                string message = "Пользователи в базе:\n\n";

                foreach (var user in users)
                {
                    message += $"Логин: {user.Username}, Пароль: {user.Password}, Роль: {user.Role}\n";
                }

                MessageBox.Show(message, "Отладка", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Предложить сбросить пароли
                var result = MessageBox.Show("Сбросить пароли на значения по умолчанию?",
                    "Отладка", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отладки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                AuthenticateUser();
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Введите имя пользователя", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Focus();
                return false;
            }

            return true;
        }

        private void AuthenticateUser()
        {
            try
            {
                var user = dbHelper.AuthenticateUser(txtUsername.Text, txtPassword.Text);

                if (user != null)
                {
                    LoggedInUser = user;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверное имя пользователя или пароль",
                        "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.FromArgb(241, 243, 224); // #F1F3E0
            this.Font = new Font("Comic Sans MS", 9);

            panelLogin.BackColor = Color.FromArgb(210, 220, 182); // #D2DCB6

            btnLogin.BackColor = Color.FromArgb(161, 188, 152); // #A1BC98
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;

            btnCancel.BackColor = Color.FromArgb(210, 220, 182);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;

            lblTitle.Font = new Font("Comic Sans MS", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(119, 135, 115); // #778873
        }

        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnCancel_Click(sender, e);
            }
        }
    }
}