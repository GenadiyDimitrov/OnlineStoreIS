using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace OnlineStoreIS.Data
{
    public class StoreUser : IdentityUser
    {
        [Comment("Users fullname")]
        public string? Fullname { get; set; }
        [Comment("User address for orders")]
        //can be made into array and user selects address per order
        public string? Address { get; set; }
    }
}
