using dl.api.Data;
using dl.api.Models;
using dl.api.Services.Interfaces.Repository;

namespace dl.api.Services.Implementation.Repository
{
    public class CommentRepository : Repository<Comment>, ICommentRepository
    {
        public CommentRepository(AppDbContext context) : base(context)
        {
        }
    }
}
