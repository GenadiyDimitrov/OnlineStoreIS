using OnlineStoreIS.Data.Models;
using OnlineStoreIS.Models;

namespace OnlineStoreIS.Services.Interfaces
{
    public interface IDatabaseLists
    {
        Task<List<Category>> GetCategoriesAsync();
        Task<List<ProductViewModel>> GetAllProductsAsync(string userId);
        Task<List<BaseProductViewModel>> GetCartAsync(string userId);
    }
}
