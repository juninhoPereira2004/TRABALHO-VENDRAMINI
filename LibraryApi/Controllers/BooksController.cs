using LibraryApi.DTOs;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    /// <summary>
    /// Obtém lista de todos os livros com seus autores
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookResponseDto>>> GetBooks()
    {
        var books = await _bookService.GetAllBooksAsync();
        return Ok(books);
    }

    /// <summary>
    /// Obtém um livro específico pelo ID
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookResponseDto>> GetBook(int id)
    {
        var book = await _bookService.GetBookByIdAsync(id);
        if (book is null) return NotFound(new { message = "Livro não encontrado." });
        return Ok(book);
    }

    /// <summary>
    /// Cria um novo livro
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<BookResponseDto>> CreateBook([FromBody] CreateBookDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        try
        {
            var book = await _bookService.CreateBookAsync(dto);
            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Atualiza um livro existente
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBook(int id, [FromBody] UpdateBookDto dto)
    {
        if (id != dto.Id) return BadRequest(new { message = "ID do corpo difere do ID da rota." });
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        try
        {
            var success = await _bookService.UpdateBookAsync(id, dto);
            if (!success) return NotFound(new { message = "Livro não encontrado." });
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Exclui um livro
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var success = await _bookService.DeleteBookAsync(id);
        if (!success) return NotFound(new { message = "Livro não encontrado." });
        return NoContent();
    }
}
