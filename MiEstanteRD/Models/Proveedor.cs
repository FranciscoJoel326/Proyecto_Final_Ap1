using System.ComponentModel.DataAnnotations;

namespace MiEstanteRD.Models;

public class Proveedor
{
    [Key]
    public int ProveedorId { get; set; }

    [Required(ErrorMessage = "El nombre del proveedor es requerido")]
    [StringLength(80, ErrorMessage = "Máximo 80 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [RegularExpression(@"^[0-9\-\+\s\(\)]*$", ErrorMessage = "Teléfono inválido")]
    public string Telefono { get; set; } = string.Empty;

    [RegularExpression(@"^$|^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Correo inválido")]
    public string Correo { get; set; } = string.Empty;

    public string Direccion { get; set; } = string.Empty;
}
