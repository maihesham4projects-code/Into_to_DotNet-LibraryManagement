using LibraryManagement.API.DTOs;
using LibraryManagement.API.Services;
using LibraryManagement.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly BookService _bookService;

        public BooksController()
        {
            _bookService = new BookService();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_bookService.GetAllBooks());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var book = _bookService.GetBook(id);

            if (book == null)
                return NotFound();

            return Ok(book);
        }
        [HttpPost]
        public IActionResult AddBook(CreateBookDTO dto)
        {
            try
            {
                _bookService.AddBook(dto);

                return Ok("Book added successfully.");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An unexpected error occurred.{ex.Message}");
            }
        }
        [HttpPut("borrow/{bookId}/membership/{memberId}")]

        public IActionResult BorrowBook(int bookId, int memberId)
        {
            try
            {
                _bookService.BorrowBook(bookId,memberId);

                return Ok("Book borrowed successfully.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An unexpected error occurred.{ex.Message}");
            }
        }
    }
}
