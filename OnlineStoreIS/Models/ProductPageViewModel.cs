using Microsoft.AspNetCore.Mvc.Rendering;

namespace OnlineStoreIS.Models
{
    public class ProductPageViewModel
    {
        public List<ProductViewModel> Products { get; set; } = null!;
        public List<SelectListItem> Categories { get; internal set; } = null!;
        public List<SelectListItem> Sellers { get; internal set; } = null!;
        public int? SelectedCategoryId { get; internal set; }
        public string? SelectedSellerId { get; internal set; }
        public int CurrentPage { get; internal set; }
        public int TotalPages { get; internal set; }
    }
}
