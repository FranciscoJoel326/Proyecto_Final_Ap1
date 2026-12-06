using System.ComponentModel.DataAnnotations;

namespace MiEstanteRD.Models;

public class Usuario
{
    [Key]
    public int UsuarioId { get; set; }

    [Required(ErrorMessage = "El nombre es requerido")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 80 caracteres")]
    [RegularExpression(@"^[\p{L}\s\.\-']+$", ErrorMessage = "El nombre solo puede contener letras y espacios")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es requerido")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", ErrorMessage = "Correo inválido")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La clave es requerida")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "La clave debe tener entre 3 y 50 caracteres")]
    public string Clave { get; set; } = string.Empty;

    [RegularExpression(@"^$|^(809|829|849)[-\s]?\d{3}[-\s]?\d{4}$", ErrorMessage = "Teléfono inválido (ej: 809-555-0000)")]
    public string Telefono { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "Máximo 200 caracteres")]
    [RegularExpression(@"^$|^(?=.*\p{L})[\p{L}\p{N}\s\.,:;\-'&()#/!¿?¡]+$", ErrorMessage = "La dirección no puede ser solo números o símbolos")]
    public string Direccion { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(Admin|Cliente)$", ErrorMessage = "Rol inválido")]
    public string Rol { get; set; } = "Cliente";

    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}