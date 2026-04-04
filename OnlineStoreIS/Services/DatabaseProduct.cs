using OnlineStoreIS.Data;
using OnlineStoreIS.Data.Models;
using OnlineStoreIS.Models;
using OnlineStoreIS.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace OnlineStoreIS.Services
{
    public class DatabaseOrders(StoreDbContext context) : IDatabaseOrders
    {
    }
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
    public class DatabaseProduct(StoreDbContext context) : IDatabaseProduct
    {
        public async Task<bool> ContainsProductNameAsync(string productName)
        {
            return await context.Products
                .AnyAsync(p => p.ProductName == productName);
        }
        public async Task<bool> ContainsProductIdAsync(int id)
        {
            return await context.Products
                 .AnyAsync(p => !p.IsDeleted && p.Id == id);
        }

        public async Task<Product?> TryGetProductByIdAsync(int id)
        {
            return await context.Products
                 .Where(p => !p.IsDeleted && p.Id == id)
                 .Include(p => p.Category)
                 .Include(p => p.Seller)
                 .Include(p => p.ProductsClients)
                 .AsNoTracking()
                 .FirstOrDefaultAsync();
        }
        public async Task<Product?> TryGetTracingProductAsync(int id)
        {
            return await context.Products
                .Where(p => !p.IsDeleted && p.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task SaveAsync()
        {
            await context.SaveChangesAsync();
        }



        public async Task DeleteProduct(Product product)
        {
            product.IsDeleted = true;
            await context.SaveChangesAsync();
        }

        public async Task EditProductAsync(ProductEditViewModel model, Product product)
        {
            product.AddedOn = model.AddedOn!.Value.ToUniversalTime();
            product.CategoryId = model.CategoryId;
            product.Description = model.Description;
            product.ImageUrl = model.ImageUrl;
            product.Price = model.Price;
            product.ProductName = model.ProductName;

            await context.SaveChangesAsync();
        }

        public async Task AddNewProduct(string userId, ProductAddViewModel model)
        {
            await context.Products.AddAsync(new()
            {
                AddedOn = model.AddedOn!.Value.ToUniversalTime(),
                CategoryId = model.CategoryId,
                Description = model.Description,
                ImageUrl = model.ImageUrl,
                Price = model.Price,
                ProductName = model.ProductName,
                SellerId = userId
            });
            await context.SaveChangesAsync();
        }
    }
}
