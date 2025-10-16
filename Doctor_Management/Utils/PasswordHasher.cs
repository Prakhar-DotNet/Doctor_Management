using System;
using System.Security.Cryptography;
using System.Text;

namespace Doctor_Management.Utils
{
    public static class PasswordHasher
    {
        // Size of salt
        private const int SaltSize = 16;

        // Size of hash
        private const int HashSize = 20;

        // Number of iterations
        private const int Iterations = 10000;

        // Hash a password
        public static string HashPassword(string password)
        {
            // Create salt
            byte[] salt;
            new RNGCryptoServiceProvider().GetBytes(salt = new byte[SaltSize]);

            // Create hash
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations);
            var hash = pbkdf2.GetBytes(HashSize);

            // Combine salt and hash
            var hashBytes = new byte[SaltSize + HashSize];
            Array.Copy(salt, 0, hashBytes, 0, SaltSize);
            Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);

            // Convert to base64
            var base64Hash = Convert.ToBase64String(hashBytes);

            return base64Hash;
        }

        // Verify a password against a hash
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            // Check if hashedPassword is null or empty
            if (string.IsNullOrEmpty(hashedPassword))
            {
                return false;
            }

            // Get hash bytes
            var hashBytes = Convert.FromBase64String(hashedPassword);

            // Get salt
            var salt = new byte[SaltSize];
            Array.Copy(hashBytes, 0, salt, 0, SaltSize);

            // Create hash with given salt
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations);
            byte[] hash = pbkdf2.GetBytes(HashSize);

            // Compare hashes
            for (var i = 0; i < HashSize; i++)
            {
                if (hashBytes[i + SaltSize] != hash[i])
                {
                    return false;
                }
            }

            return true;
        }

        // Simple SHA256 hashing (alternative method)
        public static string HashPasswordSimple(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        // Verify password with simple SHA256 hashing
        public static bool VerifyPasswordSimple(string password, string hashedPassword)
        {
            var hashedInput = HashPasswordSimple(password);
            return hashedInput == hashedPassword;
        }
    }
}