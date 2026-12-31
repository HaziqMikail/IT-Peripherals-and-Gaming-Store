namespace Assigment_waf.Models;

public class Order
{
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Placed";
    public List<OrderItem> Items { get; set; } = new();

    public static List<Order> All { get; } = new();
}
