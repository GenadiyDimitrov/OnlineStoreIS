namespace OnlineStoreIS.Models
{
    public class BaseProductViewModel
    {
        public required int Id { get; set; }
        public required string ProductName { get; set; }
        public required decimal Price { get; set; }
        public required int Quantity { get; set; }
        public string? ImageUrl { get; set; }
        public bool HasBought { get; set; }

    }
}
