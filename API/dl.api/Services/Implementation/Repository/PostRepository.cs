using dl.api.Data;
using dl.api.Models;
using dl.api.Services.Interfaces.Repository;
using Microsoft.EntityFrameworkCore;

namespace dl.api.Services.Implementation.Repository
{
    public class PostRepository : Repository<Post>, IPostRepository
    {
        public PostRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Post?> GetBySlugAsync(string slug)
        {
            return await _dbSet
                .Include(p => p.Category) 
                .Include(p => p.Comments) 
                .FirstOrDefaultAsync(p => p.Slug == slug);
        }
    }
}
