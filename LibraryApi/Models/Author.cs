using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models;

public class Author
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "Nome deve ter entre 3 e 120 caracteres")]
    public string Name { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email inválido")]
    [StringLength(200, ErrorMessage = "Email não pode ter mais de 200 caracteres")]
    public string? Email { get; set; }

    [DataType(DataType.Date)]
    public DateTime? BirthDate { get; set; }

    // Navigation property
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
