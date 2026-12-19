using Microsoft.EntityFrameworkCore;

namespace HaberPortali.Models
{
    public class SqliteAppDbContext : AppDbContext
    {
        public SqliteAppDbContext(DbContextOptions<SqliteAppDbContext> options) : base(options)
        {
        }
    }
}
