using System.Data;
using System.Security.Cryptography;
using CharityHub.Data;
using CharityHub.Models;

namespace CharityHub.Services
{
    /// <summary>
    /// Авторизація і робота з паролями.
    /// У базі зберігається не пароль, а його хеш у вигляді «сіль:хеш» (обидві частини в Base64).
    /// Хеш рахується алгоритмом PBKDF2 (SHA-256, 100 000 повторів). Відновити пароль із хешу неможливо.
    /// </summary>
    public static class AuthService
    {
        private const int Iterations = 100000;

        /// <summary>Користувач, який зараз працює в програмі.</summary>
        public static User CurrentUser { get; private set; }

        /// <summary>Чи має поточний користувач права адміністратора.</summary>
        public static bool IsAdmin => CurrentUser != null && CurrentUser.IsAdmin;

        /// <summary>
        /// Вхід у систему. Якщо логін або пароль невірні — кидає виняток із поясненням.
        /// </summary>
        public static void Login(string login, string password)
        {
            if (login.Trim() == "" || password == "")
                throw new Exception("Введіть логін і пароль.");

            DataTable table = Db.GetTable("SELECT * FROM users WHERE login = @login", Db.P("@login", login.Trim()));

            // Однакове повідомлення для «немає логіна» і «невірний пароль» — так безпечніше
            if (table.Rows.Count == 0 || !VerifyPassword(password, table.Rows[0]["password_hash"].ToString()))
                throw new Exception("Невірний логін або пароль.");

            DataRow row = table.Rows[0];
            CurrentUser = new User
            {
                Id = Convert.ToInt32(row["id"]),
                Login = row["login"].ToString(),
                FullName = row["full_name"].ToString(),
                Role = row["role"].ToString()
            };
        }

        public static void Logout()
        {
            CurrentUser = null;
        }

        /// <summary>Створює хеш нового пароля (з випадковою сіллю).</summary>
        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Перевірка пароля: беремо сіль зі збереженого рядка, рахуємо хеш введеного пароля
        /// і порівнюємо з тим, що зберігається в базі.
        /// </summary>
        public static bool VerifyPassword(string password, string storedHash)
        {
            string[] parts = storedHash.Split(':');
            if (parts.Length != 2) return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expected = Convert.FromBase64String(parts[1]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
    }
}
