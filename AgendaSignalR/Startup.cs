using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AgendaSignalR.Hubs;
using AgendaSignalR.Infrastructure;
using Microsoft.EntityFrameworkCore;
using AgendaSignalR.Infrastructure.Abstract;
using AgendaSignalR.Infrastructure.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using AgendaSignalR.Auth;
using System;
using System.Net.WebSockets;
using System.Threading.Tasks;
using System.Threading;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text;

namespace AgendaSignalR
{
    public class Startup
    {
        public Startup(IHostingEnvironment env)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true)
                .AddEnvironmentVariables();
            Configuration = builder.Build();
        }

        public IConfigurationRoot Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<AgendaContext>(options => options.UseMySQL(Configuration.GetConnectionString("DefaultConnection")));

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.Audience = "http://localhost:61007/"; //this server
                options.Authority = "https://agenda.silviacampo.com/tokena"; //authentication server
                //options.AutomaticAuthenticate = false;
                options.RequireHttpsMetadata = false;
            });

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IEventRepository, EventRepository>();
            services.AddScoped<ILocationRepository, LocationRepository>();
            services.AddScoped<ICommentRepository, CommentRepository>();
            services.AddScoped<IAuthProvider, CustomAuthProvider>();
            services.AddScoped<ITokenProvider, TokenProvider>();

			services.AddSingleton<IWebSocketFactory, WebSocketFactory>();


            // Configure using a sub-section of the appsettings.json file.
            //services.Configure<TokenDomainOptions>(Configuration.GetSection("TokenDomain"));

            // Add framework services.
            services.AddMvc().AddJsonOptions(options => options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);

            services.AddSignalR(options =>
            {
                options.JsonSerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            });

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory, IWebSocketFactory wsfactory)
        {
            loggerFactory.AddConsole(Configuration.GetSection("Logging"));
            loggerFactory.AddDebug();

            //always the first
            PathString pathbase = new PathString("/agendasocket");
            app.UsePathBase(pathbase);

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseBrowserLink();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
            }

            app.UseStaticFiles();

            app.UseJwtSignalRAuthentication();

            app.UseAuthentication();

			var webSocketOptions = new WebSocketOptions()
			{
				KeepAliveInterval = TimeSpan.FromSeconds(120),
				ReceiveBufferSize = 4 * 1024
			};
			app.UseWebSockets(webSocketOptions);

			app.UseSignalR(routes =>
            {
                routes.MapHub<ChatHub>("chat");
                routes.MapHub<EventsHub>("events");
            });

			/* TimerCallback callback = (x) => {
				 var hub = serviceProvider.GetService<IHubContext<TimerHub>>();
				 hub.Clients.All.InvokeAsync("Notify", DateTime.Now);
			 };

			 var timer = new Timer(callback);
			 timer.Change(TimeSpan.FromSeconds(0), TimeSpan.FromSeconds(10));
			 */

			app.Use(async (context, next) =>
			{
				if (context.Request.Path == "/ws")
				{
					if (context.WebSockets.IsWebSocketRequest)
					{
						string username = context.Request.Query["u"];
						string password = context.Request.Query["p"];
						if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
						{
							WebSocket webSocket = await context.WebSockets.AcceptWebSocketAsync();
							wsfactory.Add(webSocket, username, Guid.NewGuid());
							await SendInitialMsgs(context, webSocket);
							await Listen(context, webSocket);
							
						}					
					}
					else
					{
						context.Response.StatusCode = 400;
					}
				}
				else
				{
					await next();
				}

			});

			app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=Index}/{id?}");
            });
        }

		private async Task SendInitialMsgs(HttpContext context, WebSocket webSocket) {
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
			byte[] bytes = Encoding.ASCII.GetBytes(serialisedMessage);
			await webSocket.SendAsync(new ArraySegment<byte>(bytes, 0, bytes.Length), WebSocketMessageType.Text, true, CancellationToken.None);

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

			byte[] bytes2 = Encoding.ASCII.GetBytes(serialisedMessage2);
			await webSocket.SendAsync(new ArraySegment<byte>(bytes2, 0, bytes2.Length), WebSocketMessageType.Text, true, CancellationToken.None);
		}
		   
		private async Task Listen(HttpContext context, WebSocket webSocket)
		{
			var buffer = new byte[1024 * 4];
			WebSocketReceiveResult result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
			while (!result.CloseStatus.HasValue)
			{
				string msg = Encoding.ASCII.GetString(buffer);
				try
				{
					var message = JsonConvert.DeserializeObject<WSMessage>(msg);
					if (message.Type == WSMessageType.Base)
					{
						//save and send to others in same account
					}
					else if (message.Type == WSMessageType.Collar) {
						//save and send to others in same account
					}
				}
				catch (Exception e) { }
				await webSocket.SendAsync(new ArraySegment<byte>(buffer, 0, result.Count), result.MessageType, result.EndOfMessage, CancellationToken.None);

				result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
			}
			await webSocket.CloseAsync(result.CloseStatus.Value, result.CloseStatusDescription, CancellationToken.None);
		}
	}
}
