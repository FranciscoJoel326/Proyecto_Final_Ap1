using System.Linq.Expressions;
using MiEstanteRD.DAL;
using MiEstanteRD.Models;
using Microsoft.EntityFrameworkCore;

namespace MiEstanteRD.Services;

public class PedidosService(IDbContextFactory<Contexto> DbFactory) : IServicesResource<Pedido, (bool Ok, string Mensaje)>
{
    private enum TipoOperacion
    {
        Suma = 1,
        Resta = 2
    }

    public async Task<(bool Ok, string Mensaje)> Guardar(Pedido pedido)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        await using var transaccion = await contexto.Database.BeginTransactionAsync();

        try
        {
            pedido.Usuario = null;
            pedido.Total = pedido.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            foreach (var d in pedido.Detalles)
                d.Libro = null;

            var (guardado, error) = pedido.PedidoId == 0
                ? await Insertar(pedido, contexto)
                : await Modificar(pedido, contexto);

            if (!guardado)
            {
                await transaccion.RollbackAsync();
                return (false, error);
            }

            await transaccion.CommitAsync();
            return (true, string.Empty);
        }
        catch (Exception ex)
        {
            await transaccion.RollbackAsync();
            return (false, ex.Message);
        }
    }

    private async Task<(bool, string)> Insertar(Pedido pedido, Contexto contexto)
    {
        if (pedido.Estado != "Cancelado")
        {
            var (afectado, error) = await AfectarExistencia(pedido.Detalles.ToArray(), TipoOperacion.Resta, contexto);
            if (!afectado)
                return (false, error);
        }

        contexto.Pedidos.Add(pedido);
        return (await contexto.SaveChangesAsync() > 0, string.Empty);
    }

    private async Task<(bool, string)> Modificar(Pedido pedido, Contexto contexto)
    {
        var pedidoActual = await contexto.Pedidos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PedidoId == pedido.PedidoId);

        if (pedidoActual == null)
            return (false, "Pedido no encontrado");

        var detallesAntiguos = await contexto.PedidoDetalles
            .AsNoTracking()
            .Where(d => d.PedidoId == pedido.PedidoId)
            .ToArrayAsync();

        if (pedidoActual.Estado != "Cancelado")
            await AfectarExistencia(detallesAntiguos, TipoOperacion.Suma, contexto);

        await contexto.PedidoDetalles
            .Where(d => d.PedidoId == pedido.PedidoId)
            .ExecuteDeleteAsync();

        if (pedido.Estado != "Cancelado")
        {
            var (afectado, error) = await AfectarExistencia(pedido.Detalles.ToArray(), TipoOperacion.Resta, contexto);
            if (!afectado)
                return (false, error);
        }

        foreach (var detalle in pedido.Detalles)
        {
            detalle.PedidoId = pedido.PedidoId;
            detalle.PedidoDetalleId = 0;
        }

        contexto.Update(pedido);
        return (await contexto.SaveChangesAsync() > 0, string.Empty);
    }

    public async Task<(bool Ok, string Mensaje)> CambiarEstado(int pedidoId, string nuevoEstado)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        await using var transaccion = await contexto.Database.BeginTransactionAsync();

        try
        {
            var pedido = await contexto.Pedidos
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);

            if (pedido == null)
                return (false, "Pedido no encontrado");

            var estadoAnterior = pedido.Estado;
            if (estadoAnterior == nuevoEstado)
                return (true, string.Empty);

            if (estadoAnterior != "Cancelado" && nuevoEstado == "Cancelado")
            {
                await AfectarExistencia(pedido.Detalles.ToArray(), TipoOperacion.Suma, contexto);
            }
            else if (estadoAnterior == "Cancelado" && nuevoEstado != "Cancelado")
            {
                var (ok, err) = await AfectarExistencia(pedido.Detalles.ToArray(), TipoOperacion.Resta, contexto);
                if (!ok)
                {
                    await transaccion.RollbackAsync();
                    return (false, err);
                }
            }

            pedido.Estado = nuevoEstado;
            await contexto.SaveChangesAsync();
            await transaccion.CommitAsync();
            return (true, string.Empty);
        }
        catch (Exception ex)
        {
            await transaccion.RollbackAsync();
            return (false, ex.Message);
        }
    }

    private async Task<(bool, string)> AfectarExistencia(PedidoDetalle[] detalles, TipoOperacion operacion, Contexto contexto)
    {
        foreach (var detalle in detalles)
        {
            var libro = await contexto.Libros.FindAsync(detalle.LibroId);
            if (libro == null)
                return (false, $"Libro {detalle.LibroId} no existe");

            if (operacion == TipoOperacion.Suma)
                libro.Existencia += detalle.Cantidad;
            else
            {
                if (libro.Existencia < detalle.Cantidad)
                    return (false, $"Stock insuficiente para {libro.Titulo} (disponible: {libro.Existencia})");
                libro.Existencia -= detalle.Cantidad;
            }
        }
        return (true, string.Empty);
    }

    public async Task<bool> Eliminar(int pedidoId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        await using var transaccion = await contexto.Database.BeginTransactionAsync();

        try
        {
            var pedido = await contexto.Pedidos
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);

            if (pedido == null)
                return false;

            if (pedido.Estado != "Cancelado")
                await AfectarExistencia(pedido.Detalles.ToArray(), TipoOperacion.Suma, contexto);

            contexto.Pedidos.Remove(pedido);
            var eliminado = await contexto.SaveChangesAsync() > 0;
            await transaccion.CommitAsync();
            return eliminado;
        }
        catch
        {
            await transaccion.RollbackAsync();
            return false;
        }
    }

    public async Task<Pedido?> Buscar(int pedidoId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Pedidos
            .Include(p => p.Usuario)
            .Include(p => p.Detalles)
                .ThenInclude(d => d.Libro)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);
    }

    public async Task<List<Pedido>> Listar(Expression<Func<Pedido, bool>> criterio)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Pedidos
            .Include(p => p.Usuario)
            .Include(p => p.Detalles)
                .ThenInclude(d => d.Libro)
            .Where(criterio)
            .OrderByDescending(p => p.Fecha)
            .AsNoTracking()
            .ToListAsync();
    }
}
