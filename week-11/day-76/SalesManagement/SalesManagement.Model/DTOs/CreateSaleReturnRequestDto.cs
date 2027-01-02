
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.DTOs
{
    public class CreateSaleReturnRequestDto : IValidatableObject
    {
        [Range(1, int.MaxValue)]
        public int SaleId { get; set; }

        public DateTime ReturnDate { get; set; } = DateTime.UtcNow;

        // Return settlement record payment method:
        // 1 = Cash, 2 = Bank, 3 = bKash, 4 = Nagad
        [Range(1, 4)]
        public int PaymentMethod { get; set; } = 1;

        // Actual amount refunded to the customer.
        // Any remaining amount will stay as customer advance.
        [Range(typeof(decimal), "0", "9999999999999999")]
        public decimal RefundPaidAmount { get; set; } = 0;

        // Actual refund payment method:
        // 1 = Cash, 2 = Bank, 3 = bKash, 4 = Nagad
        // Required only when RefundPaidAmount > 0.
        [Range(1, 4)]
        public int? RefundPaymentMethod { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 3)]
        public string ReturnReason { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Notes { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "At least one return item is required.")]
        public List<CreateSaleReturnItemDto> Items { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (RefundPaidAmount != decimal.Round(RefundPaidAmount, 2))
            {
                yield return new ValidationResult(
                    "RefundPaidAmount cannot have more than 2 decimal places.",
                    new[] { nameof(RefundPaidAmount) });
            }

            if (RefundPaidAmount > 0 && RefundPaymentMethod == null)
            {
                yield return new ValidationResult(
                    "RefundPaymentMethod is required when RefundPaidAmount is greater than zero.",
                    new[] { nameof(RefundPaymentMethod) });
            }

            if (RefundPaidAmount == 0 && RefundPaymentMethod != null)
            {
                yield return new ValidationResult(
                    "RefundPaymentMethod must be null when RefundPaidAmount is zero.",
                    new[] { nameof(RefundPaymentMethod) });
            }
        }
    }

    public class CreateSaleReturnItemDto : IValidatableObject
    {
        [Range(1, int.MaxValue)]
        public int SaleDetailId { get; set; }

        [Range(typeof(decimal), "0.01", "9999999999999999")]
        public decimal Quantity { get; set; }

        // 1 = Normal, 2 = Damaged
        [Range(1, 2)]
        public int Condition { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (Quantity != decimal.Round(Quantity, 2))
            {
                yield return new ValidationResult(
                    "Quantity cannot have more than 2 decimal places.",
                    new[] { nameof(Quantity) });
            }
        }
    }
}
