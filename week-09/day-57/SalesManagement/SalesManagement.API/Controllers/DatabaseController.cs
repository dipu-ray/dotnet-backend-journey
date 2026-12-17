
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.Data;

namespace SalesManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DatabaseController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("connection-test")]
        public async Task<IActionResult> ConnectionTest()
        {
            bool isConnected = await _context.Database.CanConnectAsync();

            if (isConnected)
            {
                return Ok("Database connected successfully!");
            }

            return StatusCode(500, "Database connection failed!");
        }
    }
}
