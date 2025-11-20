using LibraryApi.DTOs;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    /// <summary>
    /// Obtém lista de todos os autores com seus livros
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorResponseDto>>> GetAuthors()
    {
        var authors = await _authorService.GetAllAuthorsAsync();
        return Ok(authors);
    }

    /// <summary>
    /// Obtém um autor específico pelo ID
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorResponseDto>> GetAuthor(int id)
    {
        var author = await _authorService.GetAuthorByIdAsync(id);
        if (author is null) return NotFound(new { message = "Autor não encontrado." });
        return Ok(author);
    }

    /// <summary>
    /// Cria um novo autor
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AuthorResponseDto>> CreateAuthor([FromBody] CreateAuthorDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var author = await _authorService.CreateAuthorAsync(dto);
        return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, author);
    }

    /// <summary>
    /// Atualiza um autor existente
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAuthor(int id, [FromBody] UpdateAuthorDto dto)
    {
        if (id != dto.Id) return BadRequest(new { message = "ID do corpo difere do ID da rota." });
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var success = await _authorService.UpdateAuthorAsync(id, dto);
        if (!success) return NotFound(new { message = "Autor não encontrado." });

        return NoContent();
    }

    /// <summary>
    /// Exclui um autor (apenas se não possui livros)
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAuthor(int id)
    {
        try
        {
            var success = await _authorService.DeleteAuthorAsync(id);
            if (!success) return NotFound(new { message = "Autor não encontrado." });
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
