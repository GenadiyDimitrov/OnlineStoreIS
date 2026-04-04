using Microsoft.EntityFrameworkCore;
using OnlineStoreIS.Data.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Configuration;
using static OnlineStoreIS.Constants.ModelConstants;

namespace OnlineStoreIS.Models
{
    public class ProductAddViewModel
    {
        [Required]
        [StringLength(ProductNameMaxLenght, MinimumLength = ProductNameMinLenght)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [StringLength(ProductDescriptionMaxLenght, MinimumLength = ProductDescriptionMinLenght)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(ProductPriceMin, ProductPriceMax)]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        [Required]
        public DateTime? AddedOn { get; set; } = null;

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        public virtual IEnumerable<Category>? Categories { get; set; }

    }
}
