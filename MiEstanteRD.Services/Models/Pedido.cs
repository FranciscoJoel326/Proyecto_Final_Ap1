using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiEstanteRD.Models;

public class Pedido : IValidatableObject
{
    [Key]
    public int PedidoId { get; set; }

    public DateTime Fecha { get; set; } = DateTime.Now;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente")]
    public int UsuarioId { get; set; }

    [ForeignKey("UsuarioId")]
    public Usuario? Usuario { get; set; }

    [Required(ErrorMessage = "El estado es requerido")]
    [StringLength(30, ErrorMessage = "Máximo 30 caracteres")]
    public string Estado { get; set; } = "Pendiente";

    [StringLength(200, ErrorMessage = "Máximo 200 caracteres")]
    [RegularExpression(@"^$|^(?=.*\p{L})[\p{L}\p{N}\s\.,:;\-'&()#/!¿?¡]+$", ErrorMessage = "La dirección no puede ser solo números o símbolos")]
    public string DireccionEntrega { get; set; } = string.Empty;

    [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
    public string MetodoPago { get; set; } = "Efectivo";

    [Range(0, 100000000, ErrorMessage = "Total inválido")]
    public decimal Total { get; set; }

    [ForeignKey("PedidoId")]
    public ICollection<PedidoDetalle> Detalles { get; set; } = new List<PedidoDetalle>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Fecha.Date > DateTime.Today)
            yield return new ValidationResult("La fecha no puede ser futura", new[] { nameof(Fecha) });
        else if (Fecha.Year < 2000)
            yield return new ValidationResult("La fecha no es válida", new[] { nameof(Fecha) });
    }
}