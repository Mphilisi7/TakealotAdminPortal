using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TakealotAdminPortal.Models;
using TakealotAdminPortal.Services;

namespace TakealotAdminPortal
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        // Configure services
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();

            // EF Core DbContext
            services.AddDbContext<TakealotDbContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            // Session + HttpContextAccessor
            services.AddSession();
            services.AddHttpContextAccessor();

            // Custom password hasher
            services.AddScoped<IPasswordHasher, Sha256PasswordHasher>();
        }

        // Configure middleware
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            app.UseAuthorization();

            // Simple guard middleware
            app.Use(async (context, next) =>
            {
                var path = context.Request.Path.Value?.ToLower() ?? "";
                var isAccount = path.StartsWith("/account");
                if (!isAccount && !path.StartsWith("/home") && context.Session.GetInt32("UserId") is null)
                    context.Response.Redirect("/Account/Login");
                else
                    await next();
            });

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
