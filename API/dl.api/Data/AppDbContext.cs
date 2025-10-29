using dl.api.Models;
using Microsoft.EntityFrameworkCore;

namespace dl.api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Post> Posts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Post>()
                .HasIndex(p => p.Slug)
                .IsUnique();

            modelBuilder.Entity<Post>()
                .HasOne(p => p.Category) 
                .WithMany(c => c.Posts) 
                .HasForeignKey(p => p.CategoryId); 

            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Post) 
                .WithMany(p => p.Comments) 
                .HasForeignKey(c => c.PostId) 
                .OnDelete(DeleteBehavior.Cascade); 
        }
    }
}
