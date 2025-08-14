using Vegs.Contract.Repository;
using Vegs.Data;
using Vegs.Models.Entities;

namespace Vegs.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _application;

        public CategoryRepository(ApplicationDbContext application)
        {
            _application = application;
        }

        public Category AddCategory(Category category)
        {
            _application.Categories.Add(category);
            _application.SaveChanges();
            return category;
        }

        public IEnumerable<Category> GetAllCategories()
        {
            return _application.Categories.ToList();
        }

        public Category? GetCategoryById(Guid categoryId)
        {
            Category category1 = _application.Categories.FirstOrDefault(c => c.Id == categoryId);
            return category1;
        }

        public void RemoveCategory(Category category)
        {
            Category? category1 = _application.Categories.FirstOrDefault(c => c.Id == category.Id);
            _application.Categories.Remove(category1);
            _application.SaveChanges();
        }

        public Category UpdateCategory(Category category)
        {
            Category? category1 = _application.Categories.FirstOrDefault(c => c.Id == category.Id);
            _application.Categories.Update(category1);
            _application.SaveChanges();
            return category;
        }
    }
}
