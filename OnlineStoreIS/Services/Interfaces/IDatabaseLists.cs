using OnlineStoreIS.Data;
using OnlineStoreIS.Data.Models;
using OnlineStoreIS.Models;

namespace OnlineStoreIS.Services.Interfaces
{
    public interface IDatabaseLists
    {
        Task<List<Category>> GetCategoriesAsync();
        Task<List<BaseProductViewModel>> GetCartAsync(string userId);
        Task<IEnumerable<SellerData>> GetSellersAsync();
        Task<ProductPageViewModel> GetAllProductsAsync(string userId, int? categoryId, string? sellerId, int page = 1);
    }
}
