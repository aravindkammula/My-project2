using System.Diagnostics;
using Serilog;

namespace ProductsWebApi.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            var request = context.Request;
            Log.Information($"➡️ Request {context.TraceIdentifier}: {request.Method} {request.Path}");

            await _next(context);

            stopwatch.Stop();

            Log.Information($"⬅️ Response {context.TraceIdentifier}:: {context.Response.StatusCode} in {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
