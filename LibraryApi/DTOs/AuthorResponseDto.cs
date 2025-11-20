namespace LibraryApi.DTOs;

public class AuthorResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public DateTime? BirthDate { get; set; }
    public List<BookResponseDto> Books { get; set; } = new();
}
