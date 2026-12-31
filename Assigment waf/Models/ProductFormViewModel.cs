using System.ComponentModel.DataAnnotations;

namespace Assigment_waf.Models;

public class ProductFormViewModel
{
    public int ProductId { get; set; }

    [Required(ErrorMessage = "Please select a category.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Product name is required.")]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(0.01, 100000, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Stock cannot be negative.")]
    public int StockQuantity { get; set; }
}
