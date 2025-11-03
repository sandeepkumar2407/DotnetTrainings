using ASPCoreWebMiddleware.Middlewares;

namespace ASPCoreWebMiddleware
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages().AddRazorRuntimeCompilation();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
            }

            //app.Use(async (context, next) =>
            //{
            //    app.Logger.LogInformation("My Middleware");
            //    await next.Invoke(context);
            //});

            app.Use(async (context, next) =>
            {
                app.Logger.LogInformation("My Middleware 1");//req
                context.Response.Headers.Append("Key", "KPMG"); //It adds the headers in checking the server by going to inspect page.
                await next.Invoke(context);
                //context.Response.Headers.Append("Key", "KPMG"); We can't add this here because the response is already ready.
                app.Logger.LogInformation("My Middleware 11");//res
            });

            app.Use(async (context, next) =>
            {
                app.Logger.LogInformation("My Middleware 2");//req
                context.Response.Headers.Append("Name", "Tax");
                await next.Invoke(context);
                app.Logger.LogInformation("My Middleware 22");//res
            });

            //app.UseMiddleware<MyMiddlewareClass>();
            app.UseMyMiddleware(); 
            app.UseStaticFiles();
            //app.Run(async c => await c.Response.WriteAsync("Welcome"));
            app.UseRouting();

            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();
        }
    }
}
