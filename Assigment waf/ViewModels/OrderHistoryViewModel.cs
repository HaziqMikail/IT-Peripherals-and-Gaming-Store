using Assigment_waf.Models;

namespace Assigment_waf.ViewModels;

public class OrderHistoryViewModel
{
    public IEnumerable<Order> Orders { get; set; } = Enumerable.Empty<Order>();
}
