using Microsoft.AspNetCore.Mvc;
using SalesManagement.BLL.Services;

namespace SalesManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleDetailsController : ControllerBase
    {
        private readonly ISaleDetailsService _saleDetailsService;

        public SaleDetailsController(
            ISaleDetailsService saleDetailsService)
        {
            _saleDetailsService = saleDetailsService;
        }

        // GET: api/SaleDetails
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var details = await _saleDetailsService.GetAllAsync();

            return Ok(details);
        }

        // GET: api/SaleDetails/sale/5
        [HttpGet("sale/{saleId:int}")]
        public async Task<IActionResult> GetBySaleId(int saleId)
        {
            if (saleId <= 0)
                return BadRequest(new
                {
                    message = "Invalid sale ID."
                });

            var details = await _saleDetailsService.GetAllAsync();

            var saleDetails = details
                .Where(d => d.SaleId == saleId)
                .ToList();

            return Ok(saleDetails);
        }

        // GET: api/SaleDetails/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new
                {
                    message = "Invalid sale detail ID."
                });

            var detail = await _saleDetailsService.GetByIdAsync(id);

            if (detail == null)
                return NotFound(new
                {
                    message = "Sale details not found."
                });

            return Ok(detail);
        }
    }
}