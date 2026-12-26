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
        private readonly ILogger<DatabaseController> _logger;
        private readonly IWebHostEnvironment _environment;

        public DatabaseController(
            ApplicationDbContext context,
            ILogger<DatabaseController> logger,
            IWebHostEnvironment environment)
        {
            _context = context;
            _logger = logger;
            _environment = environment;
        }

        [HttpGet("connection-test")]
        public async Task<IActionResult> ConnectionTest()
        {
            // Restrict this diagnostic endpoint to Development.
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            try
            {
                bool isConnected =
                    await _context.Database.CanConnectAsync();

                if (isConnected)
                {
                    return Ok(new
                    {
                        message = "Database connected successfully!"
                    });
                }

                _logger.LogWarning(
                    "Database connection test failed.");

                return StatusCode(503, new
                {
                    message = "Database connection failed!"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An error occurred during database connection test.");

                return StatusCode(503, new
                {
                    message = "Unable to connect to the database."
                });
            }
        }
    }
}