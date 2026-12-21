using Microsoft.AspNetCore.Mvc;
using SalesManagement.BLL.Services;
using SalesManagement.Model.Entities;

namespace SalesManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleDetailsController : ControllerBase
    {
        private readonly ISaleDetailsService _saleDetailsService;

        public SaleDetailsController(ISaleDetailsService saleDetailsService)
        {
            _saleDetailsService = saleDetailsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var details = await _saleDetailsService.GetAllAsync();
            return Ok(details);
        }

        // Get details by Sale ID
        [HttpGet("sale/{saleId}")]
        public async Task<IActionResult> GetBySaleId(int saleId)
        {
            var details = await _saleDetailsService.GetAllAsync();

            var saleDetails = details
                .Where(d => d.SaleId == saleId)
                .ToList();

            return Ok(saleDetails);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var detail = await _saleDetailsService.GetByIdAsync(id);

            if (detail == null)
                return NotFound();

            return Ok(detail);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SaleDetails saleDetails)
        {
            await _saleDetailsService.AddAsync(saleDetails);
            return Ok(saleDetails);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, SaleDetails saleDetails)
        {
            if (id != saleDetails.Id)
                return BadRequest();

            var existingDetails = await _saleDetailsService.GetByIdAsync(id);

            if (existingDetails == null)
                return NotFound();

            await _saleDetailsService.UpdateAsync(saleDetails);
            return Ok(saleDetails);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var detail = await _saleDetailsService.GetByIdAsync(id);

            if (detail == null)
                return NotFound();

            await _saleDetailsService.DeleteAsync(id);
            return Ok("Sale details deleted successfully.");
        }
    }
}