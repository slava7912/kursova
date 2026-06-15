namespace DAL.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty; // Логін
        public string Password { get; set; } = string.Empty; // Пароль
        public string Role { get; set; } = "User"; // Роль: "Admin" або "User"

        // НОВІ ПОЛЯ: Зв'язок із групою (необов'язковий)
        public int? GroupId { get; set; }
        public Group? Group { get; set; }
    }
}