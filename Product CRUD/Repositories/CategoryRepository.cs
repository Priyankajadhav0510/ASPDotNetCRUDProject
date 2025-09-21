using Microsoft.EntityFrameworkCore;
using Product_CRUD.Data;
using Product_CRUD.Models;

namespace Product_CRUD.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext db;
        public CategoryRepository(ApplicationDbContext _db)
        {
            this.db = _db;
        }
        public Task<int> AddCategory(Category category)
        {
            db.categories.Add(category);
            return db.SaveChangesAsync();
        }

        public async Task<int> DeleteCategory(int id)
        {
            var result = await db.categories.FindAsync(id);
            if (result != null)
            {
                db.categories.Remove(result);
                return await db.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Category Not Found.");
            }
        }

        public Task<List<Category>> GetAllCategory()
        {
            var result = (from c in db.categories
                          select c).ToListAsync();
            return result;
        }

        public async Task<Category> GetCategoryById(int id)
        {
            var result = await db.categories.FindAsync(id);
            if (result != null)
            {
                return result;
            }
            else
            {
                throw new Exception("Category Not Found.");
            }
        }

        public async Task<int> UpdateCategory(Category category)
        {
            var result = await db.categories.FindAsync(category.CategoryId);
            if (result != null)
            {
                result.CategoryName= category.CategoryName;
                return await db.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Category Not Found.");
            }
        }
    }
}
