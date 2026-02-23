using asp3.Data;
using asp3.Models;

namespace asp3.Services;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Product?> GetProductByIdAsync(int id)
        => await _repository.GetProductByIdAsync(id);

    public async Task<IEnumerable<Product>> GetProductsAsync()
        => await _repository.GetProductsAsync();
}