using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Security.Hashing
{
    public class HashingHelper
    {
        public static void CreatePassword(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var Hmac = new System.Security.Cryptography.HMACSHA512())
            {
                passwordSalt = Hmac.Key;
                passwordHash = Hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }
        public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using (var Hmac= new System.Security.Cryptography.HMACSHA512(passwordSalt))
            {
                var compuredHash = Hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
                for (int i = 0; i < compuredHash.Length; i++)
                {
                    if (compuredHash[i]!= passwordHash[i])
                    {
                        return false;
                    }

                }
            }
            return true;
        }
    }
}
