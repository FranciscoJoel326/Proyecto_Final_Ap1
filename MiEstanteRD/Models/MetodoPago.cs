using System.ComponentModel.DataAnnotations;

namespace MiEstanteRD.Models;

public class MetodoPago
{
    [Key]
    public int MetodoPagoId { get; set; }

    [Required(ErrorMessage = "El nombre del método de pago es requerido")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(150, ErrorMessage = "Máximo 150 caracteres")]
    public string Descripcion { get; set; } = string.Empty;
}
