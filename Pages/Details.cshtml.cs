using asp3.Models;
using asp3.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp3.Pages;

public class DetailsModel : PageModel
{
    private readonly ProductService _productService;
    public DetailsModel(ProductService productService) => _productService = productService;

    public Product Product { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null) return NotFound();

        Product = product;
        return Page();
    }
}