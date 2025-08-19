using System.Security.Cryptography;
using System.Text;

namespace TakealotAdminPortal.Services
{
    public class Sha256PasswordHasher : IPasswordHasher
    {
        public string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return string.Concat(bytes.Select(b => b.ToString("x2")));
        }
    }
}

