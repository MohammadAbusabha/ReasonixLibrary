using BookApi.Models;

namespace BookApi.Data;

public static class BookData
{
    public static List<Book> Books => new()
    {
        new Book
        {
            Id = 1,
            Title = "Clean Code",
            Author = "Robert C. Martin",
            Year = 2008
        },

        new Book
        {
            Id = 2,
            Title = "The Pragmatic Programmer",
            Author = "Andrew Hunt",
            Year = 1999
        },

        new Book
        {
            Id = 3,
            Title = "Code Complete",
            Author = "Steve McConnell",
            Year = 1993
        },

        new Book
        {
            Id = 4,
            Title = "Refactoring",
            Author = "Martin Fowler",
            Year = 1999
        }
    };
}