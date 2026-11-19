namespace CharityHub.Models
{
    /// <summary>Користувач програми (працівник фонду) — таблиця users.</summary>
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }   // "admin" або "worker"

        public bool IsAdmin => Role == "admin";
        public string RoleName => IsAdmin ? "Адміністратор" : "Працівник фонду";
    }
}
