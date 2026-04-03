using OnlineStoreIS.Data.Models;

namespace OnlineStoreIS.Services.Interfaces
{
    public interface IDatabaseProductClient
    {
        Task<ProductClient?> TryGetTracingProductClientAsync(int id, string userId);

        Task AddNewProductClient(int id, string userId);
        Task IncreaseQuantity(ProductClient entity);
        Task DecreaseQuantity(ProductClient entity);
    }
}
