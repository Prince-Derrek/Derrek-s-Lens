using dl.api.Models;

namespace dl.api.Services.Interfaces.Repository
{
    public interface IPostRepository : IRepository<Post>
    {
        Task<Post?> GetBySlugAsync(string slug);
    }
}
