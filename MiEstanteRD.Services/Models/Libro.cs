using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiEstanteRD.Models;

public class Libro
{
    [Key]
    public int LibroId { get; set; }

    [Required(ErrorMessage = "El título es requerido")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Debe tener entre 2 y 150 caracteres")]
    [RegularExpression(@"^(?=.*\p{L})[\p{L}\p{N}\s\.,:;\-'&()#/!¿?¡]+$", ErrorMessage = "El título debe contener letras y no puede ser solo números")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El ISBN es requerido")]
    [RegularExpression(@"^[0-9\-]{10,17}$", ErrorMessage = "ISBN inválido (solo números y guiones, 10 a 13 dígitos)")]
    public string ISBN { get; set; } = string.Empty;

    [Required(ErrorMessage = "El autor es requerido")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 100 caracteres")]
    [RegularExpression(@"^[\p{L}\s\.\-']+$", ErrorMessage = "El autor solo puede contener letras y espacios")]
    public string Autor { get; set; } = string.Empty;

    [Range(0.01, 1000000, ErrorMessage = "El precio debe estar entre 0.01 y 1,000,000")]
    public decimal PrecioVenta { get; set; }

    [Range(0, 100000, ErrorMessage = "La existencia debe estar entre 0 y 100,000")]
    public int Existencia { get; set; }

    [StringLength(300, ErrorMessage = "Máximo 300 caracteres")]
    public string PortadaUrl { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessage = "Máximo 1000 caracteres")]
    public string Sinopsis { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría")]
    public int CategoriaId { get; set; }

    [ForeignKey("CategoriaId")]
    public Categoria? Categoria { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una editora")]
    public int EditoraId { get; set; }

    [ForeignKey("EditoraId")]
    public Editora? Editora { get; set; }
}