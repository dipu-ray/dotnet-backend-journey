
using Microsoft.AspNetCore.Mvc;
using SalesManagement.BLL.Services;
using SalesManagement.Model.Entities;

namespace SalesManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitController : ControllerBase
    {
        private readonly IUnitService _unitService;

        public UnitController(IUnitService unitService)
        {
            _unitService = unitService;
        }

        // GET: api/Unit
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var units = await _unitService.GetAllAsync();
            return Ok(units);
        }

        // GET: api/Unit/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var unit = await _unitService.GetByIdAsync(id);

            if (unit == null)
                return NotFound(new { message = "Unit not found." });

            return Ok(unit);
        }

        // POST: api/Unit
        [HttpPost]
        public async Task<IActionResult> Create(Unit unit)
        {
            if (string.IsNullOrWhiteSpace(unit.Name))
                return BadRequest(new { message = "Unit name is required." });

            if (string.IsNullOrWhiteSpace(unit.ShortName))
                return BadRequest(new { message = "Unit short name is required." });

            var createdUnit = await _unitService.CreateAsync(unit);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdUnit.Id },
                createdUnit);
        }

        // PUT: api/Unit/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Unit unit)
        {
            if (string.IsNullOrWhiteSpace(unit.Name))
                return BadRequest(new { message = "Unit name is required." });

            if (string.IsNullOrWhiteSpace(unit.ShortName))
                return BadRequest(new { message = "Unit short name is required." });

            var updated = await _unitService.UpdateAsync(id, unit);

            if (!updated)
                return NotFound(new { message = "Unit not found." });

            return Ok(new { message = "Unit updated successfully." });
        }

        // DELETE: api/Unit/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _unitService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Unit not found." });

            return Ok(new { message = "Unit deleted successfully." });
        }
    }
}
