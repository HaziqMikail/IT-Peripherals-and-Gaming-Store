namespace Assigment_waf.Models;

public class Category
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;

    public static List<Category> All { get; } = new()
    {
        new Category { CategoryId = 1, Name = "Keyboards" },
        new Category { CategoryId = 2, Name = "Mice" },
        new Category { CategoryId = 3, Name = "Headsets" },
        new Category { CategoryId = 4, Name = "Monitors" },
        new Category { CategoryId = 5, Name = "Gaming Accessories" }
    };

    public static string GetName(int categoryId)
    {
        return All.FirstOrDefault(c => c.CategoryId == categoryId)?.Name ?? "Other";
    }
}
