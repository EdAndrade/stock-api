namespace api.Extensions
{
    using System.Security.Claims;

    public static class ClaimExtensions
    {
        public static string? GetUsername(this ClaimsPrincipal user)
        {
            return user.Claims.SingleOrDefault(x => x.Type == ClaimTypes.Name)?.Value;
            return user.FindFirst(ClaimTypes.Name)?.Value;
        }
    }
}