using AgendaSignalR.Infrastructure.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
//using AgendaSignalR.Models;
using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Net.Http.Headers;
using AgendaSignalR.Domain.Entities;
using Microsoft.Extensions.Options;

namespace AgendaSignalR.Infrastructure.Concrete
{
    public class TokenProvider : ITokenProvider
    {
        private HttpClient client;

 /*       

        public TokenProvider(IOptions<TokenDomainOptions> domainOptions)
        {
            client = new HttpClient();
            //para fiddler:
            //client.BaseAddress = new Uri("http://localhost.fiddler:8086");            
            client.BaseAddress = new Uri(domainOptions.Value.Issuer);
        }

        public void ChangePassword(string oldpassword, user model)
        {
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var registerModel = new { Email = model.email, OldPassword = oldpassword, NewPassword = model.password, ConfirmPassword = model.password };
            client.PostAsJsonAsync("tokena/changepsw", registerModel).Wait();
        }

        public void Register(RegisterModel model)
        {
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var registerModel = new { Email = model.email, Password = model.password, ConfirmPassword = model.password, IsAdministrator = false };
            client.PostAsJsonAsync("tokena/register", registerModel).Wait();
        }
 */   }
}
