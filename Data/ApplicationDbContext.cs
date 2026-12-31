using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace DarElkotb.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
  : IdentityDbContext<IdentityUser<int>, IdentityRole<int>, int>(options)
{
  public DbSet<Book> Books { get; set; }
  public DbSet<Author> Authors { get; set; }
  public DbSet<Publisher> Publishers { get; set; }
  public DbSet<Category> Categories { get; set; }

  protected override void OnModelCreating(ModelBuilder builder)
  {
    base.OnModelCreating(builder);

    builder.Entity<Book>().Property(b => b.Price).HasPrecision(18, 2);

    // Deleting a Category, Publisher or Author must never take its Books with it
    builder.Entity<Book>().HasOne(b => b.Category).WithMany(c => c.Books)
      .HasForeignKey(b => b.CategoryId).OnDelete(DeleteBehavior.Restrict);
    builder.Entity<Book>().HasOne(b => b.Publisher).WithMany(p => p.Books)
      .HasForeignKey(b => b.PublisherId).OnDelete(DeleteBehavior.Restrict);
    builder.Entity<Book>().HasOne(b => b.Author).WithMany(a => a.Books)
      .HasForeignKey(b => b.AuthorId).OnDelete(DeleteBehavior.Restrict);
  }
}
