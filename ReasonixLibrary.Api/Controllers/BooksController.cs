using BookApi.Interfaces;
using BookApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    // GET: api/books
    [HttpGet]
    public ActionResult<IEnumerable<Book>> GetAll()
    {
        return Ok(_bookService.GetAll());
    }

    // GET: api/books/1
    [HttpGet("{id:int}")]
    public ActionResult<Book> GetById(int id)
    {
        var book = _bookService.GetById(id);

        if (book is null)
            return NotFound();

        return Ok(book);
    }

    // POST: api/books
    [HttpPost]
    public ActionResult<Book> Create(Book book)
    {
        var createdBook = _bookService.Create(book);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdBook.Id },
            createdBook
        );
    }

    // PUT: api/books/1
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Book book)
    {
        var updated = _bookService.Update(id, book);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/books/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _bookService.Delete(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}