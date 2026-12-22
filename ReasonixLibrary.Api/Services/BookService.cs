using BookApi.Interfaces;
using BookApi.Models;
using BookApi.Data;

namespace BookApi.Services;

public class BookService : IBookService
{
    private readonly List<Book> _books = BookData.Books;

    private int _nextId = 5;

    public IEnumerable<Book> GetAll()
    {
        return _books;
    }

    public Book? GetById(int id)
    {
        return _books.FirstOrDefault(b => b.Id == id);
    }

    public Book Create(Book book)
    {
        book.Id = _nextId++;
        _books.Add(book);

        return book;
    }

    public bool Update(int id, Book book)
    {
        var existingBook = GetById(id);

        if (existingBook is null)
            return false;

        existingBook.Title = book.Title;
        existingBook.Author = book.Author;
        existingBook.Year = book.Year;

        return true;
    }

    public bool Delete(int id)
    {
        var book = GetById(id);

        if (book is null)
            return false;

        _books.Remove(book);

        return true;
    }
}