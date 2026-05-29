using Microsoft.EntityFrameworkCore;
using Music_Management.Models;

namespace Music_Management.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Song> Songs { get; set; }
    public DbSet<Singer> Singers { get; set; }
    public DbSet<Composer> Composers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Song>()
            .HasOne(s => s.Singer)
            .WithMany(s => s.Songs)
            .HasForeignKey(s => s.SingerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Song>()
            .HasOne(s => s.Composer)
            .WithMany(c => c.Songs)
            .HasForeignKey(s => s.ComposerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}