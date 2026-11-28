using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiEstanteRD.Models;

public class Pedido
{
    [Key]
    public int PedidoId { get; set; }

    public DateTime Fecha { get; set; } = DateTime.Now;

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente")]
    public int UsuarioId { get; set; }

    [ForeignKey("UsuarioId")]
    public Usuario? Usuario { get; set; }

    [Required]
    public string Estado { get; set; } = "Pendiente";

    public string DireccionEntrega { get; set; } = string.Empty;

    public string MetodoPago { get; set; } = "Efectivo";

    public decimal Total { get; set; }

    [ForeignKey("PedidoId")]
    public ICollection<PedidoDetalle> Detalles { get; set; } = new List<PedidoDetalle>();
}
