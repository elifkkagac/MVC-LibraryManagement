using APP.Domain;
using APP.Models;
using CORE.Models;
using CORE.Services;
using Microsoft.EntityFrameworkCore;

namespace APP.Services
{
    public class AuthorService : DbService<Author>, IService<AuthorRequest, AuthorResponse>
    {
        public AuthorService(DbContext db) : base(db) { }
        protected override IQueryable<Author> DbQuery()
            => base.DbQuery().Include(author => author.BookAuthors).OrderBy(author => author.Name);
        public IQueryable<AuthorResponse> Query() => DbQuery().Select(author => new AuthorResponse
        {
            Id = author.Id,
            Name = author.Name,
            BirthDate = author.BirthDate,
            BookCountR = author.BookAuthors.Count
        });
        public AuthorRequest Edit(int id)
        {
            var author = DbSingle(id);
            if (author is null) return null;
            return new AuthorRequest { Id = author.Id, Name = author.Name, BirthDate = author.BirthDate };
        }
        public CommandResponse Add(AuthorRequest request)
        {
            if (DbQuery().Any(author => author.Name == request.Name.Trim()))
                return Error("Author exists!");
            var authorEntity = new Author { Name = request.Name.Trim(), BirthDate = request.BirthDate };
            DbAdd(authorEntity);
            return Success(authorEntity.Id, "Author created successfully.");
        }
        public CommandResponse Update(AuthorRequest request)
        {
            if (DbQuery().Any(author => author.Id != request.Id && author.Name == request.Name.Trim()))
                return Error("Author exists!");
            var authorEntity = DbSingle(request.Id);
            if (authorEntity is null) return Error("Author not found!");
            authorEntity.Name = request.Name.Trim();
            authorEntity.BirthDate = request.BirthDate;
            DbUpdate(authorEntity);
            return Success(authorEntity.Id, "Author updated successfully.");
        }
        public CommandResponse Remove(int id)
        {
            var authorEntity = DbSingle(id);
            if (authorEntity is null) return Error("Author not found!");
            DbRemove(authorEntity.BookAuthors);
            DbRemove(authorEntity);
            return Success(authorEntity.Id, "Author deleted successfully.");
        }
    }
}
