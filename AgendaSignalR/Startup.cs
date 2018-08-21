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
        public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory)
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
							var buffer = new byte[1024 * 4];
							await webSocket.SendAsync(new ArraySegment<byte>(buffer, 0, 10), WebSocketMessageType.Text, true, CancellationToken.None);
							await Echo(context, webSocket);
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

		private async Task Echo(HttpContext context, WebSocket webSocket)
		{
			var buffer = new byte[1024 * 4];
			WebSocketReceiveResult result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
			while (!result.CloseStatus.HasValue)
			{
				await webSocket.SendAsync(new ArraySegment<byte>(buffer, 0, result.Count), result.MessageType, result.EndOfMessage, CancellationToken.None);

				result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
			}
			await webSocket.CloseAsync(result.CloseStatus.Value, result.CloseStatusDescription, CancellationToken.None);
		}
	}
}
