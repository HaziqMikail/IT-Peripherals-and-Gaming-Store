namespace Assigment_waf.Models;

// Maps to dbo.Category table
public class Category
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;

    // Helper to display category name from CategoryId
    public static string GetName(int categoryId) => categoryId switch
    {
        1 => "Keyboards",
        2 => "Mice",
        3 => "Headsets",
        4 => "Monitors",
        5 => "Gaming Accessories",
        _ => "Other"
    };
}
