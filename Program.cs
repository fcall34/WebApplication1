using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using Microsoft.AspNetCore.Identity;
using WebApplication1.Data;
using WebApplication1.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;

namespace WebApplication1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // DB
            builder.Services.AddDbContext<LosNicosApointDateContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("Apointdate"))
            );

            // Identity
            builder.Services
                .AddDefaultIdentity<WebApplication1User>(options =>
                {
                    options.SignIn.RequireConfirmedAccount = false;
                })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<LosNicosApointDateContext>();

            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();  

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

      
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}"
            );

            app.MapRazorPages(); 

            app.Run();

        }
    }
}
