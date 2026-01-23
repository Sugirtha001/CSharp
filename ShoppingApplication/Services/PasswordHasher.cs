using System.Security.Cryptography;
using System.Text;

namespace ShoppingApplication.Security
{
    /// <summary>
    /// Provides password hashing and verification.
    /// </summary>
    public class PasswordHasher
    {
        /// <summary>
        /// Generates a SHA-256 hash for the specified password.
        /// </summary>
        /// <param name="password">
        /// The plain-text password to hash.
        /// </param>
        /// <returns>
        /// A Base64-encoded string representing the SHA-256 hash of the password.
        /// </returns>
        public string HashPassword(string password)
        {
            using SHA256 sha256 = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            byte[] hash = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }
    }
}
