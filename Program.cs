using CharityHub.Data;
using CharityHub.Forms;
using CharityHub.Services;

namespace CharityHub
{
    /// <summary>
    /// Точка входу: перевіряємо базу даних → вікно входу → головне вікно.
    /// Цикл while дозволяє вийти з облікового запису і увійти знову.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Якщо десь трапиться необроблена помилка — показуємо повідомлення замість аварійного закриття
            Application.ThreadException += (sender, e) => Ui.ShowError(e.Exception);

            string error = Db.CheckConnection();
            if (error != null)
            {
                MessageBox.Show(error, "Charity Hub — немає підключення до бази даних", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                }

                MainForm main = new MainForm();
                Application.Run(main);
                if (!main.LogoutPressed) return;   // вікно просто закрили — виходимо з програми
                AuthService.Logout();
            }
        }
    }
}
