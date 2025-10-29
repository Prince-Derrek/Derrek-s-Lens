using dl.api.Data;
using dl.api.Models;
using dl.api.Services.Interfaces.Repository;

namespace dl.api.Services.Implementation.Repository
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
            
        }
    }
}
