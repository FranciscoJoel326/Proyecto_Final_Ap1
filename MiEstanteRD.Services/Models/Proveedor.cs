using System.ComponentModel.DataAnnotations;

namespace MiEstanteRD.Models;

public class Proveedor
{
    [Key]
    public int ProveedorId { get; set; }

    [Required(ErrorMessage = "El nombre del proveedor es requerido")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Debe tener entre 2 y 80 caracteres")]
    [RegularExpression(@"^(?=.*\p{L})[\p{L}\p{N}\s\.,:;\-'&()#/!¿?¡]+$", ErrorMessage = "El nombre debe contener letras y no puede ser solo números")]
    public string Nombre { get; set; } = string.Empty;

    [RegularExpression(@"^$|^[0-9\-\+\s\(\)]{7,20}$", ErrorMessage = "Teléfono inválido (7 a 20 dígitos)")]
    public string Telefono { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
    [RegularExpression(@"^$|^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", ErrorMessage = "Correo inválido")]
    public string Correo { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Máximo 200 caracteres")]
    [RegularExpression(@"^$|^(?=.*\p{L})[\p{L}\p{N}\s\.,:;\-'&()#/!¿?¡]+$", ErrorMessage = "La dirección no puede ser solo números o símbolos")]
    public string Direccion { get; set; } = string.Empty;
}