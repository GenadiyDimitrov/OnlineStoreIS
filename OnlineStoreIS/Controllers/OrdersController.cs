using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineStoreIS.Helpers;
using OnlineStoreIS.Services.Interfaces;

namespace OnlineStoreIS.Controllers
{
    [Authorize]
    public class OrdersController(IDatabaseProduct databaseProduct, IDatabaseLists databaseLists, IDatabaseProductClient databaseProductClient) : BaseController
    {

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            if (!User.IsAdmin)
                return RedirectToAction(nameof(ProductController.Index), nameof(ProductController));


            return View(await databaseLists.GetCategoriesAsync());
        }
    }
}
