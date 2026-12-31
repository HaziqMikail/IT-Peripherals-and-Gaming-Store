namespace Assigment_waf.Models;

public class AppUser
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Customer";
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public static List<AppUser> All { get; } = new()
    {
        new AppUser { UserId = 1, FullName = "Admin User", Email = "admin@shop.local", PasswordHash = "Admin@123", Role = "Admin" },
        new AppUser { UserId = 2, FullName = "Sample Customer", Email = "customer@shop.local", PasswordHash = "Customer@123", Role = "Customer" }
    };
}
