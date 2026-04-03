using System.ComponentModel.DataAnnotations;

namespace OnlineStoreIS.Models
{
    public class ProductEditViewModel : ProductAddViewModel
    {
        [Required]
        public string SellerId { get; set; } = null!;
        [Required]
        public int Id { get; set; }
    }
}
