using DotnetApiDemo.Api.Data;
using DotnetApiDemo.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotnetApiDemo.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        //static private List<Book> books = new List<Book>
        //    {

        //        new Book
        //        {
        //            ID = 1,
        //            Title = "Introduction to Algorithms",
        //            Author = "Thomas H. Cormen",
        //            YearPublished = 2009
        //        },
        //        new Book
        //        {
        //            ID = 2,
        //            Title = "Clean Code",
        //            Author = "Robert C. Martin",
        //            YearPublished = 2008
        //        },
        //        new Book
        //        {
        //            ID = 3,
        //            Title = "Design Patterns",
        //            Author = "Erich Gamma",
        //            YearPublished = 1994
        //        },
        //        new Book
        //        {
        //            ID = 4,
        //            Title = "Artificial Intelligence: A Modern Approach",
        //            Author = "Stuart Russell",
        //            YearPublished = 2010
        //        },
        //        new Book
        //        {
        //            ID = 5,
        //            Title = "Database System Concepts",
        //            Author = "Abraham Silberschatz",
        //            YearPublished = 2011
        //        }
        //    };
        private readonly FirstApiContext _context;
        public BooksController(FirstApiContext context) 
        { 
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetBooks()
        {
            return Ok(await _context.Books.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetSpecificBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            return Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<Book>> PostBook(Book newbook)
        {
            if (newbook == null)
                return BadRequest();

            _context.Books.Add(newbook);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(PostBook), new { id = newbook.ID }, newbook);

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, Book updatedBook)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            book.ID = updatedBook.ID;
            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.YearPublished = updatedBook.YearPublished;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
