using OnlineStoreIS.Data.Models;
using OnlineStoreIS.Models;

namespace OnlineStoreIS.Services.Interfaces
{
    public interface IDatabaseProduct
    {
        Task<bool> ContainsProductNameAsync(string productName);
        Task<bool> ContainsProductIdAsync(int id);

        Task<Product?> TryGetProductByIdAsync(int id);
        Task<Product?> TryGetTracingProductAsync(int id);

        Task AddNewProduct(string userId, ProductAddViewModel model);
        Task DeleteProduct(Product product);
        Task EditProductAsync(ProductEditViewModel model, Product product);
    }
}
