using APP.Domain;
using APP.Models;
using CORE.Models;
using CORE.Services;
using Microsoft.EntityFrameworkCore;

namespace APP.Services
{
    public class CategoryService : DbService<Category>, IService<CategoryRequest, CategoryResponse>
    {
        public CategoryService(DbContext db) : base(db) { }
        public IQueryable<CategoryResponse> Query() => DbQuery().Select(category => new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            BookCountR = category.Books.Count
        });
        public CategoryRequest Edit(int id)
        {
            var category = DbSingle(id);
            if (category is null) return null;
            return new CategoryRequest { Id = category.Id, Name = category.Name };
        }
        public CommandResponse Add(CategoryRequest request)
        {
            if (DbQuery().Any(category => category.Name == request.Name.Trim()))
                return Error("Category exists!");
            var categoryEntity = new Category { Name = request.Name.Trim() };
            DbAdd(categoryEntity);
            return Success(categoryEntity.Id, "Category created successfully.");
        }
        public CommandResponse Update(CategoryRequest request)
        {
            if (DbQuery().Any(category => category.Id != request.Id && category.Name == request.Name.Trim()))
                return Error("Category exists!");
            var categoryEntity = DbSingle(request.Id);
            if (categoryEntity is null) return Error("Category not found!");
            categoryEntity.Name = request.Name.Trim();
            DbUpdate(categoryEntity);
            return Success(categoryEntity.Id, "Category updated successfully.");
        }
        public CommandResponse Remove(int id)
        {
            var categoryEntity = DbSingle(id);
            if (categoryEntity is null) return Error("Category not found!");
            if (categoryEntity.Books.Any()) return Error("Category has books and cannot be deleted!");
            DbRemove(categoryEntity);
            return Success(categoryEntity.Id, "Category deleted successfully.");
        }
        protected override IQueryable<Category> DbQuery()
            => base.DbQuery().Include(category => category.Books).OrderBy(category => category.Name);
    }
}
