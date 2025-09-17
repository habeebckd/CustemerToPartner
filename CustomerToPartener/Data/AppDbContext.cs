using CustomerToPartener.Model;
using Microsoft.EntityFrameworkCore;

namespace CustomerToPartener.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Partner> Partners { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>(eb =>
            {
                eb.ToTable("Customers");
                eb.HasKey(c => c.Id);
                eb.Property(c => c.Name).IsRequired().HasMaxLength(200);
                eb.Property(c => c.Email).IsRequired().HasMaxLength(200);
               
            });

            modelBuilder.Entity<Partner>(eb =>
            {
                eb.ToTable("Partners");
                eb.HasKey(p => p.Id);
                eb.Property(p => p.Name).IsRequired().HasMaxLength(200);
                eb.Property(p => p.Email).IsRequired().HasMaxLength(200);
               });
        }
    }


}
