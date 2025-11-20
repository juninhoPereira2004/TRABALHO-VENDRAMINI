using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Services;

public interface IBookService
{
    Task<List<BookResponseDto>> GetAllBooksAsync();
    Task<BookResponseDto?> GetBookByIdAsync(int id);
    Task<BookResponseDto> CreateBookAsync(CreateBookDto dto);
    Task<bool> UpdateBookAsync(int id, UpdateBookDto dto);
    Task<bool> DeleteBookAsync(int id);
}

public class BookService : IBookService
{
    private readonly LibraryContext _context;

    public BookService(LibraryContext context)
    {
        _context = context;
    }

    public async Task<List<BookResponseDto>> GetAllBooksAsync()
    {
        var books = await _context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .ToListAsync();

        return books.Select(MapToResponseDto).ToList();
    }

    public async Task<BookResponseDto?> GetBookByIdAsync(int id)
    {
        var book = await _context.Books
            .Include(b => b.Author)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        return book is null ? null : MapToResponseDto(book);
    }

    public async Task<BookResponseDto> CreateBookAsync(CreateBookDto dto)
    {
        // Validate author exists
        var authorExists = await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId);
        if (!authorExists)
        {
            throw new ArgumentException("Autor informado não existe.", nameof(dto.AuthorId));
        }

        var book = new Book
        {
            Title = dto.Title,
            Isbn = dto.Isbn,
            PublishedOn = dto.PublishedOn,
            AuthorId = dto.AuthorId
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        // Reload to get author info
        await _context.Entry(book).Reference(b => b.Author).LoadAsync();

        return MapToResponseDto(book);
    }

    public async Task<bool> UpdateBookAsync(int id, UpdateBookDto dto)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null) return false;

        // Validate author exists if it changed
        if (book.AuthorId != dto.AuthorId)
        {
            var authorExists = await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId);
            if (!authorExists)
            {
                throw new ArgumentException("Autor informado não existe.", nameof(dto.AuthorId));
            }
        }

        book.Title = dto.Title;
        book.Isbn = dto.Isbn;
        book.PublishedOn = dto.PublishedOn;
        book.AuthorId = dto.AuthorId;

        _context.Books.Update(book);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is null) return false;

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }

    private BookResponseDto MapToResponseDto(Book book)
    {
        return new BookResponseDto
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            PublishedOn = book.PublishedOn,
            AuthorId = book.AuthorId,
            Author = book.Author is not null ? new AuthorBasicDto
            {
                Id = book.Author.Id,
                Name = book.Author.Name
            } : null
        };
    }
}
