using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Services;

public interface IAuthorService
{
    Task<List<AuthorResponseDto>> GetAllAuthorsAsync();
    Task<AuthorResponseDto?> GetAuthorByIdAsync(int id);
    Task<AuthorResponseDto> CreateAuthorAsync(CreateAuthorDto dto);
    Task<bool> UpdateAuthorAsync(int id, UpdateAuthorDto dto);
    Task<bool> DeleteAuthorAsync(int id);
}

public class AuthorService : IAuthorService
{
    private readonly LibraryContext _context;

    public AuthorService(LibraryContext context)
    {
        _context = context;
    }

    public async Task<List<AuthorResponseDto>> GetAllAuthorsAsync()
    {
        var authors = await _context.Authors
            .AsNoTracking()
            .Include(a => a.Books)
            .ToListAsync();

        return authors.Select(MapToResponseDto).ToList();
    }

    public async Task<AuthorResponseDto?> GetAuthorByIdAsync(int id)
    {
        var author = await _context.Authors
            .Include(a => a.Books)
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        return author is null ? null : MapToResponseDto(author);
    }

    public async Task<AuthorResponseDto> CreateAuthorAsync(CreateAuthorDto dto)
    {
        var author = new Author
        {
            Name = dto.Name,
            Email = dto.Email,
            BirthDate = dto.BirthDate
        };

        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        return MapToResponseDto(author);
    }

    public async Task<bool> UpdateAuthorAsync(int id, UpdateAuthorDto dto)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author is null) return false;

        author.Name = dto.Name;
        author.Email = dto.Email;
        author.BirthDate = dto.BirthDate;

        _context.Authors.Update(author);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAuthorAsync(int id)
    {
        var author = await _context.Authors
            .Include(a => a.Books)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (author is null) return false;

        if (author.Books.Any())
        {
            throw new InvalidOperationException("Não é possível excluir um autor que possui livros cadastrados.");
        }

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
        return true;
    }

    private AuthorResponseDto MapToResponseDto(Author author)
    {
        return new AuthorResponseDto
        {
            Id = author.Id,
            Name = author.Name,
            Email = author.Email,
            BirthDate = author.BirthDate,
            Books = author.Books.Select(b => new BookResponseDto
            {
                Id = b.Id,
                Title = b.Title,
                Isbn = b.Isbn,
                PublishedOn = b.PublishedOn,
                AuthorId = b.AuthorId
            }).ToList()
        };
    }
}
