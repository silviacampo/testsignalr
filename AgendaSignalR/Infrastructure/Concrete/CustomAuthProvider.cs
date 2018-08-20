using AgendaSignalR.Domain.Entities;
using AgendaSignalR.Infrastructure.Abstract;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using static Microsoft.AspNetCore.Hosting.Internal.HostingApplication;

namespace AgendaSignalR.Infrastructure.Concrete
{
    public class CustomAuthProvider : IAuthProvider
    {
        private IUserRepository repository;
        public CustomAuthProvider(IUserRepository repository)
        {
            this.repository = repository;

        }

        public bool Authenticate(string username, string password, bool rememberme, HttpContext context)
        {
            int user_id = 0;
            bool result = ValidateUser(username, password, context, out user_id); 
            if (result)
            {
                Claim[] claims = new[]
        {
            new Claim("Name", username),
            new Claim("User_Id", user_id.ToString()),
        };
                var identity = new ClaimsIdentity(claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);
                context.Authentication.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity)).Wait();

            }
            return result;
        }

        private bool ValidateUser(string username, string password, HttpContext context, out int userid)
        {
            if (this.repository.Users.ToList().Exists(m => m.username == username && m.password == password)) {
                userid = this.repository.Users.FirstOrDefault(m => m.username == username && m.password == password).ID;
                return true;
            }
            else
            {
                userid = 0;
                return false;
            }
        }

        public void Logout(HttpContext context)
        {
            context.Authentication.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).Wait();
        }

        public void CreateUserAndAccount(Domain.Entities.user user, HttpContext context)
        {
                this.repository.SaveUser(user);            
        }

        public user GetUser(string email)
        {
           return this.repository.Users.First(u => u.email == email);
        }
    }
}
