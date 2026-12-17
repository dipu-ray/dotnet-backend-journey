
using Microsoft.AspNetCore.Mvc;
using SalesManagement.BLL.Services;
using SalesManagement.Model.DTOs;

namespace SalesManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesReturnController : ControllerBase
    {
        private readonly ISaleReturnService _saleReturnService;

        public SalesReturnController(
            ISaleReturnService saleReturnService)
        {
            _saleReturnService = saleReturnService;
        }

        // CREATE SALE RETURN
        [HttpPost]
        public async Task<IActionResult> CreateReturn(
            [FromBody] SaleReturnRequestDto request)
        {
            try
            {
                var result =
                    await _saleReturnService.CreateReturnAsync(request);

                return Ok(new
                {
                    message = "Sale return created successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // GET ALL RETURNS BY SALE ID
        [HttpGet("sale/{saleId}")]
        public async Task<IActionResult> GetReturnsBySaleId(int saleId)
        {
            try
            {
                var result =
                    await _saleReturnService.GetReturnsBySaleIdAsync(saleId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // GET RETURN DETAILS BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReturnById(int id)
        {
            try
            {
                var result =
                    await _saleReturnService.GetReturnByIdAsync(id);

                if (result == null)
                {
                    return NotFound(new
                    {
                        message = "Sale return not found."
                    });
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
