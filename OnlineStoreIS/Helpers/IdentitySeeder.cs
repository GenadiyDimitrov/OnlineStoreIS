using Microsoft.AspNetCore.Identity;
using OnlineStoreIS.Data;

namespace OnlineStoreIS.Helpers;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var userManager = services.GetRequiredService<UserManager<StoreUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();


        foreach (var role in RoleNames.Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var adminUsername = "administrator";
        var adminUser = await userManager.FindByNameAsync(adminUsername);


        if (adminUser == null)
        {
            var adminFullname = "Store Admin";
            var adminEmail = "admin@online-store.com";
            adminUser = new StoreUser
            {
                UserName = adminUsername,
                Fullname = adminFullname,
                Email = adminEmail,
                EmailConfirmed = true,
            };
            var adminPassword = configuration["Seed:AdminPassword"];
            await userManager.CreateAsync(adminUser, adminPassword ?? "ChangeItAsap!123");
            await userManager.AddToRoleAsync(adminUser, RoleNames.Administrators);
        }

        var userUsername = "user1";
        var normalUser = await userManager.FindByNameAsync(userUsername);

        if (normalUser == null)
        {
            normalUser = new StoreUser
            {
                UserName = userUsername,
            };

            await userManager.CreateAsync(normalUser, "User123!");
            await userManager.AddToRoleAsync(normalUser, RoleNames.Customers);
        }

        var sellerUsername = "seller1";
        var sellerUser = await userManager.FindByNameAsync(sellerUsername);

        if (normalUser == null)
        {
            normalUser = new StoreUser
            {
                UserName = sellerUsername,
            };

            await userManager.CreateAsync(normalUser, "Seller123!");
            await userManager.AddToRoleAsync(normalUser, RoleNames.Sellers);
        }
    }
}
