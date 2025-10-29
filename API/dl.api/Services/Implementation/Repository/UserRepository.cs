using dl.api.Data;
using dl.api.Models;
using dl.api.Services.Interfaces.Repository;
using Microsoft.EntityFrameworkCore;

namespace dl.api.Services.Implementation.Repository
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
