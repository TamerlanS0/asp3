using asp3.Models;
using Bogus;

namespace asp3.Data;

public class InMemoryRepository : IProductRepository
{
    private readonly List<Product> _products = new();

    public InMemoryRepository()
    {
        var faker = new Faker<Product>()
            .RuleFor(p => p.Id, f => f.IndexFaker + 1)
            .RuleFor(p => p.Name, f => f.Commerce.ProductName())
            .RuleFor(p => p.Description, f => f.Lorem.Sentence(10))
            .RuleFor(p => p.Price, f => Math.Round(f.Random.Decimal(10, 100), 2))
            .RuleFor(p => p.Count, f => f.Random.UInt(1, 50))
            .RuleFor(p => p.IsAvailable, true);

        _products.AddRange(faker.Generate(12));
    }

    public Product AddProduct(Product product)
    {
        _products.Add(product);
        return product;
    }

    public Task<Product?> GetProductByIdAsync(int id)
        => Task.FromResult(_products.FirstOrDefault(p => p.Id == id));

    public Task<IEnumerable<Product>> GetProductsAsync()
        => Task.FromResult(_products.AsEnumerable());
}