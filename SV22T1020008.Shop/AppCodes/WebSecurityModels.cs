using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace SV22T1020008.Shop.AppCodes
{
    public class ShopUserData
    {
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? DisplayName { get; set; }
        public string? Email { get; set; }
        public string? Photo { get; set; }
        public List<string>? Roles { get; set; }

        public ClaimsPrincipal CreatePrincipal()
        {
            var claims = new List<Claim>
            {
                new Claim(nameof(UserId), UserId ?? ""),
                new Claim(nameof(UserName), UserName ?? ""),
                new Claim(nameof(DisplayName), DisplayName ?? ""),
                new Claim(nameof(Email), Email ?? ""),
                new Claim(nameof(Photo), Photo ?? "")
            };

            if (Roles != null)
                foreach (var role in Roles)
                    claims.Add(new Claim(ClaimTypes.Role, role));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return new ClaimsPrincipal(identity);
        }
    }

    public static class ShopUserExtensions
    {
        public static ShopUserData? GetUserData(this ClaimsPrincipal principal)
        {
            if (principal?.Identity == null || !principal.Identity.IsAuthenticated)
                return null;

            return new ShopUserData
            {
                UserId = principal.FindFirstValue(nameof(ShopUserData.UserId)),
                UserName = principal.FindFirstValue(nameof(ShopUserData.UserName)),
                DisplayName = principal.FindFirstValue(nameof(ShopUserData.DisplayName)),
                Email = principal.FindFirstValue(nameof(ShopUserData.Email)),
                Photo = principal.FindFirstValue(nameof(ShopUserData.Photo)),
                Roles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList()
            };
        }
    }
}
