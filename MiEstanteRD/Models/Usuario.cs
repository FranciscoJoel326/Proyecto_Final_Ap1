using System.ComponentModel.DataAnnotations;

namespace MiEstanteRD.Models;

public class Usuario
{
    [Key]
    public int UsuarioId { get; set; }

    [Required(ErrorMessage = "El nombre es requerido")]
    [StringLength(80, ErrorMessage = "Máximo 80 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es requerido")]
    [EmailAddress(ErrorMessage = "Correo inválido")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La clave es requerida")]
    public string Clave { get; set; } = string.Empty;

    [RegularExpression(@"^[0-9\-\+\s\(\)]*$", ErrorMessage = "Teléfono inválido")]
    public string Telefono { get; set; } = string.Empty;

    public string Direccion { get; set; } = string.Empty;

    [Required]
    public string Rol { get; set; } = "Cliente";

    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}
