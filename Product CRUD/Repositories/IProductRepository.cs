using Product_CRUD.Models;

namespace Product_CRUD.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllProduct(int page,int pageSize);
        Task<Product> GetProductById(int id);
        Task<int> AddPrdouct(Product product);
        Task<int> UpdateProduct(Product product);
        Task<int> DeleteProduct(int id);
        Task<int> GetProductCountAsync();
    }
}
