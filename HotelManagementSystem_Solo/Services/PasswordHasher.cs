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
        // Label stored at the front of every hash so the format can be recognised.
        private const string AlgorithmName = "PBKDF2";

        // How many times the hash is repeated; more rounds make guessing passwords slower.
        private const int Iterations = 100_000;

        // Random salt length in bytes; the salt makes identical passwords hash differently.
        private const int SaltSizeBytes = 16;

        // Length of the derived hash in bytes (256 bits).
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

            // The stored text has four parts: algorithm, iterations, salt, hash.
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

            // Hash the typed password with the stored salt and iteration count, then compare.
            // FixedTimeEquals takes the same time however many bytes match, which stops
            // timing attacks from revealing how close a guess was.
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
