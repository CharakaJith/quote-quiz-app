namespace server.DTOs.V1.Admin.Login
{
    public partial class AdminLoginResponse
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Role { get; set; }
        public required string Token { get; set; }
    }
}