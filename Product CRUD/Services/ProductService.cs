using Product_CRUD.Models;
using Product_CRUD.Repositories;

namespace Product_CRUD.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository repo;
        public ProductService(IProductRepository _repo)
        {
            repo = _repo;
        }
        public Task<int> AddPrdouct(Product product)
        {
            return repo.AddPrdouct(product);
        }

        public Task<int> DeleteProduct(int id)
        {
            return repo.DeleteProduct(id);
        }

        public Task<List<Product>> GetAllProduct(int page,int pageSize)
        {
            return repo.GetAllProduct(page, pageSize);
        }

        public Task<Product> GetProductById(int id)
        {
            return repo.GetProductById(id);
        }

        public async Task<int> GetProductCountAsync()
        {
            return await repo.GetProductCountAsync();
        }

        public Task<int> UpdateProduct(Product product)
        {
            return repo.UpdateProduct(product);
        }
    }
}
