using System.ComponentModel.DataAnnotations;

namespace BookManagementSystem.Models;

/// <summary>
/// Represents a book entity in the book management system.
/// </summary>
public class Book
{
    /// <summary>
    /// Gets or sets the unique identifier for the book.
    /// </summary>
    public int BookId { get; set; }

    /// <summary>
    /// Gets or sets the title of the book.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the edition of the book.
    /// </summary>
    [MaxLength(50)]
    public string? Edition { get; set; }

    /// <summary>
    /// Gets or sets the author name of the book.
    /// </summary>
    [Required]
    [MaxLength(150)]
    public string AuthorName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the publisher name of the book.
    /// </summary>
    [MaxLength(150)]
    public string? PublisherName { get; set; }

    /// <summary>
    /// Gets or sets the ISBN of the book. Must be unique.
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string ISBN { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the URL associated with the book.
    /// </summary>
    [MaxLength(500)]
    public string? URL { get; set; }
}
