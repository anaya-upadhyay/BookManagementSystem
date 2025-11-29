using BookManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Data;

/// <summary>
/// Database context for the Book Management System.
/// </summary>
public class BookDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BookDbContext"/> class.
    /// </summary>
    /// <param name="options">The options for this context.</param>
    public BookDbContext(DbContextOptions<BookDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Gets or sets the Books DbSet.
    /// </summary>
    public DbSet<Book> Books { get; set; } = null!;

    /// <summary>
    /// Configures the schema needed for the application.
    /// </summary>
    /// <param name="modelBuilder">The builder being used to construct the model for this context.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure unique constraint on ISBN
        modelBuilder.Entity<Book>()
            .HasIndex(b => b.ISBN)
            .IsUnique();

        // Configure table name
        modelBuilder.Entity<Book>()
            .ToTable("Books");
    }
}
