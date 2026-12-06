using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiEstanteRD.Models;

public class EntradaDetalle
{
    [Key]
    public int EntradaDetalleId { get; set; }

    public int EntradaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un libro")]
    public int LibroId { get; set; }

    [ForeignKey("LibroId")]
    public Libro? Libro { get; set; }

    [Range(1, 10000, ErrorMessage = "La cantidad debe estar entre 1 y 10,000")]
    public int Cantidad { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "El costo debe estar entre 0.01 y 1,000,000")]
    public decimal CostoUnitario { get; set; }
}