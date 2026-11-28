using System.ComponentModel.DataAnnotations;

namespace MiEstanteRD.Models;

public class Editora
{
    [Key]
    public int EditoraId { get; set; }

    [Required(ErrorMessage = "El nombre de la editora es requerido")]
    [StringLength(80, ErrorMessage = "Máximo 80 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [RegularExpression(@"^[0-9\-\+\s\(\)]*$", ErrorMessage = "Teléfono inválido")]
    public string Telefono { get; set; } = string.Empty;

    [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
    public string Pais { get; set; } = string.Empty;
}
