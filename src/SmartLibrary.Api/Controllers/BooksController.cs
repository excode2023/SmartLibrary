using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartLibrary.Api.Models;

namespace SmartLibrary.Api.Controllers
{
    [Route("api/books")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<Book>> GetBooks()
        {
            var books = new List<Book>
           {
            new Book
            {
                Id = 1,
                Title = "C# desde cero"
            }
           };
           return Ok(books); 

        }
    }
}
