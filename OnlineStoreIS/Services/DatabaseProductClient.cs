using OnlineStoreIS.Data;
using OnlineStoreIS.Data.Models;
using OnlineStoreIS.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace OnlineStoreIS.Services
{
    public class DatabaseProductClient(StoreDbContext context) : IDatabaseProductClient
    {
        public async Task<ProductClient?> TryGetTracingProductClientAsync(int id, string userId)
        {
            return await context.ProductsClients
                  .Where(p => p.ProductId == id && p.ClientId == userId)
                  .FirstOrDefaultAsync();
        }
        public async Task AddNewProductClient(int id, string userId)
        {
            await context.ProductsClients.AddAsync(new()
            {
                ClientId = userId,
                ProductId = id
            });
            await context.SaveChangesAsync();
        }

        public async Task RemoveProductClient(ProductClient entity)
        {
            context.ProductsClients.Remove(entity);
            await context.SaveChangesAsync();
        }
    }
}
