using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineStoreIS.Data.Models
{
    [Index(nameof(Id))]
    [Index(nameof(ClientId))]
    [Index(nameof(Status))]
    public class Order
    {
        private OrderStatus status = OrderStatus.None;

        [Key]
        [Comment("Order unique indentifier")]
        public int Id { get; set; }
        [Required]
        [Comment("Client identifier")]
        public string ClientId { get; set; } = null!;
        [Required]
        [Comment("Status of order")]
        public OrderStatus Status { get => status; set => status = value; }
        [Required]
        [Comment("When the order is made")]
        public DateTimeOffset AddedOn { get; set; }
        [Required]
        [Comment("Price for the whole order")]
        public decimal Price { get; set; }
        [Required]
        [Comment("Clients address when order was made")]
        public string Address { get; set; } = null!;
        [Required]
        [Comment("Clients phone when order was made")]
        public string Phone { get; set; } = null!;
        [Required]
        [Comment("Clients name when order was made")]
        public string Name { get; set; } = null!;


        [ForeignKey(nameof(ClientId))]
        public StoreUser Client { get; set; } = null!;
        public virtual ICollection<ProductOrder> ProductsOrders { get; set; } = new List<ProductOrder>();

    }
}