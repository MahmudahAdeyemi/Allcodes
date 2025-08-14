using Vegs.Contract.Repository;
using Vegs.Contract.Service;
using Vegs.DTO;
using Vegs.Models.Entities;
using Vegs.Models.RequestModel;

namespace Vegs.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public CategoryResponse AddCategory(CategoryRequestModel categoryRequestModel)
        {
            if(categoryRequestModel is null)
            {
                throw new ArgumentNullException();
            }

            var category = new Category();
            category.Name = categoryRequestModel.Name;

            _categoryRepository.AddCategory(category);
            
            var cate = new CategoryResponse(category.Name);
            return cate;
        }

        public CategoryResponse CategoryDetails(CategoryRequestModel category)
        {
            var cate = _categoryRepository.GetCategoryById(category.Id);
            if(cate is null)
            {
                throw new ArgumentNullException();
            }

            var _cate = new CategoryResponse(cate.Name);
            return _cate;
        }

        public List<CategoryResponse> GetAllCategory()
        {
            var cate = _categoryRepository.GetAllCategories();
            if(cate is null)
            {
                throw new ArgumentNullException();
            }
            var _cate = cate.Select(c => new CategoryResponse(c.Name,c.Id)).ToList();
            return _cate;
        }

        public void RemoveCategory(Category categoryId)
        {
            _categoryRepository.RemoveCategory(categoryId);
        }

        public CategoryResponse UpdateCategory(CategoryRequestModel category)
        {
            if(category is null)
            {
                throw new ArgumentNullException();
            }

            var cate = new Category();
            cate.Name = category.Name;

            _categoryRepository.UpdateCategory(cate);

            var _cate = new CategoryResponse(category.Name);
            return _cate;
        }
    }
}
