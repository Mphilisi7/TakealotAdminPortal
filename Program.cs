using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TakealotAdminPortal.Models;
using TakealotAdminPortal.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// EF Core
builder.Services.AddDbContext<TakealotDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Sessions + HttpContextAccessor
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

// App services
builder.Services.AddScoped<IPasswordHasher, Sha256PasswordHasher>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

// simple guard for /Admin area-style controllers (session-based)
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLower() ?? "";
    var isAccount = path.StartsWith("/account");
    if (!isAccount && !path.StartsWith("/home") && context.Session.GetInt32("UserId") is null)
        context.Response.Redirect("/Account/Login");
    else
        await next();
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
