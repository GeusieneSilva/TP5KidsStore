using System.Security.Cryptography;
using System.Text;

namespace TP5KidsStore.Helpers
{
    public static class PasswordHasher
    {
        public static string Hash(string senha)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(senha);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        public static bool Verify(string senha, string hash)
        {
            return Hash(senha) == hash;
        }
    }
}
