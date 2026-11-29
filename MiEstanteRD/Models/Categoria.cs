using System.ComponentModel.DataAnnotations;

namespace MiEstanteRD.Models;

public class Categoria
{
    [Key]
    public int CategoriaId { get; set; }

    [Required(ErrorMessage = "El nombre de la categoría es requerido")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Debe tener entre 2 y 60 caracteres")]
    [RegularExpression(@"^(?=.*\p{L})[\p{L}\p{N}\s\.,:;\-'&()#/!¿?¡]+$", ErrorMessage = "El nombre debe contener letras y no puede ser solo números")]
    public string Nombre { get; set; } = string.Empty;
}