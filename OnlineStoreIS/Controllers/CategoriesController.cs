using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreIS.Data.Models;
using OnlineStoreIS.Helpers;
using OnlineStoreIS.Services.Interfaces;

namespace OnlineStoreIS.Controllers
{
    [Authorize]
    public class CategoriesController(IDatabaseCategory databaseCategory, IDatabaseLists databaseLists) : BaseController
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            if (!User.IsAdmin)
                return RedirectToAction(nameof(ProductController.Index), nameof(ProductController));

            return View(await databaseLists.GetCategoriesAsync());
        }
        [HttpPost]
        public async Task<IActionResult> Update(int id, string name)
        {
            if (!User.IsAdmin)
                return RedirectToAction(nameof(ProductController.Index), nameof(ProductController));

            Category? category = await databaseCategory.TryGetTracingCategoryAsync(id);
            if (category is null)
                return BadRequest();

            await databaseCategory.UpdateCategoryAsync(name, category);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Add(string name)
        {
            if (!User.IsAdmin)
                return RedirectToAction(nameof(ProductController.Index), nameof(ProductController));

            if (await databaseCategory.ContainsCategoryNameAsync(name))
                return BadRequest();

            await databaseCategory.AddNewCategoryAsync(name);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int id)
        {
            if (!User.IsAdmin)
                return RedirectToAction(nameof(ProductController.Index), nameof(ProductController));

            Category? category = await databaseCategory.TryGetTracingCategoryAsync(id);
            if (category is null)
                return BadRequest();

            await databaseCategory.DeleteCategory(category);

            return RedirectToAction(nameof(Index));
        }
    }
}
