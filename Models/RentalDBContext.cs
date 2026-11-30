using Microsoft.EntityFrameworkCore;

namespace TP1.Models;

public class RentalDBContext : DbContext
{
    public RentalDBContext(DbContextOptions<RentalDBContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Rental> Rentals => Set<Rental>();
    public DbSet<MembershipType> MembershipTypes => Set<MembershipType>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.HasDefaultSchema("rental");
}