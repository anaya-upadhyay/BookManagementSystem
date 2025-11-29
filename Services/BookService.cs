using BookManagementSystem.Data;
using BookManagementSystem.Interfaces;
using BookManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Services;

/// <summary>
/// Implements book management operations.
/// </summary>
public class BookService : IBookService
{
    private readonly BookDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="BookService"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    public BookService(BookDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Adds a new book to the database.
    /// </summary>
    /// <param name="book">The book to add.</param>
    /// <returns>A tuple containing success status and a message.</returns>
    public async Task<(bool Success, string Message)> AddBookAsync(Book book)
    {
        try
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(book.Title))
                return (false, "Title is required.");

            if (string.IsNullOrWhiteSpace(book.AuthorName))
                return (false, "Author name is required.");

            if (string.IsNullOrWhiteSpace(book.ISBN))
                return (false, "ISBN is required.");

            // Check if ISBN already exists
            if (await IsbnExistsAsync(book.ISBN))
                return (false, "ISBN already exists. Please use a unique ISBN.");

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return (true, $"Book '{book.Title}' added successfully with ID: {book.BookId}");
        }
        catch (Exception ex)
        {
            return (false, $"Error adding book: {ex.Message}");
        }
    }

    /// <summary>
    /// Gets all books from the database.
    /// </summary>
    /// <returns>A list of all books.</returns>
    public async Task<List<Book>> GetAllBooksAsync()
    {
        try
        {
            return await _context.Books
                .OrderBy(b => b.Title)
                .ToListAsync();
        }
        catch
        {
            return new List<Book>();
        }
    }

    /// <summary>
    /// Gets a book by its ID.
    /// </summary>
    /// <param name="bookId">The book ID.</param>
    /// <returns>The book if found; otherwise, null.</returns>
    public async Task<Book?> GetBookByIdAsync(int bookId)
    {
        try
        {
            return await _context.Books.FindAsync(bookId);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Gets a book by its ISBN.
    /// </summary>
    /// <param name="isbn">The ISBN.</param>
    /// <returns>The book if found; otherwise, null.</returns>
    public async Task<Book?> GetBookByIsbnAsync(string isbn)
    {
        try
        {
            return await _context.Books
                .FirstOrDefaultAsync(b => b.ISBN == isbn);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Searches for books by title or ISBN.
    /// </summary>
    /// <param name="searchTerm">The search term.</param>
    /// <returns>A list of matching books.</returns>
    public async Task<List<Book>> SearchBooksAsync(string searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<Book>();

            var term = searchTerm.ToLower();

            return await _context.Books
                .Where(b => b.Title.ToLower().Contains(term) ||
                           b.ISBN.ToLower().Contains(term))
                .OrderBy(b => b.Title)
                .ToListAsync();
        }
        catch
        {
            return new List<Book>();
        }
    }

    /// <summary>
    /// Updates an existing book.
    /// </summary>
    /// <param name="book">The book with updated information.</param>
    /// <returns>A tuple containing success status and a message.</returns>
    public async Task<(bool Success, string Message)> UpdateBookAsync(Book book)
    {
        try
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(book.Title))
                return (false, "Title is required.");

            if (string.IsNullOrWhiteSpace(book.AuthorName))
                return (false, "Author name is required.");

            if (string.IsNullOrWhiteSpace(book.ISBN))
                return (false, "ISBN is required.");

            // Check if book exists
            var existingBook = await _context.Books.FindAsync(book.BookId);
            if (existingBook == null)
                return (false, "Book not found.");

            // Check if ISBN already exists for another book
            if (await IsbnExistsAsync(book.ISBN, book.BookId))
                return (false, "ISBN already exists for another book.");

            // Update properties
            existingBook.Title = book.Title;
            existingBook.Edition = book.Edition;
            existingBook.AuthorName = book.AuthorName;
            existingBook.PublisherName = book.PublisherName;
            existingBook.ISBN = book.ISBN;
            existingBook.URL = book.URL;

            await _context.SaveChangesAsync();

            return (true, $"Book '{book.Title}' updated successfully.");
        }
        catch (Exception ex)
        {
            return (false, $"Error updating book: {ex.Message}");
        }
    }

    /// <summary>
    /// Deletes a book by its ID.
    /// </summary>
    /// <param name="bookId">The book ID.</param>
    /// <returns>A tuple containing success status and a message.</returns>
    public async Task<(bool Success, string Message)> DeleteBookAsync(int bookId)
    {
        try
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
                return (false, "Book not found.");

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return (true, $"Book '{book.Title}' deleted successfully.");
        }
        catch (Exception ex)
        {
            return (false, $"Error deleting book: {ex.Message}");
        }
    }

    /// <summary>
    /// Checks if an ISBN already exists in the database.
    /// </summary>
    /// <param name="isbn">The ISBN to check.</param>
    /// <param name="excludeBookId">Optional book ID to exclude from the check (for updates).</param>
    /// <returns>True if the ISBN exists; otherwise, false.</returns>
    public async Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null)
    {
        try
        {
            if (excludeBookId.HasValue)
            {
                return await _context.Books
                    .AnyAsync(b => b.ISBN == isbn && b.BookId != excludeBookId.Value);
            }

            return await _context.Books
                .AnyAsync(b => b.ISBN == isbn);
        }
        catch
        {
            return false;
        }
    }
}
