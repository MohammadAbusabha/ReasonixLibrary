using System.ComponentModel.DataAnnotations;

namespace BookApi.Models;

public class Book
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(60, MinimumLength = 2)]
    public string Author { get; set; } = string.Empty;

    [Range(1900, 2026)]
    public int Year { get; set; }
}