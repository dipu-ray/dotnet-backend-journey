
using System.ComponentModel.DataAnnotations;

namespace SalesManagement.Model.DTOs
{
    public class UpdateSaleNotesRequestDto
    {
        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        public string? Notes { get; set; }
    }
}
