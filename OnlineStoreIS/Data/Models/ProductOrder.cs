using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineStoreIS.Data.Models
{
    [PrimaryKey(nameof(ProductId), nameof(OrderId))]
    [Index(nameof(ProductId))]
    [Index(nameof(OrderId))]
    public class ProductOrder
    {
        [Required]
        [Comment("Product identifier")]
        public int ProductId { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; } = null!;

        [Required]
        [Comment("Order identifier")]
        public int OrderId { get; set; }

        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; } = null!;

        [Required]
        public int Quantity { get; internal set; } = 0;
    }
}