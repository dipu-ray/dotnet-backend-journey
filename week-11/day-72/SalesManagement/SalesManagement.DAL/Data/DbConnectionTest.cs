
using Microsoft.EntityFrameworkCore;

namespace SalesManagement.DAL.Data
{
    public class DbConnectionTest
    {
        private readonly ApplicationDbContext _context;

        public DbConnectionTest(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CanConnectAsync()
        {
            return await _context.Database.CanConnectAsync();
        }
    }
}
