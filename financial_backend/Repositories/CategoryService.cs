using garmentsiq.Handlers;
using garmentsiq.Interfaces;
using garmentsiq.Models.StyleModels;

namespace garmentsiq.Repositories
{
    public class CategoryService : ICategoryService
    {
        private readonly DbHandler _dbHandler;
        public CategoryService(DbHandler dbHandler)
        {
            _dbHandler = dbHandler;
        }

        public async Task<List<CategoryModel>?> AllCategoryList()
        {
            return await _dbHandler.AllCategoryList();
        }
    }
}
