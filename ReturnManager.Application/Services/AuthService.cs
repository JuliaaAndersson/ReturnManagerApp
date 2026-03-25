using ReturnManager.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReturnManager.Application.Services
{
    public class AuthService : IAuthService
    {
        private string _username = "Solsken";
        private string _password = "2026";
        public bool Login(string username, string password)
        {
            return username == _username && password == _password;
        }
    }
}
