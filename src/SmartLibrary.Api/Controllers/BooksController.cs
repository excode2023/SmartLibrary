using Microsoft.EntityFrameworkCore;
using SmartLibrary.Api.Data;
using Microsoft.AspNetCore.Mvc;
using SmartLibrary.Api.Models;

namespace SmartLibrary.Api.Controllers;

[Route("api/books")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly SmartLibraryDbContext _context;
    public BooksController(SmartLibraryDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public ActionResult<List<Book>> GetBooks()
    {
        var books = _context.Books.AsNoTracking().OrderBy(book => book.Id).ToList();
        return Ok(books);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Book>> GetBookById(int id)
    {
        var book = await _context.Books.AsNoTracking().FirstOrDefaultAsync(book => book.Id == id);

        if (book is null)
        {
            return NotFound();
        }
        return Ok(book);
    }
}
