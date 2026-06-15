namespace BLL.DTOs
{
    public class UserDTO
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        
        // НОВЕ ПОЛЕ
        public int? GroupId { get; set; }
        
        public string? Token { get; set; }
    }
}