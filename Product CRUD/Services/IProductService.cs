using Product_CRUD.Models;

namespace Product_CRUD.Services
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProduct(int page,int pageSize);
        Task<Product> GetProductById(int id);
        Task<int> AddPrdouct(Product product);
        Task<int> UpdateProduct(Product product);
        Task<int> DeleteProduct(int id);
        Task<int> GetProductCountAsync();
    }
}
