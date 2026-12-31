using System.ComponentModel.DataAnnotations;

namespace Assigment_waf.ViewModels;

public class ProductFormViewModel
{
    public int ProductId { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    public int StockQuantity { get; set; }

    public string ImagePath { get; set; } = string.Empty;
}
