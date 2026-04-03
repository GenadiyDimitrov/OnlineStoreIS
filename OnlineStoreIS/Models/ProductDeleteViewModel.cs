namespace OnlineStoreIS.Models
{
    public class ProductDeleteViewModel : ProductDeleteBaseViewModel
    {
        public string Seller { get; set; } = null!;
    }
    public class ProductDeleteBaseViewModel
    {
        public required int Id { get; set; }
        public required string ProductName { get; set; }
        public required string SellerId { get; set; }
    }
}
