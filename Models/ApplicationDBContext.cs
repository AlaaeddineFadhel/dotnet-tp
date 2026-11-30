using Microsoft.EntityFrameworkCore;

namespace TP1.Models;

public class ApplicationDBContext : DbContext
{
    public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
    :base(options){ }
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Action" },
            new Genre { Id = 2, Name = "Comedy" },
            new Genre { Id = 3, Name = "Drama" }); 
        modelBuilder.Entity<Movie>().HasData(
            new Movie { Id = 1, Name = "aot", IsAvailable = true },
            new Movie { Id = 2, Name = "DBZ" ,IsAvailable = true },
            new Movie { Id = 3, Name = "Naruto" ,IsAvailable = true});
    }
        
    
}