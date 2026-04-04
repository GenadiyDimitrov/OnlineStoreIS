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
        public async Task AddNewProductClientAsync(int id, string userId)
        {
            await context.ProductsClients.AddAsync(new()
            {
                ClientId = userId,
                ProductId = id,
                Quantity = 1
            });
            await context.SaveChangesAsync();
        }

        public async Task IncreaseQuantityAsync(ProductClient entity)
        {
            entity.Quantity++;
            await context.SaveChangesAsync();
        }

        public async Task DecreaseQuantityAsync(ProductClient entity)
        {
            var newQuantity = entity.Quantity - 1;
            if (newQuantity <= 0)
                context.ProductsClients.Remove(entity);
            else
                entity.Quantity = newQuantity;
            await context.SaveChangesAsync();
        }

        public async Task RemoveProductAsync(ProductClient entity)
        {
            context.ProductsClients.Remove(entity);
            await context.SaveChangesAsync();
        }
    }
}
