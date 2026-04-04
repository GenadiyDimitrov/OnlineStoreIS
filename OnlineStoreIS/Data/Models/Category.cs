using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using static OnlineStoreIS.Constants.ModelConstants;

namespace OnlineStoreIS.Data.Models
{


    [Index(nameof(Id))]
    [Index(nameof(Name))]
    public class Category
    {
        [Key]
        [Comment("Category unique indentifier")]
        public int Id { get; set; }
        [Required]
        [Comment("Name")]
        [MaxLength(CategoryNameMaxLenght)]
        public string Name { get; set; } = null!;

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    }
}