using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreIS.Data;
using OnlineStoreIS.Data.Models;
using OnlineStoreIS.Helpers;
using OnlineStoreIS.Models;
using OnlineStoreIS.Services.Interfaces;
using static OnlineStoreIS.Helpers.IdentityRequirements;

namespace OnlineStoreIS.Controllers
{
    [Authorize]
    public class OrdersController(IDatabaseOrders databaseOrders, IDatabaseLists databaseLists, UserManager<StoreUser> userManager) : BaseController
    {

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            if (string.IsNullOrWhiteSpace(userId))
                return BadRequest();

            return View(await databaseLists.GetOrdersAsync(User.IsAdmin ? null : userId));
        }

        [HttpPost]
        public async Task<IActionResult> Place()
        {
            var user = await userManager.GetUserAsync(User);
            if (user is null)
                return BadRequest();

            if (string.IsNullOrWhiteSpace(user.Address)
                || string.IsNullOrWhiteSpace(user.PhoneNumber)
                || string.IsNullOrWhiteSpace(user.Fullname))
            {
                TempData["Error"] = "Order Not placed! Check Account details. Need Address/Phone/Fullname";
                return RedirectToAction(nameof(ProductController.Cart), "Product");
            }

            List<ProductClient> products = await databaseLists.GetTrackingCartAsync(user.Id);
            if (products.Count > 0)
                await databaseOrders.PlaceNewOrderAsync(user, products);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int orderId, OrderStatus status)
        {
            if (!User.IsAdmin)
                return RedirectToAction(nameof(Index));


            var order = await databaseOrders.TryGetOrderTracingByIdAsync(orderId);
            if (order is null)
                return NotFound();

            if (order.Status == status)
                return NoContent();

            await databaseOrders.ChangeStatusAsync(order, status);

            return RedirectToAction(nameof(Details), new { id = orderId });
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var order = await databaseOrders.TryGetOrderByIdAsync(id);
            if (order is null)
                return NotFound();

            return View(new OrderViewModel()
            {
                AddedOn = order.AddedOn,
                Fullname = order.Name,
                Address = order.Address,
                ClientId = order.ClientId,
                Id = order.Id,
                Phone = order.Phone,
                Price = order.Price,
                ProductsOrders = [.. order.ProductsOrders.OrderBy(p => p.Product.ProductName)],
                Status = order.Status,
            });
        }
    }
}
