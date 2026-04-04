using OnlineStoreIS.Data;
using OnlineStoreIS.Data.Models;
using OnlineStoreIS.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace OnlineStoreIS.Services
{
    public class DatabaseCategory(StoreDbContext context) : IDatabaseCategory
    {

        public async Task<bool> ContainsCategoryNameAsync(string name)
        {
            return await context.Categories
                .AnyAsync(c => c.Name == name);
        }
        public async Task<Category?> TryGetTracingCategoryAsync(int id)
        {
            return await context.Categories
                .Where(c => c.Id == id)
                .FirstOrDefaultAsync();
        }
        public async Task AddNewCategoryAsync(string name)
        {
            await context.Categories
                .AddAsync(new() { Name = name });
            await context.SaveChangesAsync();
        }
        public async Task UpdateCategoryAsync(string newName, Category category)
        {
            category.Name = newName;

            await context.SaveChangesAsync();
        }
        public async Task DeleteCategory(Category category)
        {
            context.Categories.Remove(category);
            await context.SaveChangesAsync();
        }

    }
}
