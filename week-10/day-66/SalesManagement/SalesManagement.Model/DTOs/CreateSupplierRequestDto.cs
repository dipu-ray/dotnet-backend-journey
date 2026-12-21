
namespace SalesManagement.Model.DTOs
{
    public class CreateSupplierRequestDto
    {
        public string Name { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Address { get; set; }

        public decimal OpeningBalance { get; set; } = 0;
    }
}
