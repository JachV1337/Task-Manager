using System;
using System.Collections.Generic;
using System.Text;

namespace Task_Manager.Services
{
    public class AuthService
    {
        public bool isLoggedIn { get; private set; } = false;

        public async Task<bool> LoginAsync(string email, string password)
        {
            await Task.Delay(500); // Simulate a network call
            if (email == "admin@test.pl" && password == "admin")
            {
                isLoggedIn = true;
                return true;
            }
            return false;
        }
        public void Logout()
        {
            isLoggedIn = false;
        }
    }
}
