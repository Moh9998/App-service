using Microsoft.EntityFrameworkCore;
using App_service.Core.Domain_Models;

namespace App_service.Infrastructure.Pesistance.Database
{
    // must be public; avoid the name "AppContext" (collides with System.AppContext)
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products
        {
            get;
            set;
        }       = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema("app"); // keep this in sync with the history table schema

            modelBuilder.Entity<Product>(entity => {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired( ).HasMaxLength(100);
            });
        }
    }
}
