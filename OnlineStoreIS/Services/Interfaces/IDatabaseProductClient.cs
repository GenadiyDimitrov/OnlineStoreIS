using OnlineStoreIS.Data.Models;

namespace OnlineStoreIS.Services.Interfaces
{
    public interface IDatabaseProductClient
    {
        Task<ProductClient?> TryGetTracingProductClientAsync(int id, string userId);

        Task AddNewProductClientAsync(int id, string userId);
        Task IncreaseQuantityAsync(ProductClient entity);
        Task DecreaseQuantityAsync(ProductClient entity);
        Task RemoveProductAsync(ProductClient entity);
    }
}
