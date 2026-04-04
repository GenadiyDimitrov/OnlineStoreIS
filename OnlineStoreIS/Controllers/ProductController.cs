using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using OnlineStoreIS.Data.Models;
using OnlineStoreIS.Helpers;
using OnlineStoreIS.Models;
using OnlineStoreIS.Services;
using OnlineStoreIS.Services.Interfaces;
using System.Globalization;
using static OnlineStoreIS.Constants.ModelConstants;

namespace OnlineStoreIS.Controllers
{
    [Authorize]
    public class ProductController(IDatabaseProduct databaseProduct, IDatabaseLists databaseLists, IDatabaseProductClient databaseProductClient) : BaseController
    {

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index(
    int? categoryId = null,
    string? sellerId = null,
    int page = 1)
        {
            string userId = GetUserId();

            var result = await databaseLists.GetAllProductsAsync(userId, categoryId, sellerId, page);

            return View(result);
        }

        #region ADD
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            if (!User.IsEditor)
                return RedirectToAction(nameof(Index));

            ProductAddViewModel model = new()
            {
                Categories = await databaseLists.GetCategoriesAsync()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Add(ProductAddViewModel model)
        {
            if (!User.IsEditor)
                return RedirectToAction(nameof(Index));

            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Add));
            }
            if (await databaseProduct.ContainsProductNameAsync(model.ProductName))
            {
                ModelState.AddModelError(nameof(model.ProductName), "Already added");
                return RedirectToAction(nameof(Add));
            }
            if (!model.AddedOn.HasValue)
            {
                throw new InvalidOperationException("Invalid date format.");
            }

            string userId = GetUserId();
            await databaseProduct.AddNewProductAsync(userId, model);

            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region DETAILS
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Details([FromRoute] int id)
        {
            Product? product = await databaseProduct.TryGetProductByIdAsync(id);
            if (product == null)
            {
                return BadRequest();
            }

            string userId = GetUserId();
            ProductDetailsViewModel model = new()
            {
                Id = product.Id,
                ImageUrl = product.ImageUrl,
                Price = product.Price,
                ProductName = product.ProductName,
                Seller = product.Seller.UserName ?? string.Empty,
                AddedOn = product.AddedOn.ToLocalTime().ToString(ProductAddedOnDateFormat),
                HasBought = product.ProductsClients.Any(pc => pc.ClientId == userId && pc.ProductId == product.Id),
                CategoryName = product.Category.Name,
                Description = product.Description,
                Quantity = 0
            };

            return View(model);
        }
        #endregion
        #region EDIT
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id)
        {
            if (!User.IsEditor)
                return RedirectToAction(nameof(Index));

            Product? product = await databaseProduct.TryGetProductByIdAsync(id);
            if (product == null)
            {
                return BadRequest();
            }
            ProductEditViewModel model = new()
            {
                AddedOn = product.AddedOn.UtcDateTime.ToLocalTime(),
                CategoryId = product.CategoryId,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                Price = product.Price,
                ProductName = product.ProductName,
                Categories = await databaseLists.GetCategoriesAsync(),
                SellerId = product.SellerId,
                Id = id
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProductEditViewModel model)
        {
            if (!User.IsEditor)
                return RedirectToAction(nameof(Index));

            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Edit), new { id = model.Id });
            }

            if (!model.AddedOn.HasValue)
            {
                throw new InvalidOperationException("Invalid date format.");
            }
            Product? product = await databaseProduct.TryGetTracingProductAsync(model.Id);
            if (product == null)
            {
                return BadRequest();
            }

            await databaseProduct.EditProductAsync(model, product);

            return RedirectToAction(nameof(Details), new { id = model.Id });
        }
        #endregion
        #region DELETE
        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if (!User.IsEditor)
                return RedirectToAction(nameof(Index));

            Product? product = await databaseProduct.TryGetProductByIdAsync(id);
            if (product == null)
            {
                return BadRequest();
            }
            ProductDeleteViewModel model = new()
            {
                ProductName = product.ProductName,
                SellerId = product.SellerId,
                Id = id,
                Seller = product.Seller.UserName ?? string.Empty
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(ProductDeleteBaseViewModel model)
        {
            if (!User.IsEditor)
                return RedirectToAction(nameof(Index));

            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(Delete), new { id = model.Id });
            }
            Product? product = await databaseProduct.TryGetTracingProductAsync(model.Id);
            if (product == null)
            {
                return BadRequest();
            }
            await databaseProduct.DeleteProductAsync(product);

            return RedirectToAction(nameof(Index));
        }
        #endregion
        #region CART
        [HttpGet]
        public async Task<IActionResult> Cart()
        {
            string userId = GetUserId();

            List<BaseProductViewModel> products = await databaseLists.GetCartAsync(userId);
            return View(products);
        }
        [HttpPost]
        public async Task<IActionResult> AddToCart(int id, bool isCart = false)
        {
            bool isAvailable = await databaseProduct.ContainsProductIdAsync(id);

            if (!isAvailable)
            {
                return BadRequest();
            }
            string userId = GetUserId();

            ProductClient? entity = await databaseProductClient.TryGetTracingProductClientAsync(id, userId);

            if (entity == null)
                await databaseProductClient.AddNewProductClientAsync(id, userId);
            else
                await databaseProductClient.IncreaseQuantityAsync(entity);

            if (isCart) return RedirectToAction(nameof(Cart));

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int id, bool all = false)
        {
            string userId = GetUserId();

            ProductClient? entity = await databaseProductClient.TryGetTracingProductClientAsync(id, userId);

            if (entity == null)
                return BadRequest();
            if (all)
                await databaseProductClient.RemoveProductAsync(entity);
            else
                await databaseProductClient.DecreaseQuantityAsync(entity);

            return RedirectToAction(nameof(Cart));
        }
        #endregion

    }
}
