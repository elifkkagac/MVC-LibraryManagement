using APP.Domain;
using APP.Models;
using APP.Services;
using APP.Authentication.Services;
using CORE.Authentication.Services;
using CORE.Session.Services;
using CORE.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<DbContext, LibraryDb>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString(nameof(LibraryDb))));
builder.Services.AddScoped<IService<CategoryRequest, CategoryResponse>, CategoryService>();
builder.Services.AddScoped<IService<AuthorRequest, AuthorResponse>, AuthorService>();
builder.Services.AddScoped<IService<BookRequest, BookResponse>, BookService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICookieAuthService, CookieAuthService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(config => { config.LoginPath = "/Login"; config.AccessDeniedPath = "/Home/AccessDenied"; });
builder.Services.AddAuthorization();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(config => { config.IdleTimeout = TimeSpan.FromMinutes(30); config.Cookie.HttpOnly = true; config.Cookie.IsEssential = true; });
builder.Services.AddScoped<SessionService>();
builder.Services.AddScoped<BookSessionService>();
var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
if (args.Contains("--make-admin"))
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<DbContext>();
    var userName = Environment.GetEnvironmentVariable("LIBRARY_ADMIN_USER");
    if (string.IsNullOrWhiteSpace(userName)) throw new Exception("Set LIBRARY_ADMIN_USER environment variable first.");
    var user = context.Set<APP.Domain.User>().Include(u => u.UserRoles).SingleOrDefault(u => u.UserName == userName);
    if (user is null) throw new Exception("Register that user through /Register first.");
    var role = context.Set<APP.Domain.Role>().Single(r => r.Name == "Admin");
    if (!user.UserRoles.Any(ur => ur.RoleId == role.Id))
    {
        context.Set<APP.Domain.UserRole>().Add(new APP.Domain.UserRole { UserId = user.Id, RoleId = role.Id });
        context.SaveChanges();
    }
    Console.WriteLine("Admin role granted to " + userName);
    return;
}
app.Run();
