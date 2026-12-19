using HaberPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace HaberPortali.Repositories
{
    public class CategoryRepository : GenericRepository<Category>
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Category>> GetActiveAsync()
        {
            return await Where(c => c.IsActive).OrderBy(c => c.Id).AsNoTracking().ToListAsync();
        }
    }
}
