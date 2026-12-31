using Assigment_waf.Models;

namespace Assigment_waf.ViewModels;

public class ProductDetailsViewModel
{
    public Product Product { get; set; } = new();
    public int Quantity { get; set; } = 1;
    public IEnumerable<Product> RelatedProducts { get; set; } = Enumerable.Empty<Product>();
}
