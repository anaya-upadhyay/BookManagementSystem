using BookManagementSystem.Interfaces;
using BookManagementSystem.Models;

namespace BookManagementSystem.UI;

/// <summary>
/// Manages book operations with console UI integration.
/// </summary>
public class BookManager
{
    private readonly IBookService _bookService;

    /// <summary>
    /// Initializes a new instance of the <see cref="BookManager"/> class.
    /// </summary>
    /// <param name="bookService">The book service.</param>
    public BookManager(IBookService bookService)
    {
        _bookService = bookService;
    }

    /// <summary>
    /// Runs the main application loop.
    /// </summary>
    public async Task RunAsync()
    {
        ConsoleUI.Initialize();
        int selectedIndex = 0;
        bool running = true;

        while (running)
        {
            var leftContent = ConsoleUI.CreateWelcomeLeftPane();
            var rightContent = ConsoleUI.CreateMainMenuRightPane(selectedIndex);
            ConsoleUI.DrawFrame("BOOK MANAGEMENT SYSTEM", leftContent, rightContent,
                "(C) 2024 Book Management System v1.0");

            var key = Console.ReadKey(true);

            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    selectedIndex = selectedIndex > 0 ? selectedIndex - 1 : 5;
                    break;

                case ConsoleKey.DownArrow:
                    selectedIndex = selectedIndex < 5 ? selectedIndex + 1 : 0;
                    break;

                case ConsoleKey.Enter:
                    await HandleMenuSelection(selectedIndex);
                    if (selectedIndex == 5) running = false;
                    break;

                case ConsoleKey.Escape:
                    running = false;
                    break;
            }
        }

