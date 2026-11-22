using Microsoft.EntityFrameworkCore;

namespace APP.Domain
{
    public class LibraryDb : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookAuthor> BookAuthors { get; set; }
        public LibraryDb(DbContextOptions<LibraryDb> options) : base(options) { }
    }
}
