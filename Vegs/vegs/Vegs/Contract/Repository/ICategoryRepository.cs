using Vegs.Models.Entities;

namespace Vegs.Contract.Repository
{
    public interface ICategoryRepository
    {
        Category AddCategory(Category category);
        void RemoveCategory(Category category);
        IEnumerable<Category> GetAllCategories();
        Category UpdateCategory(Category category);
        Category? GetCategoryById(Guid categoryId);
    }
}
