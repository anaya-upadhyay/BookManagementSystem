using BookManagementSystem.Data;
using BookManagementSystem.Interfaces;
using BookManagementSystem.Services;
using BookManagementSystem.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookManagementSystem;

/// <summary>
/// Main entry point for the Book Management System application.
/// </summary>
class Program
{
    static async Task Main(string[] args)
    {
        // Configure services
        var serviceProvider = ConfigureServices();

        // Ensure database is created
        await EnsureDatabaseCreatedAsync(serviceProvider);

        // Run the application
        var bookManager = serviceProvider.GetRequiredService<BookManager>();
        await bookManager.RunAsync();
    }

    /// <summary>
    /// Configures dependency injection services.
    /// </summary>
    /// <returns>The configured service provider.</returns>
    private static ServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        // Configure SQLite database
        var connectionString = "Data Source=books.db";
        services.AddDbContext<BookDbContext>(options =>
            options.UseSqlite(connectionString));

        // Register services
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<BookManager>();

        return services.BuildServiceProvider();
    }

    /// <summary>
    /// Ensures the database is created and migrations are applied.
    /// </summary>
    /// <param name="serviceProvider">The service provider.</param>
    private static async Task EnsureDatabaseCreatedAsync(ServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BookDbContext>();

        try
        {
            // This will create the database and apply any pending migrations
            await context.Database.EnsureCreatedAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing database: {ex.Message}");
            throw;
        }
    }
}
