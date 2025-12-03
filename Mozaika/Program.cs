using System;
using System.Windows.Forms;

namespace MaterialInventoryApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += (sender, e) =>
            {
                MessageBox.Show($"Неожиданная ошибка: {e.Exception.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            // Показываем форму авторизации
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Если авторизация успешна, запускаем главную форму
                    Application.Run(new MainForm(loginForm.LoggedInUser));
                }
                else
                {
                    Application.Exit();
                }
            }
        }
    }
}