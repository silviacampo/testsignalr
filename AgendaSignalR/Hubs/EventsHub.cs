//https://weblogs.asp.net/ricardoperes/signalr-in-asp-net-core

using AgendaSignalR.Domain.Entities;
using AgendaSignalR.DTO;
using AgendaSignalR.Infrastructure;
using AgendaSignalR.Infrastructure.Abstract;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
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

		[Authorize(JwtBearerDefaults.AuthenticationScheme)]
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
			string username = this.Context.Connection.GetHttpContext().Request.Query["u"];
			string password = this.Context.Connection.GetHttpContext().Request.Query["p"];
			//authProvider.Authenticate(username, password, this.Context.Connection.GetHttpContext());

			//each device connected is in a group name by the username of the client
			this.Groups.AddAsync(this.Context.ConnectionId, username);

			//Task.Run(() => SendInitilizationData());
			
			return base.OnConnectedAsync();
        }

		public void AfterConnected()
		{
			// if(stuff) -- whatever if/else first user/last user logic
			// {
			this.Clients.All.InvokeAsync("Send", "test");
			// }
		}

		private async Task SendInitilizationData()
		{
			var task1 = this.Clients.All.InvokeAsync("Send", "test");

			var mockItems = new List<Base>
			{
				new Base { Id = Guid.NewGuid().ToString(), Name="Bluegiga CR Demo", IsConnected= true, IsPlugged = true, IsCharging = true, Battery=80, HasBattery = true, Radio=50, Text = "First item", Description="This is an item description." },
				new Base { Id = Guid.NewGuid().ToString(), Name="[TV] Samsung 7 Series (55) 2", IsConnected= false, IsPlugged = false, IsCharging = false, Battery=0, HasBattery = true, Radio=80, Text = "Second item", Description="This is an item description." },
			};
			string serialisedText = JsonConvert.SerializeObject(mockItems);
			var msg = new WSMessage
			{
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.Bases,
				Text = serialisedText,
				UserId = "system"
			};

			string serialisedMessage = JsonConvert.SerializeObject(msg);
			
			var task2 =  Send(serialisedMessage);
			
			var mockCollars = new List<Collar>
			{
				new Collar { Id = Guid.NewGuid().ToString(), Name="Peppa", IsConnected= true, IsGPSConnected= false, Battery=100, Radio=90, Description="This is an item description." },
				new Collar { Id = Guid.NewGuid().ToString(), Name="Hunter", IsConnected= false, IsGPSConnected = true,  Battery=50, Radio=20, Description="This is an item description." },
			};
			string serialisedText2 = JsonConvert.SerializeObject(mockCollars);
			var msg2 = new WSMessage
			{
				MessagDateTime = DateTime.Now,
				Type = WSMessageType.Collars,
				Text = serialisedText2,
				UserId = "system"
			};

			string serialisedMessage2 = JsonConvert.SerializeObject(msg2);
			var task3 = Send(serialisedMessage2);

			await Task.WhenAll(task1, task2, task3);
		}

		public override Task OnDisconnectedAsync(Exception exception)
        {
			return base.OnDisconnectedAsync(exception);
        }

    }
}
