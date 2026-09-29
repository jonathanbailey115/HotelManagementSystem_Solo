using System;
using System.Security.Cryptography;

namespace HotelManagementSystem_Solo.Services
{
    /// <summary>
    /// Turns passwords into hashes and checks passwords against hashes using PBKDF2 with SHA-256.
    /// The stored text is PBKDF2$&lt;iterations&gt;$&lt;saltBase64&gt;$&lt;hashBase64&gt;.
    /// Plain passwords are never stored or logged.
    /// </summary>
    public static class PasswordHasher
    {
        private const string AlgorithmName = "PBKDF2";
        private const int Iterations = 100_000;
        private const int SaltSizeBytes = 16;
        private const int HashSizeBytes = 32;

        /// <summary>
        /// Hashes a plain password and returns the text to store in the PasswordHash column.
        /// A new random salt is used every time.
        /// </summary>
        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSizeBytes);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSizeBytes);

            return $"{AlgorithmName}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        /// <summary>
        /// Checks a plain password against a stored hash. Returns false rather than throwing
        /// if the stored value is not in the expected format.
        /// </summary>
        public static bool Verify(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
            {
                return false;
            }

            string[] parts = storedHash.Split('$');
            if (parts.Length != 4 || parts[0] != AlgorithmName)
            {
                return false;
            }

            if (!int.TryParse(parts[1], out int storedIterations) || storedIterations <= 0)
            {
                return false;
            }

            byte[] salt;
            byte[] expectedHash;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expectedHash = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                storedIterations,
                HashAlgorithmName.SHA256,
                expectedHash.Length);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
    }
}
