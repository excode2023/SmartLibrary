using Microsoft.EntityFrameworkCore;
using SmartLibrary.Api.Models;

namespace SmartLibrary.Api.Data;
public class SmartLibraryDbContext : DbContext
{
 public SmartLibraryDbContext(DbContextOptions<SmartLibraryDbContext> option) : base(option)
    {
     
    }
 public DbSet<Book> Books => Set<Book>();
 public DbSet<BookCopy> bookCopies => Set<BookCopy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Book>()
        .Property(book => book.Title)
        .HasMaxLength(200)
        .IsRequired();

        modelBuilder.Entity<BookCopy>()
        .HasOne<Book>()
        .WithMany()
        .HasForeignKey(copy => copy.BookId)
        .OnDelete(DeleteBehavior.Restrict);

    }
 
}

