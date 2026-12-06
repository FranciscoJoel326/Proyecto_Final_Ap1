using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiEstanteRD.Models;

public class Entrada
{
    [Key]
    public int EntradaId { get; set; }

    [Required(ErrorMessage = "La fecha es requerida")]
    [Range(typeof(DateTime), "01/01/2000", "12/31/2099", ErrorMessage = "La fecha no es válida")]
    public DateTime Fecha { get; set; } = DateTime.Now;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor")]
    public int ProveedorId { get; set; }

    [ForeignKey("ProveedorId")]
    public Proveedor? Proveedor { get; set; }

    [StringLength(250, ErrorMessage = "Máximo 250 caracteres")]
    [RegularExpression(@"^$|^(?=.*\p{L})[\p{L}\p{N}\s\.,:;\-'&()#/!¿?¡]+$", ErrorMessage = "La observación no puede ser solo números o símbolos")]
    public string Observacion { get; set; } = string.Empty;

    [Range(0, 100000000, ErrorMessage = "Total inválido")]
    public decimal Total { get; set; }

    [ForeignKey("EntradaId")]
    public ICollection<EntradaDetalle> Detalles { get; set; } = new List<EntradaDetalle>();
}