using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PasswordMangerDesktopApp.Services
{
    public static class CryptoService
    {
        // Encrypt string to byte[] using AES
        public static byte[] Encrypt(string plainText, byte[] key, byte[] iv)
        {
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            var encryptor = aes.CreateEncryptor();
            var bytes = Encoding.UTF8.GetBytes(plainText);
            return encryptor.TransformFinalBlock(bytes, 0, bytes.Length);
        }

        // Decrypt byte[] to string
        public static string Decrypt(byte[] cipherText, byte[] key, byte[] iv)
        {
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            var decryptor = aes.CreateDecryptor();
            var bytes = decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
            return Encoding.UTF8.GetString(bytes);
        }

        // Hash password (SHA256 + salt)
        public static (byte[] hash, byte[] salt) HashPassword(string password)
        {
            using var rng = RandomNumberGenerator.Create();
            byte[] salt = new byte[16];
            rng.GetBytes(salt);

            using var sha = SHA256.Create();
            byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(password).Concat(salt).ToArray());
            return (hash, salt);
        }

        // Verify hashed password
        public static bool VerifyPassword(string password, byte[] hash, byte[] salt)
        {
            using var sha = SHA256.Create();
            byte[] newHash = sha.ComputeHash(Encoding.UTF8.GetBytes(password).Concat(salt).ToArray());
            return newHash.SequenceEqual(hash);
        }
    }
}
