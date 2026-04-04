using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineStoreIS.Data;
using OnlineStoreIS.Data.Models;
using OnlineStoreIS.Helpers;
using OnlineStoreIS.Models;
using OnlineStoreIS.Services.Interfaces;
using static OnlineStoreIS.Helpers.IdentityRequirements;

namespace OnlineStoreIS.Services
{
    public class DatabaseLists(StoreDbContext context, UserManager<StoreUser> userManager) : IDatabaseLists
    {
        public async Task<List<Category>> GetCategoriesAsync() => await context.Categories
            .AsNoTracking()
            .ToListAsync();
        public async Task<IEnumerable<SellerData>> GetSellersAsync() => (await userManager.GetUsersInRoleAsync(RoleNames.Sellers))
            .Where(s => !string.IsNullOrWhiteSpace(s.Fullname))
            .Select(s => new SellerData(s.Id, s.Fullname!));
        public async Task<List<ProductClient>> GetTrackingCartAsync(string userId)
        {
            return await context.ProductsClients
                .Where(pc => pc.ClientId == userId)
                .Include(pc => pc.Product)
                .AsNoTracking()
                .Where(pc => !pc.Product.IsDeleted)
                .ToListAsync();
        }
        public async Task<List<BaseProductViewModel>> GetCartAsync(string userId)
        {
            return await context.ProductsClients
                .Where(pc => pc.ClientId == userId)
                .Include(pc => pc.Product)
                .AsNoTracking()
                .Where(pc => !pc.Product.IsDeleted)
                .Select(pc => new BaseProductViewModel()
                {
                    Id = pc.ProductId,
                    ImageUrl = pc.Product.ImageUrl,
                    Price = pc.Product.Price,
                    ProductName = pc.Product.ProductName,
                    HasBought = true,
                    Quantity = pc.Quantity
                })
                .ToListAsync();
        }
        public async Task<List<Order>> GetOrdersAsync(string? userId = null)
        {
            var query = context.Orders
             .AsNoTracking();
            if (userId != null)
                return await query
                    .Where(o => o.ClientId == userId)
                    .ToListAsync();


            return await query
             .Include(o => o.Client)
             .ToListAsync();
        }

        public async Task<ProductPageViewModel> GetAllProductsAsync(
            string userId,
            int? categoryId,
            string? sellerId,
            int page = 1)
        {
            const int pageSize = 8;

            IQueryable<Product> query = context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.Seller);

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(sellerId))
            {
                query = query.Where(p => p.SellerId == sellerId);
            }

            int totalProducts = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalProducts / (double)pageSize);

            page = Math.Max(1, page);
            if (totalPages > 0)
            {
                page = Math.Min(page, totalPages);
            }

            var products = await query
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductViewModel
                {
                    Id = p.Id,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl,
                    IsSeller = p.SellerId == userId,
                    HasBought = p.ProductsClients.Any(pc => pc.ClientId == userId),
                    Quantity = 0
                })
                .ToListAsync();

            var categories = await context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToListAsync();

            var sellers = (await userManager.GetUsersInRoleAsync(RoleNames.Sellers))
                .Where(u => !string.IsNullOrWhiteSpace(u.Fullname))
                .OrderBy(u => u.Fullname)
                ;

            var sellerUsers = new List<SelectListItem>();
            foreach (var user in sellers)
            {
                if (await userManager.IsInRoleAsync(user, RoleNames.Sellers))
                {
                    sellerUsers.Add(new SelectListItem
                    {
                        Value = user.Id,
                        Text = user.Fullname
                    });
                }
            }
            return new ProductPageViewModel()
            {
                Products = products ?? [],
                Categories = categories ?? [],
                Sellers = sellerUsers ?? [],
                SelectedCategoryId = categoryId,
                SelectedSellerId = sellerId,
                CurrentPage = page,
                TotalPages = totalPages,
            };
        }
    }
}
