using OnlineStoreIS.Data.Models;

namespace OnlineStoreIS.Services.Interfaces
{
    public interface IDatabaseCategory
    {
        Task AddNewCategoryAsync(string name);
        Task<bool> ContainsCategoryNameAsync(string name);
        Task DeleteCategory(Category category);
        Task<Category?> TryGetTracingCategoryAsync(int id);
        Task UpdateCategoryAsync(string newName, Category category);
    }
}
