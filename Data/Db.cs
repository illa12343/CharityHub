using System.Data;
using MySqlConnector;

namespace CharityHub.Data
{
    /// <summary>
    /// Єдиний клас для роботи з базою даних MySQL.
    /// Усі форми та сервіси виконують SQL-запити лише через ці методи.
    /// Значення завжди передаються як параметри (@назва) — це захист від SQL Injection.
    /// </summary>
    public static class Db
    {
        // Рядок підключення до MySQL у XAMPP (користувач root без пароля — налаштування XAMPP за замовчуванням).
        // Якщо у вас інший порт або пароль — змініть тут.
        public const string ConnectionString =
            "Server=localhost;Port=3306;Database=charity_hub_db;User ID=root;Password=;";

        /// <summary>Створює і відкриває нове з'єднання з базою.</summary>
        public static MySqlConnection Open()
        {
            MySqlConnection connection = new MySqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        /// <summary>Створює параметр запиту. null перетворюється на NULL у базі.</summary>
        public static MySqlParameter P(string name, object value)
        {
            return new MySqlParameter(name, value ?? DBNull.Value);
        }

        /// <summary>SELECT → таблиця DataTable (її можна одразу показати в DataGridView).</summary>
        public static DataTable GetTable(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = Open())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                DataTable table = new DataTable();
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    adapter.Fill(table);
                return table;
            }
        }

        /// <summary>INSERT / UPDATE / DELETE. Повертає кількість змінених рядків.</summary>
        public static int Execute(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = Open())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                return command.ExecuteNonQuery();
            }
        }

        /// <summary>Запит, що повертає одне значення (COUNT, SUM, MAX…).</summary>
        public static object GetValue(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = Open())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                return command.ExecuteScalar();
            }
        }

        /// <summary>
        /// Виконує запит усередині транзакції (використовується в сервісах складу та видачі).
        /// Повертає перше значення результату (або null).
        /// </summary>
        public static object Run(MySqlConnection connection, MySqlTransaction transaction,
                                 string sql, params MySqlParameter[] parameters)
        {
            using (MySqlCommand command = new MySqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddRange(parameters);
                return command.ExecuteScalar();
            }
        }

        /// <summary>
        /// Перевірка під час запуску програми: чи працює MySQL і чи імпортовано базу.
        /// Повертає null, якщо все добре, або текст помилки.
        /// </summary>
        public static string CheckConnection()
        {
            try
            {
                GetValue("SELECT COUNT(*) FROM users");

                // У XAMPP за замовчуванням пакет обмежено 1 МБ — пробуємо збільшити, щоб зберігалися фото до 5 МБ
                try { Execute("SET GLOBAL max_allowed_packet = 16777216"); } catch (MySqlException) { }
                return null;
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1049 || ex.Number == 1146)
                    return "Базу даних charity_hub_db не знайдено або таблиці не створені.\n" +
                           "Імпортуйте файл Database\\charity_hub_db.sql через phpMyAdmin.";
                return "Не вдалося підключитися до MySQL.\nЗапустіть MySQL у XAMPP Control Panel і перезапустіть програму.\n\n" + ex.Message;
            }
        }
    }
}
