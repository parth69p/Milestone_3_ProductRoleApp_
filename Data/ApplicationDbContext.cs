using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProductRoleApp.Models;


namespace ProductRoleApp.Data
{
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }


public DbSet<Product> Products => Set<Product>();


protected override void OnModelCreating(ModelBuilder builder)
{
    base.OnModelCreating(builder);

    builder.Entity<Product>(e =>
    {
        e.Property(p => p.Name)
            .HasMaxLength(120)
            .IsRequired();

        e.Property(p => p.Price)
            .HasPrecision(18, 2) // 18 digits total, 2 decimal places
            .IsRequired();
    });
}

}
}