using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BookManagementSystem.Data;

/// <summary>
/// Factory for creating BookDbContext instances at design time.
/// Required for Entity Framework Core migrations.
/// </summary>
public class BookDbContextFactory : IDesignTimeDbContextFactory<BookDbContext>
{
    /// <summary>
    /// Creates a new instance of BookDbContext for design-time operations.
    /// </summary>
    /// <param name="args">Command line arguments.</param>
    /// <returns>A configured BookDbContext instance.</returns>
    public BookDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BookDbContext>();
        optionsBuilder.UseSqlite("Data Source=books.db");

        return new BookDbContext(optionsBuilder.Options);
    }
}
