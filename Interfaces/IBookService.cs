using BookManagementSystem.Models;

namespace BookManagementSystem.Interfaces;

/// <summary>
/// Defines the contract for book management operations.
/// </summary>
public interface IBookService
{
    /// <summary>
    /// Adds a new book to the database.
    /// </summary>
    /// <param name="book">The book to add.</param>
    /// <returns>A tuple containing success status and a message.</returns>
    Task<(bool Success, string Message)> AddBookAsync(Book book);

    /// <summary>
    /// Gets all books from the database.
    /// </summary>
    /// <returns>A list of all books.</returns>
    Task<List<Book>> GetAllBooksAsync();

    /// <summary>
    /// Gets a book by its ID.
    /// </summary>
    /// <param name="bookId">The book ID.</param>
    /// <returns>The book if found; otherwise, null.</returns>
    Task<Book?> GetBookByIdAsync(int bookId);

    /// <summary>
    /// Gets a book by its ISBN.
    /// </summary>
    /// <param name="isbn">The ISBN.</param>
    /// <returns>The book if found; otherwise, null.</returns>
    Task<Book?> GetBookByIsbnAsync(string isbn);

    /// <summary>
    /// Searches for books by title or ISBN.
    /// </summary>
    /// <param name="searchTerm">The search term.</param>
    /// <returns>A list of matching books.</returns>
    Task<List<Book>> SearchBooksAsync(string searchTerm);

    /// <summary>
    /// Updates an existing book.
    /// </summary>
    /// <param name="book">The book with updated information.</param>
    /// <returns>A tuple containing success status and a message.</returns>
    Task<(bool Success, string Message)> UpdateBookAsync(Book book);

    /// <summary>
    /// Deletes a book by its ID.
    /// </summary>
    /// <param name="bookId">The book ID.</param>
    /// <returns>A tuple containing success status and a message.</returns>
    Task<(bool Success, string Message)> DeleteBookAsync(int bookId);

    /// <summary>
    /// Checks if an ISBN already exists in the database.
    /// </summary>
    /// <param name="isbn">The ISBN to check.</param>
    /// <param name="excludeBookId">Optional book ID to exclude from the check (for updates).</param>
    /// <returns>True if the ISBN exists; otherwise, false.</returns>
    Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null);
}
