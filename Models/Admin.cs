using System;
using System.Security.Cryptography;
using System.Text;

namespace ROC.Models
{
    public class Admin
    {
        public string Username { get; set; }
        public string PasswordHash { get; set; }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public bool VerifyPassword(string password)
        {
            string hash = HashPassword(password);
            return hash.Equals(PasswordHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
