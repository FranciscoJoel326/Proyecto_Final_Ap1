using System.ComponentModel.DataAnnotations;

namespace MiEstanteRD.Models;

public class Editora
{
    [Key]
    public int EditoraId { get; set; }

    [Required(ErrorMessage = "El nombre de la editora es requerido")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Debe tener entre 2 y 80 caracteres")]
    [RegularExpression(@"^(?=.*\p{L})[\p{L}\p{N}\s\.,:;\-'&()#/!¿?¡]+$", ErrorMessage = "El nombre debe contener letras y no puede ser solo números")]
    public string Nombre { get; set; } = string.Empty;

    [RegularExpression(@"^$|^[0-9\-\+\s\(\)]{7,20}$", ErrorMessage = "Teléfono inválido (7 a 20 dígitos)")]
    public string Telefono { get; set; } = string.Empty;

    [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
    [RegularExpression(@"^$|^[\p{L}\s\.\-']+$", ErrorMessage = "El país solo puede contener letras")]
    public string Pais { get; set; } = string.Empty;
}