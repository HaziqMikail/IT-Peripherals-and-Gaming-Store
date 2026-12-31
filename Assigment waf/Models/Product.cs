namespace Assigment_waf.Models;

public class Product
{
    public int ProductId { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string ImagePath { get; set; } = string.Empty;

    public static List<Product> All { get; } = new()
    {
        new Product { ProductId = 1, CategoryId = 1, Name = "Keychron K2 Mechanical Keyboard", Description = "75% wireless mechanical keyboard with hot-swappable brown switches.", Price = 349.00m, StockQuantity = 15 },
        new Product { ProductId = 2, CategoryId = 1, Name = "Razer BlackWidow V3", Description = "Full-size RGB mechanical gaming keyboard with tactile green switches.", Price = 429.00m, StockQuantity = 4 },
        new Product { ProductId = 3, CategoryId = 2, Name = "Logitech G Pro X Superlight", Description = "Ultra-lightweight 63g wireless esports gaming mouse.", Price = 549.00m, StockQuantity = 12 },
        new Product { ProductId = 4, CategoryId = 2, Name = "Razer Viper Mini", Description = "Compact 61g wired gaming mouse with optical switches.", Price = 139.00m, StockQuantity = 3 },
        new Product { ProductId = 5, CategoryId = 3, Name = "HyperX Cloud II", Description = "7.1 virtual surround sound gaming headset with memory foam earpads.", Price = 299.00m, StockQuantity = 10 },
        new Product { ProductId = 6, CategoryId = 3, Name = "SteelSeries Arctis Nova 1", Description = "Lightweight multi-platform gaming headset with clear mic.", Price = 249.00m, StockQuantity = 8 },
        new Product { ProductId = 7, CategoryId = 4, Name = "ASUS TUF 27\" 165Hz Monitor", Description = "27-inch Full HD IPS gaming monitor with 1ms response time.", Price = 899.00m, StockQuantity = 5 },
        new Product { ProductId = 8, CategoryId = 4, Name = "LG UltraGear 24\" 144Hz", Description = "24-inch IPS gaming monitor with FreeSync Premium.", Price = 649.00m, StockQuantity = 7 },
        new Product { ProductId = 9, CategoryId = 5, Name = "SteelSeries QcK Large Mousepad", Description = "Micro-woven cloth surface for precise mouse tracking.", Price = 69.00m, StockQuantity = 25 },
        new Product { ProductId = 10, CategoryId = 5, Name = "Anker 7-Port USB 3.0 Hub", Description = "High-speed USB hub for peripherals and accessories.", Price = 119.00m, StockQuantity = 2 }
    };
}
