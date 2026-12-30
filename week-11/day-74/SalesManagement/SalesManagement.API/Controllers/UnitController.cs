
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
            if (id <= 0)
                return BadRequest(new { message = "Invalid unit ID." });

            var unit = await _unitService.GetByIdAsync(id);

            if (unit == null)
                return NotFound(new { message = "Unit not found." });

            return Ok(unit);
        }

        // POST: api/Unit
        [HttpPost]
        public async Task<IActionResult> Create(Unit unit)
        {
            try
            {
                var createdUnit = await _unitService.CreateAsync(unit);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = createdUnit.Id },
                    createdUnit);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // PUT: api/Unit/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Unit unit)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid unit ID." });

            if (unit.Id != 0 && unit.Id != id)
                return BadRequest(new
                {
                    message = "Route ID and unit ID do not match."
                });

            try
            {
                var updated = await _unitService.UpdateAsync(id, unit);

                if (!updated)
                    return NotFound(new { message = "Unit not found." });

                return Ok(new { message = "Unit updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // DELETE: api/Unit/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid unit ID." });

            try
            {
                var deleted = await _unitService.DeleteAsync(id);

                if (!deleted)
                    return NotFound(new { message = "Unit not found." });

                return Ok(new { message = "Unit deleted successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }
    }
}