        Console.Clear();
        Console.CursorVisible = true;
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.BackgroundColor = ConsoleColor.Black;
        Console.WriteLine("Thank you for using Book Management System!");
    }

    /// <summary>
    /// Handles the menu selection.
    /// </summary>
    private async Task HandleMenuSelection(int selectedIndex)
    {
        switch (selectedIndex)
        {
            case 0:
                await AddBookAsync();
                break;
            case 1:
                await ListBooksAsync();
                break;
            case 2:
                await SearchBooksAsync();
                break;
            case 3:
                await EditBookAsync();
                break;
            case 4:
                await DeleteBookAsync();
                break;
            case 5:
                // Exit - handled in main loop
                break;
        }
    }

    /// <summary>
    /// Adds a new book.
    /// </summary>
    public async Task AddBookAsync()
    {
        var instructions = new List<string>
        {
            "Enter book details below.",
            "Required fields are marked",
            "with an asterisk (*).",
            "",
            "Press ESC to cancel."
        };

        var rightContent = ConsoleUI.CreateInfoRightPane("Add Book", instructions);
        var leftContent = new List<string>
        {
            "",
            "  ┌─ ADD NEW BOOK ─────────────────────────────────────────────────────────────────────────────────────────────────┐",
            ""
        };

        ConsoleUI.DrawFrame("BOOK MANAGEMENT SYSTEM - Add Book", leftContent, rightContent,
            "Enter book information");

        Console.SetCursorPosition(2, 5);
        Console.CursorVisible = true;

        try
        {
            Console.WriteLine();
            Console.Write("  Title *: ");
            var title = Console.ReadLine() ?? "";

            Console.Write("  Edition: ");
            var edition = Console.ReadLine();

            Console.Write("  Author Name *: ");
            var author = Console.ReadLine() ?? "";

            Console.Write("  Publisher Name: ");
            var publisher = Console.ReadLine();

            Console.Write("  ISBN *: ");
            var isbn = Console.ReadLine() ?? "";

            Console.Write("  URL: ");
            var url = Console.ReadLine();

            Console.CursorVisible = false;

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author) ||
                string.IsNullOrWhiteSpace(isbn))
            {
                ShowMessage("Error: Title, Author, and ISBN are required fields!", false);
                return;
            }

            var book = new Book
            {
                Title = title.Trim(),
                Edition = string.IsNullOrWhiteSpace(edition) ? null : edition.Trim(),
                AuthorName = author.Trim(),
                PublisherName = string.IsNullOrWhiteSpace(publisher) ? null : publisher.Trim(),
                ISBN = isbn.Trim(),
                URL = string.IsNullOrWhiteSpace(url) ? null : url.Trim()
            };

            var result = await _bookService.AddBookAsync(book);
            ShowMessage(result.Message, result.Success);
        }
        catch (Exception ex)
        {
            Console.CursorVisible = false;
            ShowMessage($"Error: {ex.Message}", false);
        }
    }

    /// <summary>
    /// Lists all books.
    /// </summary>
    public async Task ListBooksAsync()
    {
        var books = await _bookService.GetAllBooksAsync();

        var bookData = books.Select(b => (b.BookId, b.Title, b.AuthorName, b.ISBN)).ToList();
        var leftContent = ConsoleUI.CreateBookTable(bookData);

        var instructions = new List<string>
        {
            "All books in database",
            "are displayed here.",
            "",
            "Press any key to return",
            "to the main menu."
        };

        var rightContent = ConsoleUI.CreateInfoRightPane("List Books", instructions);

        ConsoleUI.DrawFrame("BOOK MANAGEMENT SYSTEM - List Books", leftContent, rightContent,
            $"Total books: {books.Count} | Press any key to continue...");

        Console.ReadKey(true);
    }

    /// <summary>
    /// Searches for books by title or ISBN.
    /// </summary>
    public async Task SearchBooksAsync()
    {
        var instructions = new List<string>
        {
            "Enter search term to",
            "find books by title",
            "or ISBN.",
            "",
            "Press ESC to cancel."
        };

        var rightContent = ConsoleUI.CreateInfoRightPane("Search", instructions);
        var leftContent = new List<string>
        {
            "",
            "  ┌─ SEARCH BOOKS ─────────────────────────────────────────────────────────────────────────────────────────────────┐",
            ""
        };

        ConsoleUI.DrawFrame("BOOK MANAGEMENT SYSTEM - Search Books", leftContent, rightContent,
            "Enter search criteria");

        Console.SetCursorPosition(2, 5);
        Console.CursorVisible = true;
        Console.WriteLine();
        Console.Write("  Search (Title or ISBN): ");
        var searchTerm = Console.ReadLine() ?? "";
        Console.CursorVisible = false;

        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            ShowMessage("Search term cannot be empty.", false);
            return;
        }

        var books = await _bookService.SearchBooksAsync(searchTerm);

        var bookData = books.Select(b => (b.BookId, b.Title, b.AuthorName, b.ISBN)).ToList();
        leftContent = ConsoleUI.CreateBookTable(bookData);

        var resultInstructions = new List<string>
        {
            $"Found {books.Count} book(s)",
            "matching your search.",
            "",
            "Press any key to return",
            "to the main menu."
        };

        rightContent = ConsoleUI.CreateInfoRightPane("Results", resultInstructions);

        ConsoleUI.DrawFrame("BOOK MANAGEMENT SYSTEM - Search Results", leftContent, rightContent,
            $"Search: '{searchTerm}' | Found: {books.Count} | Press any key to continue...");

        Console.ReadKey(true);
    }

    /// <summary>
    /// Edits an existing book.
    /// </summary>
    public async Task EditBookAsync()
    {
        var instructions = new List<string>
        {
            "Enter Book ID or ISBN",
            "to edit.",
            "",
            "Press ENTER to keep",
            "current value.",
            "",
            "Press ESC to cancel."
        };

        var rightContent = ConsoleUI.CreateInfoRightPane("Edit Book", instructions);
        var leftContent = new List<string>
        {
            "",
            "  ┌─ EDIT BOOK ────────────────────────────────────────────────────────────────────────────────────────────────────┐",
            ""
        };

        ConsoleUI.DrawFrame("BOOK MANAGEMENT SYSTEM - Edit Book", leftContent, rightContent,
            "Enter book identifier");

        Console.SetCursorPosition(2, 5);
        Console.CursorVisible = true;
        Console.WriteLine();
        Console.Write("  Book ID or ISBN: ");
        var identifier = Console.ReadLine() ?? "";
        Console.CursorVisible = false;

        if (string.IsNullOrWhiteSpace(identifier))
        {
            ShowMessage("Book ID or ISBN cannot be empty.", false);
            return;
        }

        Book? book = null;

        if (int.TryParse(identifier, out int bookId))
        {
            book = await _bookService.GetBookByIdAsync(bookId);
        }
        else
        {
            book = await _bookService.GetBookByIsbnAsync(identifier);
        }

        if (book == null)
        {
            ShowMessage("Book not found.", false);
            return;
        }

        // Show current book details
        leftContent = ConsoleUI.CreateBookDetailsView(
            book.Title, book.Edition ?? "", book.AuthorName,
            book.PublisherName ?? "", book.ISBN, book.URL ?? "", book.BookId);

        rightContent = ConsoleUI.CreateInfoRightPane("Edit Book", instructions);
        ConsoleUI.DrawFrame("BOOK MANAGEMENT SYSTEM - Edit Book", leftContent, rightContent,
            "Current book details - Press any key to edit...");

        Console.ReadKey(true);

        // Edit form
        leftContent = new List<string>
        {
            "",
            "  ┌─ EDIT BOOK ────────────────────────────────────────────────────────────────────────────────────────────────────┐",
            "",
            "  Enter new values or press ENTER to keep current value:",
            ""
        };

        ConsoleUI.DrawFrame("BOOK MANAGEMENT SYSTEM - Edit Book", leftContent, rightContent,
            "Editing book information");

        Console.SetCursorPosition(2, 7);
        Console.CursorVisible = true;

        try
        {
            Console.WriteLine();
            Console.Write($"  Title [{book.Title}]: ");
            var title = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(title)) book.Title = title.Trim();

            Console.Write($"  Edition [{book.Edition}]: ");
            var edition = Console.ReadLine();
            if (edition != null) book.Edition = string.IsNullOrWhiteSpace(edition) ? null : edition.Trim();

            Console.Write($"  Author Name [{book.AuthorName}]: ");
            var author = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(author)) book.AuthorName = author.Trim();

            Console.Write($"  Publisher Name [{book.PublisherName}]: ");
            var publisher = Console.ReadLine();
            if (publisher != null) book.PublisherName = string.IsNullOrWhiteSpace(publisher) ? null : publisher.Trim();

            Console.Write($"  ISBN [{book.ISBN}]: ");
            var isbn = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(isbn)) book.ISBN = isbn.Trim();

            Console.Write($"  URL [{book.URL}]: ");
            var url = Console.ReadLine();
            if (url != null) book.URL = string.IsNullOrWhiteSpace(url) ? null : url.Trim();

            Console.CursorVisible = false;

            var result = await _bookService.UpdateBookAsync(book);
            ShowMessage(result.Message, result.Success);
        }
        catch (Exception ex)
        {
            Console.CursorVisible = false;
            ShowMessage($"Error: {ex.Message}", false);
        }
    }

    /// <summary>
    /// Deletes a book.
    /// </summary>
    public async Task DeleteBookAsync()
    {
        var instructions = new List<string>
        {
            "Enter Book ID or ISBN",
            "to delete.",
            "",
            "You will be asked to",
            "confirm before deletion.",
            "",
            "Press ESC to cancel."
        };

        var rightContent = ConsoleUI.CreateInfoRightPane("Delete Book", instructions);
        var leftContent = new List<string>
        {
            "",
            "  ┌─ DELETE BOOK ──────────────────────────────────────────────────────────────────────────────────────────────────┐",
            ""
        };

        ConsoleUI.DrawFrame("BOOK MANAGEMENT SYSTEM - Delete Book", leftContent, rightContent,
            "Enter book identifier");

        Console.SetCursorPosition(2, 5);
        Console.CursorVisible = true;
        Console.WriteLine();
        Console.Write("  Book ID or ISBN: ");
        var identifier = Console.ReadLine() ?? "";
        Console.CursorVisible = false;

        if (string.IsNullOrWhiteSpace(identifier))
        {
            ShowMessage("Book ID or ISBN cannot be empty.", false);
            return;
        }

        Book? book = null;

        if (int.TryParse(identifier, out int bookId))
        {
            book = await _bookService.GetBookByIdAsync(bookId);
        }
        else
        {
            book = await _bookService.GetBookByIsbnAsync(identifier);
        }

        if (book == null)
        {
            ShowMessage("Book not found.", false);
            return;
        }

        // Show book details and confirmation
        leftContent = ConsoleUI.CreateBookDetailsView(
            book.Title, book.Edition ?? "", book.AuthorName,
            book.PublisherName ?? "", book.ISBN, book.URL ?? "", book.BookId);

        leftContent.Add("");
        leftContent.Add($"  ┌─ CONFIRMATION ─────────────────────────────────────────────────────────────────────────────────────────────────┐");
        leftContent.Add("");
        leftContent.Add($"    Are you sure you want to delete '{book.Title}'?");
        leftContent.Add("");

        ConsoleUI.DrawFrame("BOOK MANAGEMENT SYSTEM - Delete Book", leftContent, rightContent,
            "Confirm deletion");

        Console.SetCursorPosition(2, leftContent.Count + 2);
        Console.CursorVisible = true;
        Console.Write("  (Y/N): ");
        var confirm = Console.ReadKey(true);
        Console.CursorVisible = false;

        if (confirm.Key == ConsoleKey.Y)
        {
            var result = await _bookService.DeleteBookAsync(book.BookId);
            ShowMessage(result.Message, result.Success);
        }
        else
        {
            ShowMessage("Deletion cancelled.", true);
        }
    }

    /// <summary>
    /// Shows a message to the user.
    /// </summary>
    private void ShowMessage(string message, bool success)
    {
        var leftContent = new List<string>();

        for (int i = 0; i < 8; i++)
            leftContent.Add("");

        var icon = success ? "✓" : "✗";
        var statusText = success ? "SUCCESS" : "ERROR";

        leftContent.Add($"  ┌─ {statusText} ──────────────────────────────────────────────────────────────────────────────────────────────────────┐");
        leftContent.Add("");
        leftContent.Add($"    {icon} {message}");
        leftContent.Add("");
        leftContent.Add("  └──────────────────────────────────────────────────────────────────────────────────────────────────────────────┘");

        var rightContent = new List<string>
        {
            "",
            "  Press any key to return",
            "  to the main menu."
        };

        ConsoleUI.DrawFrame("BOOK MANAGEMENT SYSTEM", leftContent, rightContent,
            "Press any key to continue...");

        Console.ReadKey(true);
    }
}
