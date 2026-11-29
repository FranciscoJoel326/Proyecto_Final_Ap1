using System.ComponentModel.DataAnnotations;

namespace MiEstanteRD.Models;

public class MetodoPago
{
    [Key]
    public int MetodoPagoId { get; set; }

    [Required(ErrorMessage = "El nombre del método de pago es requerido")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 60 caracteres")]
    [RegularExpression(@"^(?=.*\p{L})[\p{L}\p{N}\s\.,:;\-'&()#/!¿?¡]+$", ErrorMessage = "El nombre debe contener letras y no puede ser solo números")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(150, ErrorMessage = "Máximo 150 caracteres")]
    [RegularExpression(@"^$|^(?=.*\p{L})[\p{L}\p{N}\s\.,:;\-'&()#/!¿?¡]+$", ErrorMessage = "La descripción no puede ser solo números o símbolos")]
    public string Descripcion { get; set; } = string.Empty;
}