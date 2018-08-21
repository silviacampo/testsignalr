using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Threading.Tasks;

namespace AgendaSignalR.Infrastructure
{
    public interface IWebSocketFactory
    {
		void Add(WebSocket ws, string username, Guid guid);
		void Remove(Guid guid);
		List<WebSocketFactory.UserWebSocket> All();
		List<WebSocketFactory.UserWebSocket> Group(string username);
		WebSocketFactory.UserWebSocket Client(Guid guid);
	}
}
