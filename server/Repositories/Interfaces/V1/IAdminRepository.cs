using server.Models;

namespace server.Repositories.Interfaces.V1
{
    public interface IAdminRepository
    {
        Task<Admin?> GetByEmailAsync(string email);
    }
}