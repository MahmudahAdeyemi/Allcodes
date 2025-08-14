using Vegs.DTO;
using Vegs.Models.Entities;
using Vegs.Models.RequestModel;

namespace Vegs.Contract.Service
{
    public interface ICategoryService
    {
        CategoryResponse AddCategory(CategoryRequestModel categoryRequestModel);
        void RemoveCategory(Category categoryId);
        List<CategoryResponse> GetAllCategory();
        CategoryResponse UpdateCategory(CategoryRequestModel category);
        CategoryResponse CategoryDetails(CategoryRequestModel category);        
    }
}
