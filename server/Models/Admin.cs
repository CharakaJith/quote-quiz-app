using server.Enums;

namespace server.Models
{
    public class Admin
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public  required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public required AdminRole Role { get; set; } = AdminRole.Moderator;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}