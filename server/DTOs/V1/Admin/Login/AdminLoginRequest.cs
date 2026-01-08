using System.ComponentModel.DataAnnotations;

namespace server.DTOs.V1.Admin.Login
{
    public partial class AdminLoginRequest
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}