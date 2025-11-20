using System.ComponentModel.DataAnnotations;

namespace LibraryApi.DTOs;

public class UpdateBookDto
{
    [Required(ErrorMessage = "ID é obrigatório")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Título é obrigatório")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Título deve ter entre 3 e 200 caracteres")]
    public string Title { get; set; } = string.Empty;

    [StringLength(32, ErrorMessage = "ISBN não pode ter mais de 32 caracteres")]
    [RegularExpression(@"^\d{10}(\d{3})?$|^97[89]\d{10}$", ErrorMessage = "ISBN inválido")]
    public string? Isbn { get; set; }

    [DataType(DataType.Date)]
    public DateTime? PublishedOn { get; set; }

    [Required(ErrorMessage = "ID do autor é obrigatório")]
    [Range(1, int.MaxValue, ErrorMessage = "ID do autor deve ser válido")]
    public int AuthorId { get; set; }
}
