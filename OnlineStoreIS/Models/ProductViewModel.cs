using OnlineStoreIS.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Configuration;

namespace OnlineStoreIS.Models
{
    public class ProductViewModel : BaseProductViewModel
    {
        public bool IsSeller { get; set; }
    }
}
