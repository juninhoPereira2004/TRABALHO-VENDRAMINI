using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryApi.Models;

public class Book
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Título é obrigatório")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Título deve ter entre 3 e 200 caracteres")]
    public string Title { get; set; } = string.Empty;

    [StringLength(32, ErrorMessage = "ISBN não pode ter mais de 32 caracteres")]
    public string? Isbn { get; set; }

    [DataType(DataType.Date)]
    public DateTime? PublishedOn { get; set; }

    // Foreign Key
    [Required(ErrorMessage = "ID do autor é obrigatório")]
    [ForeignKey("Author")]
    public int AuthorId { get; set; }

    // Navigation property
    public Author? Author { get; set; }
}
