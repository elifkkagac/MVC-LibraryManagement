namespace CORE.Authentication.Services
{
    public interface ICookieAuthService
    {
        int UserId { get; }
        Task SignInAsync(int userId, string userName, IEnumerable<string> userRoleNames,
            DateTime? expiration = default, bool isPersistent = true);
        Task SignOutAsync();
    }
}
