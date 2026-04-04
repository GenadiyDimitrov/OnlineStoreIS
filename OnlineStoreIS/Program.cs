using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineStoreIS.Data;
using OnlineStoreIS.Helpers;
using OnlineStoreIS.Services;
using OnlineStoreIS.Services.Interfaces;

namespace OnlineStoreIS;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        var connectionString = builder.Configuration.GetConnectionString("PostgreSQL") ?? builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        builder.Services.AddDbContext<StoreDbContext>(options =>
            options.UseNpgsql(connectionString));

        builder.Services.AddSession();
        builder.Services.AddScoped<IDatabaseLists, DatabaseLists>();
        builder.Services.AddScoped<IDatabaseProduct, DatabaseProduct>();
        builder.Services.AddScoped<IDatabaseCategory, DatabaseCategory>();
        builder.Services.AddScoped<IDatabaseOrders, DatabaseOrders>();
        builder.Services.AddScoped<IDatabaseProductClient, DatabaseProductClient>();
        builder.Services.AddDefaultIdentity<StoreUser>(IdentityRequirements.Configure)
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<StoreDbContext>()
            .AddSignInManager<SignInManager<StoreUser>>()
            .AddUserManager<UserManager<StoreUser>>()
            .AddRoleManager<RoleManager<IdentityRole>>()
            .AddDefaultTokenProviders();

        builder.Services.AddRazorPages();
        builder.Services.AddControllersWithViews();

        var app = builder.Build();


        using (IServiceScope scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<StoreDbContext>();

            dbContext.Database.Migrate();

            var projectService = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
        }
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {

            using var scope = app.Services.CreateScope();
            await DatabaseSeeder.SeedDatabaseAsync(scope, builder.Configuration);
        }
        else
        {

            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();

        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}");
        app.MapRazorPages();

        app.Run();
    }
}
