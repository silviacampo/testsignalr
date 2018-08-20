//https://weblogs.asp.net/ricardoperes/signalr-in-asp-net-core

using AgendaSignalR.Domain.Entities;
using AgendaSignalR.DTO;
using AgendaSignalR.Infrastructure.Abstract;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AgendaSignalR.Hubs
{
    public class EventsHub : Hub
    {
        private IEventRepository repository;
        private IAuthProvider authProvider;

        public EventsHub(IEventRepository repo, IAuthProvider auth)
        {
            repository = repo;
            authProvider = auth;
        }

        public async Task Send(string message)
        {
            await this.Clients.All.InvokeAsync("Send", message);
            //await this.Clients.Group("groupName").InvokeAsync("Send", message);
            //await this.Clients.Client("id").InvokeAsync("Send", message);
        }

        //[Authorize(JwtBearerDefaults.AuthenticationScheme)]
        public async Task Get(string message)
        {
            GetEventsInput input = JsonConvert.DeserializeObject<GetEventsInput>(message);

            int page = input.page;

            string name = ""; // User.Identities.First().Claims.First(c => c.Type.ToLower() == "name").Value;

            bool passed = page < 0;

            aevent[] items;

            int pagesize = 10;

            if (passed)
            {
                var list = repository.Events.Where(e => (name == "" || e.user.email == name) && e.startTime < DateTime.Now).OrderByDescending(e => e.startTime);

                items = list.Skip((Math.Abs(page) - 1) * pagesize).Take(pagesize).ToArray();
            }
            else
            {
                var list = repository.Events.Where(e => (name == "" || e.user.email == name) && e.startTime >= DateTime.Now).OrderBy(e => e.startTime);

                items = list.Skip(page * pagesize).Take(pagesize).ToArray();
            }

            string test = JsonConvert.SerializeObject(items, Formatting.None,
new JsonSerializerSettings
{
    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
});
            await this.Clients.All.InvokeAsync("Send", JsonConvert.SerializeObject(items, Formatting.None, new JsonSerializerSettings{ReferenceLoopHandling = ReferenceLoopHandling.Ignore}));
        }

        public override Task OnConnectedAsync()
        {
            this.Groups.AddAsync(this.Context.ConnectionId, "groupName");

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            return base.OnDisconnectedAsync(exception);
        }

    }
}
