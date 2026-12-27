using APP.Authentication.Models;
using CORE.Models;
namespace APP.Authentication.Services
{
    public interface IAuthService
    {
        Task<CommandResponse> LoginAsync(LoginRequest request);
        Task<CommandResponse> RegisterAsync(RegisterRequest request);
        Task LogoutAsync();
    }
}
