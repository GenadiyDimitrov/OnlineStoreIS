using System.Security.Claims;

namespace OnlineStoreIS.Helpers;

public static class ClaimsExtentions
{
    extension(ClaimsPrincipal claims)
    {
        public bool IsAdmin => claims.IsInRole(RoleNames.Administrators);
        public bool IsEditor => claims.IsInRole(RoleNames.Administrators) || claims.IsInRole(RoleNames.Sellers);
    }
}
