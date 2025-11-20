namespace LibraryApi.DTOs;

public class BookResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Isbn { get; set; }
    public DateTime? PublishedOn { get; set; }
    public int AuthorId { get; set; }
    public AuthorBasicDto? Author { get; set; }
}

public class AuthorBasicDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
