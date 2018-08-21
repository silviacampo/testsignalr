using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Threading.Tasks;

namespace AgendaSignalR.Infrastructure
{
	public class WebSocketFactory : IWebSocketFactory
	{
		List<UserWebSocket> List;

		public WebSocketFactory(){
			List = new List<UserWebSocket>();
		}

		//when connect
		public void Add(WebSocket ws, string username, Guid guid)
		{
			List.Add(new UserWebSocket() {
				WebSocket = ws,
				Username = username,
				Guid = guid
			});
		}
		
		//when disconnect
		public void Remove(Guid guid) {
			List.Remove(Client(guid));
		}

		public List<UserWebSocket> All()
		{
			return List;
		}

		public List<UserWebSocket> Group(string username)
		{
			return List.Where(c=>c.Username == username).ToList();
		}

		public UserWebSocket Client(Guid guid)
		{
			return List.First(c => c.Guid == guid);
		}

		public class UserWebSocket {
			public WebSocket WebSocket { get; set; }
			public string Username { get; set; }
			public Guid Guid { get; set; }
		}
	}
}
