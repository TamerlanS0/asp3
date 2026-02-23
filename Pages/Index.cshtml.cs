using asp3.Models;
using asp3.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp3.Pages;

public class IndexModel : PageModel
{
    private readonly ProductService _productService;

    public IndexModel(ProductService productService) => _productService = productService;

    public IEnumerable<Product> Products { get; set; } = [];

    public async Task OnGetAsync()
    {
        Products = await _productService.GetProductsAsync();
    }
}