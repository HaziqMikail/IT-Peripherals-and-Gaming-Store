using System.ComponentModel.DataAnnotations;

namespace Assigment_waf.Models;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Recipient name is required.")]
    public string DeliveryName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Delivery address is required.")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Enter a valid phone number.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Card number is required.")]
    public string CardNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Expiry date is required.")]
    public string Expiry { get; set; } = string.Empty;

    [Required(ErrorMessage = "CVV is required.")]
    public string Cvv { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }
    public decimal BundleDiscount { get; set; }
    public decimal Total { get; set; }
}
