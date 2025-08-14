namespace Quran.Middleware
{
    public class LogRequestMiddleware
    {
        private readonly RequestDelegate _request;

        public LogRequestMiddleware(RequestDelegate request)
        {
            _request = request;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine($"[Middleware] Incoming request: {context.Request.Method} {context.Request.Path}");

            await _request(context);

            Console.WriteLine($"[Middleware] Response status: {context.Response.StatusCode}");
        }
    }
}