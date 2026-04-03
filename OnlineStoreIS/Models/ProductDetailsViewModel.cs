namespace OnlineStoreIS.Models
{
    public class ProductDetailsViewModel : BaseProductViewModel
    {
        public required string Seller { get; set; }
        public required string Description { get; set; }
        public required string AddedOn { get; set; }
        public required string CategoryName { get; set; }
    }
}
