using System.Text.Json.Serialization;

namespace OnlineStoreIS.Helpers;

public static class RoleNames
{
    public const string Administrators = "Admin";
    public const string Customers = "Customer";
    public const string Sellers = "Seller";

    public static readonly string[] Roles = [
        Administrators,
        Customers,
        Sellers
    ];
}
