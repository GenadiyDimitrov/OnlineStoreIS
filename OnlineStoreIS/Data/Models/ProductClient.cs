using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineStoreIS.Data.Models
{
    [PrimaryKey(nameof(ProductId), nameof(ClientId))]
    [Index(nameof(ProductId))]
    [Index(nameof(ClientId))]
    public class ProductClient
    {
        [Required]
        [Comment("Category identifier")]
        public int ProductId { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; } = null!;

        [Required]
        [Comment("Client identifier")]
        public string ClientId { get; set; } = null!;

        [ForeignKey(nameof(ClientId))]
        public StoreUser Client { get; set; } = null!;

        [Required]
        public int Quantity { get; internal set; } = 0;
    }
}