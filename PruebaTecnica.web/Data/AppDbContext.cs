using Microsoft.EntityFrameworkCore;
using PruebaTecnica.web.Entities;

namespace PruebaTecnica.web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);

                entity.Property(e => e.UserId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasMaxLength(9);

                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(256);
            });
        }
    }
} 