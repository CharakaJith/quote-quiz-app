using System.Security.Cryptography;
using System.Text;

namespace server.Helpers
{
    public static class PasswordHelpers
    {
        /// <summary>
        /// Hashes a plain-text password using SHA256 and returns a Base64 string.
        /// </summary>
        /// <param name="password">The plain text password to hash</param>
        /// <returns>Base64-encoded SHA256 hash of the password</returns>
        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }
    }
}