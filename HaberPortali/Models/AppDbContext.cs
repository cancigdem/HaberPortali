using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HaberPortali.Models
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public DbSet<News> News { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }

        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name).HasMaxLength(50);
                entity.HasIndex(c => c.Name).IsUnique();
            });

            modelBuilder.Entity<News>(entity =>
            {
                entity.Property(n => n.Title).HasMaxLength(150);
                entity.Property(n => n.Summary).HasMaxLength(300);
                entity.Property(n => n.ImagePath).HasMaxLength(200);

                if (Database.IsSqlServer())
                {
                    entity.Property(n => n.Title).UseCollation("Turkish_CI_AS");
                    entity.Property(n => n.Summary).UseCollation("Turkish_CI_AS");
                    entity.Property(n => n.Content).UseCollation("Turkish_CI_AS");
                }

                entity.HasOne(n => n.Category)
                      .WithMany(c => c.News)
                      .HasForeignKey(n => n.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Comment>(entity =>
            {
                entity.Property(c => c.Text).HasMaxLength(1000);

                entity.HasOne(c => c.News)
                      .WithMany()
                      .HasForeignKey(c => c.NewsId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(c => c.User)
                      .WithMany()
                      .HasForeignKey(c => c.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Seed();
        }
    }
}
