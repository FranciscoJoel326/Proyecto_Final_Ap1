using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiEstanteRD.Models;

public class Libro
{
    [Key]
    public int LibroId { get; set; }

    [Required(ErrorMessage = "El título es requerido")]
    [StringLength(150, ErrorMessage = "Máximo 150 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El ISBN es requerido")]
    public string ISBN { get; set; } = string.Empty;

    [Required(ErrorMessage = "El autor es requerido")]
    public string Autor { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
    public decimal PrecioVenta { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "La existencia no puede ser negativa")]
    public int Existencia { get; set; }

    public string PortadaUrl { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría")]
    public int CategoriaId { get; set; }

    [ForeignKey("CategoriaId")]
    public Categoria? Categoria { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una editora")]
    public int EditoraId { get; set; }

    [ForeignKey("EditoraId")]
    public Editora? Editora { get; set; }
}
