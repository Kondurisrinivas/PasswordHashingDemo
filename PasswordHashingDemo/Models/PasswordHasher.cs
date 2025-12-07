using System.Security.Cryptography;
using System.Text;
namespace PasswordHashingDemo.Models
{
    public static class PasswordHasher
    {
        public static void CreatePasswordHash(string password,out byte[] passwordHash,out byte[] passwordsalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordsalt = hmac.Key;
                byte[] passwordbytes = Encoding.UTF8.GetBytes(password);
                passwordHash = hmac.ComputeHash(passwordbytes); 
            }
        }

        public static bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedsalt)
        {
            using(var hmac = new HMACSHA512(storedsalt))
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                byte[] computedHash = hmac.ComputeHash(passwordBytes);
                bool hashesMatch = computedHash.SequenceEqual(storedHash);
                return hashesMatch;
            }
        }
    }
}
