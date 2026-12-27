using Microsoft.EntityFrameworkCore;
namespace APP.Domain
{
    public class LibraryDb : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public LibraryDb(DbContextOptions<LibraryDb> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(
                new { Id = 1, Name = "Admin" },
                new { Id = 2, Name = "User" });
            modelBuilder.Entity<Status>().HasData(
                new { Id = 1, Name = "Active" },
                new { Id = 2, Name = "Inactive" });
        }
    }
}
