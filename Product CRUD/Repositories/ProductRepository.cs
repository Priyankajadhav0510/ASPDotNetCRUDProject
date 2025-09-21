using System.Drawing.Printing;
using Microsoft.EntityFrameworkCore;
using Product_CRUD.Data;
using Product_CRUD.Models;

namespace Product_CRUD.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext db;
        public ProductRepository(ApplicationDbContext _db)
        {
            db= _db;
        }
        public Task<int> AddPrdouct(Product product)
        {
            db.products.Add(product);
            return db.SaveChangesAsync();
        }

        public async Task<int> DeleteProduct(int id)
        {
            var result = await db.products.FindAsync(id);
            if(result != null)
            {
                db.products.Remove(result);
                return await db.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Product not Found.");
            }
        }

        public Task<List<Product>> GetAllProduct(int page, int pageSize)
        {
            var result = db.products
                        .Include(p => p.Category)
                        .OrderBy(p => p.ProductId)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync();
            return result;
        }

        public async Task<Product> GetProductById(int id)
        {
            var result = await db.products.FindAsync(id);
            if(result != null)
            {
                return result;
            }
            else
            {
                throw new Exception("Product Not Found.");
            }
        }

        public async Task<int> GetProductCountAsync()
        {
            return await db.products.CountAsync();
        }

        public async Task<int> UpdateProduct(Product product)
        {
            var result = await db.products.FindAsync(product.ProductId);
            if (result != null)
            {
                result.ProductName = product.ProductName;
                result.CategoryId= product.CategoryId;
                return await db.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Product Not Found.");
            }
        }
    }
}
