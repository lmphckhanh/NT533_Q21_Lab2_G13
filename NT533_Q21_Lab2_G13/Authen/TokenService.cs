using System;
using System.Collections.Generic;
using System.Text;

namespace NT533_Q21_Lab2_G13.Authen
{
    internal class TokenService
    {
        public async Task<(bool, string)> GetTokenAsync(string username, string password)
        {
            string name = username;
            string pass = password;

            AuthService auth = new AuthService();

            (bool success, string message) result = await auth.PostLoginAsync(name, pass);

            return (result.success, result.message);
        }
    }
}
