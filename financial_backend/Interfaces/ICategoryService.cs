using garmentsiq.Models.StyleModels;

namespace garmentsiq.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryModel>?> AllCategoryList();
    }
}
