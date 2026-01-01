using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace panchayath
{
    public class RemoveServerHeaderMiddleware
    {
        private readonly RequestDelegate _next;

        public RemoveServerHeaderMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Remove the 'Server' header
            context.Response.OnStarting(() =>
            {
                context.Response.Headers.Remove("Server");
                return Task.CompletedTask;
            });

            // Call the next middleware in the pipeline
            await _next(context);
        }
    }
}
