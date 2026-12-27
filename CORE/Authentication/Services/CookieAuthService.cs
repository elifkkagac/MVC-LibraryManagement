using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
namespace CORE.Authentication.Services
{
    public class CookieAuthService : ICookieAuthService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CookieAuthService(IHttpContextAccessor httpContextAccessor) { _httpContextAccessor = httpContextAccessor; }
        public int UserId => int.TryParse(_httpContextAccessor.HttpContext?.User?.FindFirst("Id")?.Value, out int id) ? id : 0;
        public async Task SignInAsync(int userId, string userName, IEnumerable<string> userRoleNames,
            DateTime? expiration = default, bool isPersistent = true)
        {
            var claims = new List<Claim> { new Claim("Id", userId.ToString()), new Claim(ClaimTypes.Name, userName) };
            foreach (var role in userRoleNames) claims.Add(new Claim(ClaimTypes.Role, role));
            var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
            await _httpContextAccessor.HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                principal, new AuthenticationProperties { IsPersistent = isPersistent,
                    ExpiresUtc = expiration.HasValue ? new DateTimeOffset(expiration.Value.ToUniversalTime()) : null });
        }
        public Task SignOutAsync() => _httpContextAccessor.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
