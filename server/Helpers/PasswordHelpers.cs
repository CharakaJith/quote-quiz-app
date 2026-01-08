using BCrypt.Net;

namespace server.Helpers
{
    public static class PasswordHelpers
    {
        /// <summary>
        /// Hashes a plain-text password using bcrypt.
        /// </summary>
        /// <param name="password">The plain text password to hash</param>
        /// <returns>Hashed password (includes salt)</returns>
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }


        /// <summary>
        /// Verifies a plain-text password against a stored bcrypt hash.
        /// </summary>
        /// <param name="password">The plain text password to verify</param>
        /// <param name="passwordHash">Hashed password saved in the database</param>
        /// <returns>True if the password matches the hash, false otherwise</returns>
        public static bool VerifyPassword(string password, string passwordHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }
    }
}