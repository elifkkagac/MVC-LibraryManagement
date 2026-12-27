using Microsoft.AspNetCore.Http;
using System.Text.Json;
namespace CORE.Session.Services
{
    public class SessionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public SessionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public int AuthenticatedUserId => int.TryParse(
            _httpContextAccessor.HttpContext?.User?.Claims.SingleOrDefault(
                claim => claim.Type == "Id")?.Value, out int id) ? id : 0;
        public T Get<T>(string key) where T : class
        {
            var value = _httpContextAccessor.HttpContext.Session.GetString(key);
            if (string.IsNullOrEmpty(value)) return null;
            return JsonSerializer.Deserialize<T>(value);
        }
        public void Set<T>(string key, T instance) where T : class
        {
            if (instance is not null)
            {
                var value = JsonSerializer.Serialize(instance);
                _httpContextAccessor.HttpContext.Session.SetString(key, value);
            }
        }
        public void Remove(string key) => _httpContextAccessor.HttpContext.Session.Remove(key);
    }
}
