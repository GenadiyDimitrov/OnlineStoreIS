using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static OnlineStoreIS.Constants.ModelConstants;

namespace OnlineStoreIS.Data.Models
{
    [Index(nameof(Id))]
    [Index(nameof(ProductName))]
    [Index(nameof(CategoryId))]
    [Index(nameof(SellerId))]
    public class Product
    {
        [Key]
        [Comment("Product unique indentifier")]
        public int Id { get; set; }

        [Required]
        [Comment("Name")]
        [MaxLength(ProductNameMaxLenght)]
        public string ProductName { get; set; } = null!;

        [Required]
        [Comment("Detailed description")]
        [MaxLength(ProductDescriptionMaxLenght)]
        public string Description { get; set; } = null!;

        [Required]
        [Comment("Price")]
        [Range(ProductPriceMin, ProductPriceMax)]
        public decimal Price { get; set; }

        [Comment("Product image")]
        public string? ImageUrl { get; set; }

        [Required]
        [Comment("Seller identifier")]
        public string SellerId { get; set; } = null!;

        [ForeignKey(nameof(SellerId))]
        public StoreUser Seller { get; set; } = null!;

        [Required]
        [Comment("When the product is added")]
        public DateTimeOffset AddedOn { get; set; }


        [Required]
        [Comment("Category identifier")]
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; } = null!;

        [Required]
        [Comment("Is product deleted or not")]
        public bool IsDeleted { get; set; }


        public virtual ICollection<ProductClient> ProductsClients { get; set; } = new List<ProductClient>();

    }
}
