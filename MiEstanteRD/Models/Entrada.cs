using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiEstanteRD.Models;

public class Entrada
{
    [Key]
    public int EntradaId { get; set; }

    public DateTime Fecha { get; set; } = DateTime.Now;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un proveedor")]
    public int ProveedorId { get; set; }

    [ForeignKey("ProveedorId")]
    public Proveedor? Proveedor { get; set; }

    public string Observacion { get; set; } = string.Empty;

    public decimal Total { get; set; }

    [ForeignKey("EntradaId")]
    public ICollection<EntradaDetalle> Detalles { get; set; } = new List<EntradaDetalle>();
}
