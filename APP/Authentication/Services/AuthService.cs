using APP.Authentication.Models;
using APP.Domain;
using CORE.Authentication.Services;
using CORE.Models;
using CORE.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace APP.Authentication.Services
{
    public class AuthService : DbService<User>, IAuthService
    {
        private readonly ICookieAuthService _cookieAuthService;
        private readonly DbContext _db;
        private readonly PasswordHasher<User> _hasher = new();
        public AuthService(DbContext db, ICookieAuthService cookieAuthService) : base(db)
        {
            _db = db;
            _cookieAuthService = cookieAuthService;
        }
        protected override IQueryable<User> DbQuery() => base.DbQuery().Include(u => u.UserRoles).ThenInclude(ur => ur.Role);
        public async Task<CommandResponse> LoginAsync(LoginRequest request)
        {
            var entity = await DbQuery().SingleOrDefaultAsync(u => u.UserName == request.UserName && u.StatusId == 1);
            if (entity is null || _hasher.VerifyHashedPassword(entity, entity.Password, request.Password) == PasswordVerificationResult.Failed)
                return Error("Invalid username or password!");
            await _cookieAuthService.SignInAsync(entity.Id, entity.UserName, entity.UserRoles.Select(ur => ur.Role.Name));
            return Success(entity.Id, "User logged in successfully.");
        }
        public async Task<CommandResponse> RegisterAsync(RegisterRequest request)
        {
            var userName = request.UserName.Trim();
            if (await _db.Set<User>().AnyAsync(u => u.UserName == userName)) return Error("Username already exists!");
            var userRole = await _db.Set<Role>().SingleAsync(r => r.Name == "User");
            var user = new User { UserName = userName, RegistrationDate = DateTime.Now, StatusId = 1 };
            user.Password = _hasher.HashPassword(user, request.Password);
            user.UserRoles.Add(new UserRole { RoleId = userRole.Id });
            _db.Set<User>().Add(user);
            await _db.SaveChangesAsync();
            return Success(user.Id, "User registered successfully. You can now log in.");
        }
        public Task LogoutAsync() => _cookieAuthService.SignOutAsync();
    }
}
