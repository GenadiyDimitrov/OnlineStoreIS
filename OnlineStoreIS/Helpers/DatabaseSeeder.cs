using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineStoreIS.Data;
using OnlineStoreIS.Data.Models;
using static OnlineStoreIS.Helpers.IdentityRequirements;

namespace OnlineStoreIS.Helpers;

public static class DatabaseSeeder
{
    private const int numberOfSeededUsers = 2;
    private const int numberOfSeededSellers = 4;
    private const int numberOfSeededProducts = 40;
    public static async Task SeedDatabaseAsync(IServiceScope scope, IConfiguration configuration)
    {
        var services = scope.ServiceProvider;
        var userManager = services.GetRequiredService<UserManager<StoreUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<StoreDbContext>();

        await IdentitySeedAsync(userManager, roleManager, configuration);
        await ProductsSeedAsync(userManager, dbContext);

    }
    private static async Task IdentitySeedAsync(UserManager<StoreUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration)
    {
        //Add all missing roles
        foreach (var role in RoleNames.Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }
        //Check and add admin user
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

        //Add Test Users
        for (int i = 1; i <= numberOfSeededUsers; i++)
        {
            var userUsername = $"user{i}";
            var storeUser = await userManager.FindByNameAsync(userUsername);

            if (storeUser != null) continue;

            storeUser = new StoreUser
            {
                UserName = userUsername,
            };

            await userManager.CreateAsync(storeUser, "User123!");
            await userManager.AddToRoleAsync(storeUser, RoleNames.Customers);
        }
        //Add Test Sellers
        for (int i = 1; i <= numberOfSeededSellers; i++)
        {
            var sellerUsername = $"seller{i}";
            var storeUser = await userManager.FindByNameAsync(sellerUsername);

            if (storeUser != null) continue;

            storeUser = new StoreUser
            {
                UserName = sellerUsername,
                Fullname = $"Seller #{i}"
            };

            await userManager.CreateAsync(storeUser, "Seller123!");
            await userManager.AddToRoleAsync(storeUser, RoleNames.Sellers);
        }
    }
    public static async Task ProductsSeedAsync(UserManager<StoreUser> userManager, StoreDbContext context)
    {
        var sellers = await userManager
            .GetUsersInRoleAsync(RoleNames.Sellers);

        if (sellers.Count <= 0) return;

        var itemKeys = await context.Products
            .AsNoTracking()
            .Select(p => p.ProductName)
            .Where(p => p.StartsWith("Test_"))
            .ToListAsync();

        var categories = await context.Categories
            .AsNoTracking()
            .Select(x => new { x.Id, x.Name })
            .ToListAsync();

        if (categories.Count <= 0) return;

        var rng = new Random();
        List<Product> products = [];
        for (int i = 1; i <= numberOfSeededProducts; i++)
        {
            string name = $"Test_{i}";
            if (itemKeys.Contains(name)) continue;
            var category = categories[rng.Next(categories.Count)];
            var seller = sellers[rng.Next(sellers.Count)];
            decimal price = rng.Next(199, 9999) / 100m;
            products.Add(new()
            {
                AddedOn = DateTimeOffset.UtcNow,
                CategoryId = category.Id,
                Description =
                $"Name: Test #{i}{Environment.NewLine}" +
                $"Seller: {seller.Fullname}{Environment.NewLine}" +
                $"Category: {category.Name}",
                ImageUrl = "",
                Price = price,
                ProductName = name,
                SellerId = seller.Id
            });
        }
        if (products.Count == 0) return;

        Console.WriteLine("Seeded - {0} products", products.Count);
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}
