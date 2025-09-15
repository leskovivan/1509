using Microsoft.EntityFrameworkCore;

namespace _1509.Models
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }

        public DbSet<Publication> Publications { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Subscriber> Subscribers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Publication>()
                .HasMany(p => p.Categories)
                .WithMany(c => c.Publications);

            modelBuilder.Entity<Subscriber>()
                .Property(e => e.Date)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
