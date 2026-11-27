using System.Security.Claims;

namespace MenuApi.Extensions;

public static class ClaimsExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        return int.Parse(user.FindFirst("sub")!.Value);
    }
}
