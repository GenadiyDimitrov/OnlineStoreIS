using OnlineStoreIS.Data;
using OnlineStoreIS.Data.Models;
using OnlineStoreIS.Models;
using OnlineStoreIS.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace OnlineStoreIS.Services
{
    public class DatabaseLists(StoreDbContext context) : IDatabaseLists
    {
        public async Task<List<Category>> GetCategoriesAsync() => await context.Categories
            .AsNoTracking()
            .ToListAsync();
        public async Task<List<ProductViewModel>> GetAllProductsAsync(string userId)
        {
            return await context.Products
                 .Where(p => !p.IsDeleted)
                 .AsNoTracking()
                 .Select(p => new ProductViewModel()
                 {
                     Id = p.Id,
                     ImageUrl = p.ImageUrl,
                     Price = p.Price,
                     ProductName = p.ProductName,
                     IsSeller = p.SellerId == userId,
                     HasBought = p.ProductsClients.Any(pc => pc.ClientId == userId && pc.ProductId == p.Id)
                 })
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
                    HasBought = true
                })
                .ToListAsync();
        }
    }
}
