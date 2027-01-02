using System.ComponentModel.DataAnnotations;

namespace Assigment_waf.Models;

// Form model for user registration
public class RegisterViewModel
{
    [Required(ErrorMessage = "Full name is required.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your password.")]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;
}

// Form model for user login
public class LoginViewModel
{
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}

// Form model for delivery and simulated payment at checkout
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

// Form model for admin create/edit product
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
