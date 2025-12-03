using System;
using System.Drawing;
using System.Windows.Forms;

namespace MaterialInventoryApp
{
    public partial class UsersForm : Form
    {
        private User user;
        private DatabaseHelper dbHelper;
        private bool isEditMode;

        public event EventHandler UserSaved;

        public UsersForm(User user, DatabaseHelper dbHelper)
        {
            InitializeComponent();
            this.user = user;
            this.dbHelper = dbHelper;
            this.isEditMode = user != null;

            InitializeForm();
            ApplyStyles();
            LoadUserData();
        }

        private void InitializeForm()
        {
            if (isEditMode)
            {
                this.Text = "Редактирование пользователя";
                lblTitle.Text = "Редактирование пользователя";
                cmbRole.Enabled = false; // Нельзя менять роль при редактировании
            }
            else
            {
                this.Text = "Добавление пользователя";
                lblTitle.Text = "Добавление пользователя";
                user = new User();
                cmbRole.SelectedIndex = -1;
            }
        }

        private void LoadUserData()
        {
            if (isEditMode)
            {
                txtUsername.Text = user.Username;
                txtPassword.Text = user.Password;
                txtConfirmPassword.Text = user.Password;

                if (user.Role == "admin")
                    cmbRole.SelectedItem = "Администратор";
                else if (user.Role == "manager")
                    cmbRole.SelectedItem = "Менеджер";

                txtFullName.Text = user.FullName ?? "";
                txtBirthDate.Text = user.BirthDate ?? "";
                txtPassport.Text = user.Passport ?? "";
                txtBankDetails.Text = user.BankDetails ?? "";
                txtMaritalStatus.Text = user.MaritalStatus ?? "";
                txtHealthStatus.Text = user.HealthStatus ?? "";
                txtPosition.Text = user.Position ?? "";

                txtUsername.Enabled = false; // Нельзя менять логин при редактировании
            }
        }

        private bool ValidateInput()
        {
            // Проверка логина
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Введите имя пользователя", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsername.Focus();
                return false;
            }

            // Проверка пароля
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Focus();
                return false;
            }

            if (txtPassword.Text.Length < 4)
            {
                MessageBox.Show("Пароль должен содержать минимум 4 символа", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Focus();
                return false;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Пароли не совпадают", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtConfirmPassword.Focus();
                return false;
            }

            // Проверка роли
            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbRole.Focus();
                return false;
            }

            // Проверка ФИО
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFullName.Focus();
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                // Обновляем данные пользователя
                user.Username = txtUsername.Text.Trim();
                user.Password = txtPassword.Text.Trim();
                user.Role = cmbRole.SelectedItem.ToString() == "Администратор" ? "admin" : "manager";
                user.FullName = txtFullName.Text.Trim();
                user.BirthDate = string.IsNullOrWhiteSpace(txtBirthDate.Text) ? null : txtBirthDate.Text.Trim();
                user.Passport = string.IsNullOrWhiteSpace(txtPassport.Text) ? null : txtPassport.Text.Trim();
                user.BankDetails = string.IsNullOrWhiteSpace(txtBankDetails.Text) ? null : txtBankDetails.Text.Trim();
                user.MaritalStatus = string.IsNullOrWhiteSpace(txtMaritalStatus.Text) ? null : txtMaritalStatus.Text.Trim();
                user.HealthStatus = string.IsNullOrWhiteSpace(txtHealthStatus.Text) ? null : txtHealthStatus.Text.Trim();
                user.Position = string.IsNullOrWhiteSpace(txtPosition.Text) ? null : txtPosition.Text.Trim();

                bool success;

                if (isEditMode)
                {
                    success = dbHelper.UpdateUser(user);
                    MessageBox.Show("Пользователь успешно обновлен!",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    success = dbHelper.AddUser(user);
                    MessageBox.Show("Пользователь успешно добавлен!",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                if (success)
                {
                    UserSaved?.Invoke(this, EventArgs.Empty);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ApplyStyles()
        {
            this.BackColor = Color.FromArgb(241, 243, 224); // #F1F3E0
            this.Font = new Font("Comic Sans MS", 9);

            panelMain.BackColor = Color.FromArgb(210, 220, 182); // #D2DCB6

            btnSave.BackColor = Color.FromArgb(161, 188, 152); // #A1BC98
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = new Font("Comic Sans MS", 10, FontStyle.Bold);

            btnCancel.BackColor = Color.FromArgb(210, 220, 182);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font = new Font("Comic Sans MS", 10);

            lblTitle.Font = new Font("Comic Sans MS", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(119, 135, 115); // #778873
        }

        private void UserForm_Load(object sender, EventArgs e)
        {
            // Заполняем ComboBox ролями
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Администратор");
            cmbRole.Items.Add("Менеджер");

            if (!isEditMode)
            {
                cmbRole.SelectedIndex = 1; // По умолчанию "Менеджер"
            }
        }
    }
}