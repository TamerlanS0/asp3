using asp3.Models;

namespace asp3.Data;

public interface IProductRepository
{
    public Product AddProduct(Product product);
    public Task<Product?> GetProductByIdAsync(int id);
    public Task<IEnumerable<Product>> GetProductsAsync();
}