using HaberPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace HaberPortali.Repositories
{
    public class CommentRepository : GenericRepository<Comment>
    {
        public CommentRepository(AppDbContext context) : base(context)
        {
        }

        public Task<List<Comment>> GetApprovedByNewsAsync(int newsId)
        {
            return _context.Comments
                .Include(c => c.User)
                .Where(c => c.NewsId == newsId && c.IsActive)
                .OrderBy(c => c.Created)
                .AsNoTracking()
                .ToListAsync();
        }

        public Task<List<Comment>> GetAllForAdminAsync()
        {
            return _context.Comments
                .Include(c => c.User)
                .Include(c => c.News)
                .OrderBy(c => c.IsActive)
                .ThenByDescending(c => c.Created)
                .AsNoTracking()
                .ToListAsync();
        }

        public Task<Comment?> GetWithDetailsAsync(int id)
        {
            return _context.Comments
                .Include(c => c.User)
                .Include(c => c.News)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
