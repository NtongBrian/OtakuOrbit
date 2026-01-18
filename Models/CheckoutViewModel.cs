using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace OtakuOrbit.Models
{
    public class CheckoutViewModel : IValidatableObject
    {
        // Shipping Information
        [Required(ErrorMessage = "Full name is required")]
        [Display(Name = "Full Name")]
        [StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [Display(Name = "Street Address")]
        [StringLength(200)]
        public string Address { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(50)]
        public string City { get; set; }

        [Required(ErrorMessage = "Postal code is required")]
        [Display(Name = "Postal Code")]
        [StringLength(20)]
        public string PostalCode { get; set; }

        [Required(ErrorMessage = "Country is required")]
        [StringLength(50)]
        public string Country { get; set; }

        // Payment Information
        [Required(ErrorMessage = "Cardholder name is required")]
        [Display(Name = "Name on Card")]
        public string CardholderName { get; set; }

        // Allow digits, spaces and dashes in the input so formatted card numbers (e.g. "4242 4242 4242 4242")
        // won't immediately fail server-side regex. We'll enforce digit-count in Validate().
        [Required(ErrorMessage = "Card number is required")]
        [Display(Name = "Card Number")]
        public string CardNumber { get; set; }

        [Required(ErrorMessage = "Expiry month is required")]
        [Display(Name = "Expiry Month")]
        [Range(1, 12, ErrorMessage = "Invalid month")]
        public int ExpiryMonth { get; set; }

        [Required(ErrorMessage = "Expiry year is required")]
        [Display(Name = "Expiry Year")]
        [Range(2024, 2035, ErrorMessage = "Invalid year")]
        public int ExpiryYear { get; set; }

        [Required(ErrorMessage = "CVV is required")]
        [Display(Name = "CVV")]
        [StringLength(4, MinimumLength = 3, ErrorMessage = "Invalid CVV")]
        public string CVV { get; set; }

        // Order Summary
        public List<CartItem> CartItems { get; set; } = new();
        public decimal Subtotal { get; set; }
        public decimal ShippingCost { get; set; } = 5.99m;

        [Display(Name = "Tax Rate")]
        public decimal TaxRate { get; set; } = 0.13m;

        public decimal Tax { get; set; }
        public decimal Total { get; set; }

        // UI-only helpers: ❌ NO [Required] here
        [Display(Name = "Save Payment Method")]
        public bool SavePayment { get; set; } = false;

        [Display(Name = "Card Brand")]
        public string? CardBrand { get; set; }

        [Display(Name = "Card Last 4")]
        public string? CardLast4 { get; set; }

        public decimal CalculateTax() => Math.Round(Subtotal * TaxRate, 2);
        public decimal CalculateTotal() => Math.Round(Subtotal + ShippingCost + CalculateTax(), 2);

        public void UpdateCalculations()
        {
            Tax = CalculateTax();
            Total = CalculateTotal();
        }

        public void PopulateCardPreview(string cardNumberRaw)
        {
            if (string.IsNullOrEmpty(cardNumberRaw)) return;
            var cleaned = Regex.Replace(cardNumberRaw, "\\D", "");
            if (cleaned.Length >= 4)
            {
                CardLast4 = cleaned[^4..];
            }

            if (Regex.IsMatch(cleaned, "^4")) CardBrand = "visa";
            else if (Regex.IsMatch(cleaned, "^(5[1-5]|2[2-7])")) CardBrand = "mastercard";
            else if (Regex.IsMatch(cleaned, "^3[47]")) CardBrand = "amex";
            else CardBrand = "card";
        }

        // Validate the CardNumber input: accept formatted input but enforce 13-19 underlying digits
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // Card number
            if (string.IsNullOrWhiteSpace(CardNumber))
            {
                yield return new ValidationResult("Card number is required", new[] { nameof(CardNumber) });
                yield break;
            }

            // Allow spaces and dashes in the posted value, but check digit count
            var digitsOnly = Regex.Replace(CardNumber, @"\D", "");
            if (digitsOnly.Length < 13 || digitsOnly.Length > 19)
            {
                yield return new ValidationResult("Card number must contain 13–19 digits (spaces allowed).", new[] { nameof(CardNumber) });
            }

            // Optional: basic expiry check (not strictly required, but helpful)
            // If expiry fields are populated check that the card is not already expired
            
            yield break;
        }
    }
}
