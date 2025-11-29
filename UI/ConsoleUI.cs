using System.Runtime.InteropServices;
using System.Text;

namespace BookManagementSystem.UI;

/// <summary>
/// Provides console UI rendering with a two-pane BIOS-style layout.
/// </summary>
public static class ConsoleUI
{
    private const int WindowWidth = 170;
    private const int WindowHeight = 48;
    private const int LeftPaneWidth = 120;
    private const int RightPaneWidth = WindowWidth - LeftPaneWidth - 3; // 3 for borders

    /// <summary>
    /// Initializes the console window.
    /// </summary>
    public static void Initialize()
    {
        try
        {
            Console.SetWindowSize(WindowWidth, WindowHeight);

            // SetBufferSize is only supported on Windows
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Console.SetBufferSize(WindowWidth, WindowHeight);
            }
        }
        catch
        {
            // If we can't set the exact size, continue anyway
        }
        Console.CursorVisible = false;
        Console.Clear();
    }

    /// <summary>
    /// Draws the main frame with two panes.
    /// </summary>
    /// <param name="title">The title to display at the top.</param>
    /// <param name="leftContent">Content for the left pane.</param>
    /// <param name="rightContent">Content for the right pane.</param>
    /// <param name="bottomMessage">Message to display at the bottom.</param>
    public static void DrawFrame(string title, List<string> leftContent, List<string> rightContent, string bottomMessage = "")
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkBlue;

        // Draw title bar
        DrawTitleBar(title);

        // Draw horizontal line below title
        Console.SetCursorPosition(0, 1);
        Console.Write("├" + new string('─', LeftPaneWidth) + "┬" + new string('─', RightPaneWidth) + "┤");

        // Draw content area
        for (int i = 0; i < WindowHeight - 4; i++)
        {
            Console.SetCursorPosition(0, i + 2);

            // Left pane content
            string leftLine = i < leftContent.Count ? leftContent[i] : "";
            leftLine = TruncateOrPad(leftLine, LeftPaneWidth);

            // Right pane content
            string rightLine = i < rightContent.Count ? rightContent[i] : "";
            rightLine = TruncateOrPad(rightLine, RightPaneWidth);

            Console.Write("│" + leftLine + "│" + rightLine + "│");
        }

        // Draw bottom border
        Console.SetCursorPosition(0, WindowHeight - 2);
        Console.Write("└" + new string('─', LeftPaneWidth) + "┴" + new string('─', RightPaneWidth) + "┘");

        // Draw bottom message bar
        DrawBottomBar(bottomMessage);
    }

    /// <summary>
    /// Draws the title bar.
    /// </summary>
    private static void DrawTitleBar(string title)
    {
        Console.SetCursorPosition(0, 0);
        Console.BackgroundColor = ConsoleColor.Cyan;
        Console.ForegroundColor = ConsoleColor.Black;

        string paddedTitle = " " + title;
        paddedTitle = paddedTitle.PadRight(WindowWidth);
        Console.Write(paddedTitle);

        Console.BackgroundColor = ConsoleColor.DarkBlue;
        Console.ForegroundColor = ConsoleColor.White;
    }

    /// <summary>
    /// Draws the bottom message bar.
    /// </summary>
    private static void DrawBottomBar(string message)
    {
        Console.SetCursorPosition(0, WindowHeight - 1);
        Console.BackgroundColor = ConsoleColor.Cyan;
        Console.ForegroundColor = ConsoleColor.Black;

        string paddedMessage = " " + message;
        paddedMessage = paddedMessage.PadRight(WindowWidth);
        Console.Write(paddedMessage);

        Console.BackgroundColor = ConsoleColor.DarkBlue;
        Console.ForegroundColor = ConsoleColor.White;
    }

    /// <summary>
    /// Truncates or pads a string to fit the specified width.
    /// </summary>
    private static string TruncateOrPad(string text, int width)
    {
        if (text.Length > width)
            return text.Substring(0, width);
        return text.PadRight(width);
    }

    /// <summary>
    /// Creates the main menu content for the right pane.
    /// </summary>
    /// <param name="selectedIndex">The currently selected menu item index.</param>
    public static List<string> CreateMainMenuRightPane(int selectedIndex)
    {
        var content = new List<string>
        {
            "",
            "  ┌─ MAIN MENU ─────────────┐",
            ""
        };

        var menuItems = new[]
        {
            "Add Book",
            "List All Books",
            "Search Books",
            "Edit Book",
            "Delete Book",
            "Exit"
        };

        for (int i = 0; i < menuItems.Length; i++)
        {
            if (i == selectedIndex)
            {
                content.Add($"  ► {menuItems[i]}");
            }
            else
            {
                content.Add($"    {menuItems[i]}");
            }
        }

        content.Add("");
        content.Add("  └─────────────────────────┘");
        content.Add("");
        content.Add("  Navigation:");
        content.Add("  ─────────────────────────");
        content.Add("  ↑/↓   Select Item");
        content.Add("  Enter Confirm");
        content.Add("  ESC   Exit/Cancel");

        return content;
    }

    /// <summary>
    /// Creates informational content for the right pane.
    /// </summary>
    public static List<string> CreateInfoRightPane(string operation, List<string> instructions)
    {
        var content = new List<string>
        {
            "",
            $"  ┌─ {operation.ToUpper()} ─────────────────┐",
            ""
        };

        foreach (var instruction in instructions)
        {
            content.Add($"  {instruction}");
        }

        content.Add("");
        content.Add("  └─────────────────────────┘");

        return content;
    }

    /// <summary>
    /// Creates centered welcome message for left pane.
    /// </summary>
    public static List<string> CreateWelcomeLeftPane()
    {
        var content = new List<string>();

        // Add some spacing
        for (int i = 0; i < 8; i++)
            content.Add("");

        content.Add(CenterText("╔═══════════════════════════════════════════════════════════════╗"));
        content.Add(CenterText("║                                                               ║"));
        content.Add(CenterText("║              BOOK MANAGEMENT SYSTEM v1.0                      ║"));
        content.Add(CenterText("║                                                               ║"));
        content.Add(CenterText("║          Manage your book collection efficiently              ║"));
        content.Add(CenterText("║                                                               ║"));
        content.Add(CenterText("╚═══════════════════════════════════════════════════════════════╝"));

        return content;
    }

    /// <summary>
    /// Centers text within the left pane width.
    /// </summary>
    private static string CenterText(string text)
    {
        if (text.Length >= LeftPaneWidth)
            return text.Substring(0, LeftPaneWidth);

        int padding = (LeftPaneWidth - text.Length) / 2;
        return new string(' ', padding) + text;
    }

    /// <summary>
    /// Reads a line of input from the user with cursor visible.
    /// </summary>
    public static string ReadInput(string prompt)
    {
        Console.CursorVisible = true;
        Console.Write(prompt);
        var input = Console.ReadLine() ?? "";
        Console.CursorVisible = false;
        return input;
    }

    /// <summary>
    /// Displays a message and waits for user to press a key.
    /// </summary>
    public static void ShowMessageAndWait(string message)
    {
        Console.CursorVisible = false;
        Console.WriteLine();
        Console.WriteLine(message);
        Console.WriteLine();
        Console.Write("Press any key to continue...");
        Console.ReadKey(true);
    }

    /// <summary>
    /// Displays a confirmation prompt and returns the user's choice.
    /// </summary>
    public static bool GetConfirmation(string message)
    {
        Console.CursorVisible = true;
        Console.Write($"{message} (Y/N): ");
        var key = Console.ReadKey(true);
        Console.CursorVisible = false;
        return key.Key == ConsoleKey.Y;
    }

    /// <summary>
    /// Creates a formatted table of books for the left pane.
    /// </summary>
    public static List<string> CreateBookTable(List<(int Id, string Title, string Author, string ISBN)> books, int startIndex = 0, int pageSize = 20)
    {
        var content = new List<string>
        {
            "",
            "  ┌─ BOOKS LIST ─────────────────────────────────────────────────────────────────────────────────────────────────┐",
            ""
        };

        if (books.Count == 0)
        {
            content.Add("    No books found in the database.");
            content.Add("");
            content.Add("  └──────────────────────────────────────────────────────────────────────────────────────────────────────────────┘");
            return content;
        }

        // Table header
        content.Add($"    {"ID",-8} {"Title",-45} {"Author",-30} {"ISBN",-20}");
        content.Add("    " + new string('─', 110));

        // Table rows
        var pagedBooks = books.Skip(startIndex).Take(pageSize);
        foreach (var book in pagedBooks)
        {
            var title = book.Title.Length > 43 ? book.Title.Substring(0, 43) + ".." : book.Title;
            var author = book.Author.Length > 28 ? book.Author.Substring(0, 28) + ".." : book.Author;
            var isbn = book.ISBN.Length > 18 ? book.ISBN.Substring(0, 18) + ".." : book.ISBN;

            content.Add($"    {book.Id,-8} {title,-45} {author,-30} {isbn,-20}");
        }

        content.Add("");
        content.Add($"    Showing {startIndex + 1}-{Math.Min(startIndex + pageSize, books.Count)} of {books.Count} books");
        content.Add("");
        content.Add("  └──────────────────────────────────────────────────────────────────────────────────────────────────────────────┘");

        return content;
    }

    /// <summary>
    /// Creates book details view for the left pane.
    /// </summary>
    public static List<string> CreateBookDetailsView(string title, string edition, string author,
        string publisher, string isbn, string url, int bookId)
    {
        var content = new List<string>
        {
            "",
            "  ┌─ BOOK DETAILS ─────────────────────────────────────────────────────────────────────────────────────────────────┐",
            "",
            $"    Book ID:       {bookId}",
            $"    Title:         {title}",
            $"    Edition:       {edition ?? "N/A"}",
            $"    Author:        {author}",
            $"    Publisher:     {publisher ?? "N/A"}",
            $"    ISBN:          {isbn}",
            $"    URL:           {url ?? "N/A"}",
            "",
            "  └──────────────────────────────────────────────────────────────────────────────────────────────────────────────┘"
        };

        return content;
    }
}
