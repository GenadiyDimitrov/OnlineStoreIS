using OnlineStoreIS.Data;
using OnlineStoreIS.Data.Models;

namespace OnlineStoreIS.Models
{
    public class OrderViewModel
    {
        public int Id { get; set; }
        public string ClientId { get; set; } = null!;
        public OrderStatus Status { get; set; }
        public DateTimeOffset AddedOn { get; set; }
        public decimal Price { get; set; }
        public string Address { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Fullname { get; set; } = null!;
        public virtual List<ProductOrder> ProductsOrders { get; set; } = [];
    }
}
