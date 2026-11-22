using APP.Domain;
using APP.Models;
using APP.Services;
using CORE.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<DbContext, LibraryDb>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString(nameof(LibraryDb))));
builder.Services.AddScoped<IService<CategoryRequest, CategoryResponse>, CategoryService>();
builder.Services.AddScoped<IService<AuthorRequest, AuthorResponse>, AuthorService>();
builder.Services.AddScoped<IService<BookRequest, BookResponse>, BookService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
