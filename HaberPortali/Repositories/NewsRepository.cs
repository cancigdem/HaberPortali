using System.Globalization;
using HaberPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace HaberPortali.Repositories
{
    public class NewsRepository : GenericRepository<News>
    {
        public NewsRepository(AppDbContext context) : base(context)
        {
        }

        private IQueryable<News> Published()
        {
            return _context.News
                .Include(n => n.Category)
                .Where(n => n.IsActive && n.Category!.IsActive)
                .OrderByDescending(n => n.Created)
                .AsNoTracking();
        }

        public Task<List<News>> GetLatestAsync(int take, IEnumerable<int>? excludeIds = null)
        {
            var exclude = (excludeIds ?? Enumerable.Empty<int>()).ToList();
            return Published().Where(n => !exclude.Contains(n.Id)).Take(take).ToListAsync();
        }

        public Task<List<News>> GetHeadlinesAsync(int take)
        {
            return Published().Where(n => n.IsHeadline).Take(take).ToListAsync();
        }

        public Task<List<News>> GetBreakingAsync(int? take = null)
        {
            var query = Published().Where(n => n.IsBreaking);
            return (take.HasValue ? query.Take(take.Value) : query).ToListAsync();
        }

        public Task<List<News>> GetByCategoryAsync(int categoryId, int? take = null, int? excludeId = null)
        {
            var query = Published().Where(n => n.CategoryId == categoryId && n.Id != excludeId);
            return (take.HasValue ? query.Take(take.Value) : query).ToListAsync();
        }

        public async Task<List<News>> SearchAsync(string term)
        {
            if (_context.Database.IsSqlite())
            {
                var compare = new CultureInfo("tr-TR").CompareInfo;
                bool Contains(string text) => compare.IndexOf(text, term, CompareOptions.IgnoreCase) >= 0;

                var news = await Published().ToListAsync();
                return news.Where(n => Contains(n.Title) || Contains(n.Summary) || Contains(n.Content)).ToList();
            }

            return await Published()
                .Where(n => n.Title.Contains(term) || n.Summary.Contains(term) || n.Content.Contains(term))
                .ToListAsync();
        }

        public Task<News?> GetPublishedByIdAsync(int id)
        {
            return Published().FirstOrDefaultAsync(n => n.Id == id);
        }

        public Task<List<News>> GetAllForAdminAsync(int? take = null)
        {
            var query = _context.News.Include(n => n.Category)
                .OrderByDescending(n => n.Created).AsNoTracking();
            return (take.HasValue ? query.Take(take.Value) : query).ToListAsync();
        }

        public Task<Dictionary<int, int>> GetCountsByCategoryAsync()
        {
            return _context.News.GroupBy(n => n.CategoryId)
                .ToDictionaryAsync(g => g.Key, g => g.Count());
        }
    }
}
