using AgendaSignalR.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace AgendaSignalR.Infrastructure.Abstract
{
    public interface IAuthProvider
    {
        bool Authenticate(string username, string password, bool rememberme, HttpContext context);

        void Logout(HttpContext context);

        void CreateUserAndAccount(Domain.Entities.user user,HttpContext context);

        user GetUser(string email);
    }
}
