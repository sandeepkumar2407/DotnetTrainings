using ASPComplexDataDBFirst.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;

namespace ASPComplexDataDBFirst
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<HrContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("mycon")));

            builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<NewAuthDBContext>();
            builder.Services.AddDbContext<NewAuthDBContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("mycon1")));
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();    

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            using(var scope = app.Services.CreateScope())
            {
                var rolemanager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var roles = new[] { "Admin", "User" };
                foreach(var role in roles)
                {
                    if(!await rolemanager.RoleExistsAsync(role))
                    {
                        await rolemanager.CreateAsync(new IdentityRole(role));
                    }
                }
            }

            using(var scope = app.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
                string email = "admin@admin.com";
                if(await userManager.FindByEmailAsync(email) == null)
                {
                    var user = new IdentityUser();
                    user.Email = email;
                    user.UserName = email;
                    await userManager.CreateAsync(user, "Admin@12345");
                    await userManager.AddToRoleAsync(user, "Admin");
                }
            }
            app.MapRazorPages();
            app.Run();
        }
    }
}