using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HaberPortali.Models
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();
            var connection = LocalDbConnection.Resolve(config.GetConnectionString("sqlCon")!);
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(connection)
                .Options;
            return new AppDbContext(options);
        }
    }

    public class SqliteAppDbContextFactory : IDesignTimeDbContextFactory<SqliteAppDbContext>
    {
        public SqliteAppDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<SqliteAppDbContext>()
                .UseSqlite("Data Source=HaberPortali.db")
                .Options;
            return new SqliteAppDbContext(options);
        }
    }
}
