using MiEstanteRD.Models;

namespace MiEstanteRD.Services;

public class ItemCarrito
{
    public Libro Libro { get; set; } = new();
    public int Cantidad { get; set; } = 1;
    public decimal Subtotal => Libro.PrecioVenta * Cantidad;
}

public class CarritoService : IServicesResource
{
    public List<ItemCarrito> Items { get; private set; } = new();
    public int CantidadTotal => Items.Sum(i => i.Cantidad);
    public decimal Total => Items.Sum(i => i.Subtotal);
    public event Action? OnChange;

    public bool Agregar(Libro libro, int cantidad)
    {
        if (cantidad <= 0 || libro.Existencia <= 0)
            return false;

        var existente = Items.FirstOrDefault(i => i.Libro.LibroId == libro.LibroId);
        if (existente != null)
        {
            if (existente.Cantidad + cantidad > libro.Existencia)
                return false;
            existente.Cantidad += cantidad;
        }
        else
        {
            if (cantidad > libro.Existencia)
                return false;
            Items.Add(new ItemCarrito { Libro = libro, Cantidad = cantidad });
        }

        OnChange?.Invoke();
        return true;
    }

    public void ActualizarCantidad(int libroId, int cantidad)
    {
        var item = Items.FirstOrDefault(i => i.Libro.LibroId == libroId);
        if (item == null) return;

        if (cantidad <= 0)
            Items.Remove(item);
        else if (cantidad <= item.Libro.Existencia)
            item.Cantidad = cantidad;

        OnChange?.Invoke();
    }

    public void Quitar(int libroId)
    {
        Items.RemoveAll(i => i.Libro.LibroId == libroId);
        OnChange?.Invoke();
    }

    public void Limpiar()
    {
        Items.Clear();
        OnChange?.Invoke();
    }
}
