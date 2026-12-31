using System.ComponentModel.DataAnnotations;

namespace Assigment_waf.ViewModels;

public class CheckoutViewModel
{
    [Required]
    public string DeliveryName { get; set; } = string.Empty;

    [Required]
    public string Address { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string Phone { get; set; } = string.Empty;

    public string CardNumber { get; set; } = string.Empty;
    public string Expiry { get; set; } = string.Empty;
    public string Cvv { get; set; } = string.Empty;
}
