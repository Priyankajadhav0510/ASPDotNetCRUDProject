using Product_CRUD.Models;
using Product_CRUD.Repositories;

namespace Product_CRUD.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository repo;
        public CategoryService(ICategoryRepository _repo)
        {
            repo = _repo;
        }
        public Task<int> AddCategory(Category category)
        {
            return repo.AddCategory(category);
        }

        public Task<int> DeleteCategory(int id)
        {
            return repo.DeleteCategory(id);
        }

        public Task<List<Category>> GetAllCategory()
        {
            return repo.GetAllCategory();
        }

        public Task<Category> GetCategoryById(int id)
        {
            return repo.GetCategoryById(id);
        }

        public Task<int> UpdateCategory(Category category)
        {
            return repo.UpdateCategory(category);
        }
    }
}
