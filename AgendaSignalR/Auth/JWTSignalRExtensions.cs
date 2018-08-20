using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AgendaSignalR.Auth
{
    /// <summary>
    /// Middleware to intercept a query string bearer token value (since SignalR isn't
    /// able to use a Header) into an auth header so that the Jwt header can handle it.
    /// </summary>
    public static class JwtSignalRExtensions
    {
        public static IApplicationBuilder UseJwtSignalRAuthentication(this IApplicationBuilder app)
        {
            return app.UseMiddleware<JwtSignalRAuthentication>();
        }
    }

public class JwtSignalRAuthentication
{
    private readonly RequestDelegate _next;
        private static readonly String AUTH_QUERY_STRING_KEY = "authtoken";

        public JwtSignalRAuthentication(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
            IHeaderDictionary headers = context.Response.Headers;

            if (context.Request.QueryString.HasValue)
            {

                var token = context.Request.QueryString.Value
                    .Split('&')
                    .SingleOrDefault(x => x.Contains(AUTH_QUERY_STRING_KEY))?
                    .Split('=')
                    .Skip(1)
                    .First();

                if (!string.IsNullOrWhiteSpace(token))
                {
                    headers.Remove("Authorization");
                    headers["Authorization"] = $"Bearer {token}";
                }

            }

            await _next(context);


    }
}

}
