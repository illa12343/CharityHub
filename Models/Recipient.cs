namespace CharityHub.Models
{
    /// <summary>
    /// Отримувач допомоги — таблиця recipients.
    /// Форма заповнює цей об'єкт, викликає Validate(), а потім зберігає його в базу.
    /// </summary>
    public class Recipient
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Ipn { get; set; }
        public string DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public bool IsIdp { get; set; }              // внутрішньо переміщена особа
        public int ChildrenCount { get; set; }
        public bool HasChildUnder3 { get; set; }
        public string Category { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Notes { get; set; }

        /// <summary>Перевірка даних. Повертає текст помилки або null, якщо все правильно.</summary>
        public string Validate()
        {
            if (LastName == "" || FirstName == "") return "Вкажіть прізвище та ім'я.";
            if (BirthDate > DateTime.Today) return "Дата народження не може бути в майбутньому.";
            if (!Check.Ipn(Ipn)) return "ІПН має складатися рівно з 10 цифр.";
            if (DocumentType == "") return "Виберіть тип документа.";
            if (DocumentNumber.Length < 5) return "Вкажіть номер документа (щонайменше 5 символів).";
            if (!Check.Phone(Phone)) return "Телефон має містити 10–15 цифр, наприклад +380501234567.";
            if (HasChildUnder3 && ChildrenCount == 0) return "Позначено «є діти до 3 років», але кількість дітей 0.";
            if (Category == "") return "Виберіть категорію отримувача.";
            return null;
        }
    }
}
