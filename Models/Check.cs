using System.Text.RegularExpressions;

namespace CharityHub.Models
{
    /// <summary>
    /// Прості перевірки формату даних. Використовуються у формах отримувачів, донорів і волонтерів.
    /// Порожнє значення вважається правильним, бо ці поля необов'язкові.
    /// </summary>
    public static class Check
    {
        /// <summary>Телефон: 10–15 цифр, можна з «+» на початку (наприклад, +380501234567).</summary>
        public static bool Phone(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return true;
            return Regex.IsMatch(text.Replace(" ", ""), @"^\+?\d{10,15}$");
        }

        /// <summary>Email вигляду «ім'я@домен.ua».</summary>
        public static bool Email(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return true;
            return Regex.IsMatch(text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        /// <summary>ІПН — рівно 10 цифр.</summary>
        public static bool Ipn(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return true;
            return Regex.IsMatch(text.Trim(), @"^\d{10}$");
        }
    }
}
