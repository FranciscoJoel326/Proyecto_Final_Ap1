using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiEstanteRD.Models;

public class PedidoDetalle
{
    [Key]
    public int PedidoDetalleId { get; set; }

    public int PedidoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un libro")]
    public int LibroId { get; set; }

    [ForeignKey("LibroId")]
    public Libro? Libro { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
    public int Cantidad { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
    public decimal PrecioUnitario { get; set; }
}
