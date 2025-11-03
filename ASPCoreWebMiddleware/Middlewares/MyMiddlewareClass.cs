namespace ASPCoreWebMiddleware.Middlewares
{
    public class MyMiddlewareClass
    {
        RequestDelegate _next;
        ILogger<MyMiddlewareClass> _logger;

        public MyMiddlewareClass(RequestDelegate next,ILogger<MyMiddlewareClass> logger)
        { 
            _next = next;
            _logger = logger;
        }

        //public void Invoke(HttpContext context)
        //{
        //    _next(context);
        //}

        public async Task Invoke(HttpContext context)
        {
            _logger.LogInformation($"My Middleware Req {DateTime.Now.ToString("hh:mm:ss:ffff")}");
            await _next(context);
            _logger.LogInformation($"My Middleware Res {DateTime.Now.ToString("hh:mm:ss:ffff")}");
        }
    }
    public static class MyExtensions
    {
        public static IApplicationBuilder UseMyMiddleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<MyMiddlewareClass>();
        }
    }
}
