using APP.Domain;
using APP.Models;
using CORE.Models;
using CORE.Services;
using Microsoft.EntityFrameworkCore;

namespace APP.Services
{
    public class BookService : DbService<Book>, IService<BookRequest, BookResponse>
    {
        public BookService(DbContext db) : base(db) { }
        protected override IQueryable<Book> DbQuery() => base.DbQuery()
            .Include(book => book.Category)
            .Include(book => book.BookAuthors).ThenInclude(bookAuthor => bookAuthor.Author)
            .OrderBy(book => book.Title);
        public IQueryable<BookResponse> Query() => DbQuery().Select(book => new BookResponse
        {
            Id = book.Id,
            Title = book.Title,
            ISBN = book.ISBN,
            Price = book.Price,
            PublicationDate = book.PublicationDate,
            IsAvailable = book.IsAvailable,
            CategoryId = book.CategoryId,
            CategoryNameR = book.Category.Name,
            AuthorsR = book.BookAuthors.Select(bookAuthor => new AuthorResponse
            {
                Id = bookAuthor.Author.Id,
                Name = bookAuthor.Author.Name,
                BirthDate = bookAuthor.Author.BirthDate
            }).ToList()
        });
        public BookRequest Edit(int id)
        {
            var book = DbSingle(id);
            if (book is null) return null;
            return new BookRequest
            {
                Id = book.Id,
                Title = book.Title,
                ISBN = book.ISBN,
                Price = book.Price,
                PublicationDate = book.PublicationDate,
                IsAvailable = book.IsAvailable,
                CategoryId = book.CategoryId,
                AuthorIds = book.AuthorIds
            };
        }
        public CommandResponse Add(BookRequest request)
        {
            if (DbQuery().Any(book => book.ISBN == request.ISBN && request.ISBN != null && request.ISBN != ""))
                return Error("Book with the same ISBN exists!");
            var bookEntity = new Book
            {
                Title = request.Title.Trim(),
                ISBN = request.ISBN?.Trim(),
                Price = request.Price,
                PublicationDate = request.PublicationDate,
                IsAvailable = request.IsAvailable,
                CategoryId = request.CategoryId,
                AuthorIds = request.AuthorIds
            };
            DbAdd(bookEntity);
            return Success(bookEntity.Id, "Book created successfully.");
        }
        public CommandResponse Update(BookRequest request)
        {
            if (DbQuery().Any(book => book.Id != request.Id && book.ISBN == request.ISBN && request.ISBN != null && request.ISBN != ""))
                return Error("Book with the same ISBN exists!");
            var bookEntity = DbSingle(request.Id);
            if (bookEntity is null) return Error("Book not found!");
            if (request.AuthorIds is not null)
                DbRemove(bookEntity.BookAuthors);
            bookEntity.Title = request.Title.Trim();
            bookEntity.ISBN = request.ISBN?.Trim();
            bookEntity.Price = request.Price;
            bookEntity.PublicationDate = request.PublicationDate;
            bookEntity.IsAvailable = request.IsAvailable;
            bookEntity.CategoryId = request.CategoryId;
            if (request.AuthorIds is not null)
                bookEntity.AuthorIds = request.AuthorIds;
            DbUpdate(bookEntity);
            return Success(bookEntity.Id, "Book updated successfully.");
        }
        public CommandResponse Remove(int id)
        {
            var bookEntity = DbSingle(id);
            if (bookEntity is null) return Error("Book not found!");
            DbRemove(bookEntity.BookAuthors);
            DbRemove(bookEntity);
            return Success(bookEntity.Id, "Book deleted successfully.");
        }
    }
}
