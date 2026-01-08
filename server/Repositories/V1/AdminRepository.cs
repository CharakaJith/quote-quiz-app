using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Models;
using server.Repositories.Interfaces.V1;

namespace server.Repositories.V1
{
    public class AdminRepository : IAdminRepository
    {
        private readonly AppDbContext _context;

        public AdminRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Admin?> GetByEmailAsync(string email)
        {
            return  await _context.Admins
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Email == email);
        }
    }
}