using dl.api.Models;

namespace dl.api.Services.Interfaces.Repository
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetUserByEmailAsync(string email);
    }
}
