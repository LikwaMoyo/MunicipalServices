using System.Security.Cryptography;

namespace MunicipalServices.Classes
{
    /// <summary>
    /// Handles password hashing, salting, and verification securely.
    /// Uses PBKDF2 with SHA256 for strong password security.
    /// </summary>
    public static class PasswordHasher
    {
        /// <summary>
        /// Default PBKDF2 iterations for security
        /// </summary>
        private const int DefaultIterations = 100_000;

        /// <summary>
        /// Length of the salt in bytes
        /// </summary>
        private const int SaltSize = 32;

        /// <summary>
        /// Length of the hash in bytes
        /// </summary>
        private const int HashSize = 32;

        //---------------------------------------------------------------------//
        /// <summary>
        /// Generates a cryptographically secure random salt.
        /// </summary>
        /// <returns>Base64-encoded salt string</returns>
        public static string GenerateSalt()
        {
            byte[] saltBytes = new byte[SaltSize];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Hashes a password with a given salt using PBKDF2-SHA256.
        /// </summary>
        /// <param name="password">The plaintext password</param>
        /// <param name="salt">The Base64-encoded salt</param>
        /// <param name="iterations">Number of PBKDF2 iterations (default 100,000)</param>
        /// <returns>Base64-encoded hash</returns>
        public static string HashPassword(string password, string salt, int iterations = DefaultIterations)
        {
            byte[] saltBytes = Convert.FromBase64String(salt);

            using (var deriveBytes = new Rfc2898DeriveBytes(password, saltBytes, iterations, HashAlgorithmName.SHA256))
            {
                byte[] hashBytes = deriveBytes.GetBytes(HashSize);
                return Convert.ToBase64String(hashBytes);
            }
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Verifies a password securely against a stored hash and salt.
        /// </summary>
        /// <param name="password">Plain-text password entered by user.</param>
        /// <param name="storedHash">The stored Base64-encoded password hash.</param>
        /// <param name="storedSalt">The stored Base64-encoded salt.</param>
        /// <returns>True if password is correct; otherwise, false.</returns>
        public static bool VerifyPassword(string password, string storedHash, string storedSalt)
        {
            byte[] saltBytes = Convert.FromBase64String(storedSalt);
            byte[] storedHashBytes = Convert.FromBase64String(storedHash);

            // Derive hash from provided password
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, DefaultIterations, HashAlgorithmName.SHA256))

            {
                byte[] computedHash = pbkdf2.GetBytes(32);

                // Constant-time comparison (prevents timing attacks)
                return CryptographicOperations.FixedTimeEquals(computedHash, storedHashBytes);
            }
        }

        //---------------------------------------------------------------------//
        /// <summary>
        /// Generates a secure password hash and salt for new user registration.
        /// </summary>
        /// <param name="password">The plaintext password</param>
        /// <param name="salt">Output: generated salt</param>
        /// <param name="hash">Output: resulting hash</param>
        public static void CreatePasswordHash(string password, out string salt, out string hash)
        {
            salt = GenerateSalt();
            hash = HashPassword(password, salt);
        }
    }
}
//---------------------------------------------[...]---------------------------------------------//