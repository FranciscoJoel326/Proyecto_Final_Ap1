using System.Linq.Expressions;
using MiEstanteRD.DAL;
using MiEstanteRD.Models;
using Microsoft.EntityFrameworkCore;

namespace MiEstanteRD.Services;

public class EntradasService(IDbContextFactory<Contexto> DbFactory) : IServicesResource<Entrada>
{
    private enum TipoOperacion
    {
        Suma = 1,
        Resta = 2
    }

    public async Task<bool> Guardar(Entrada entrada)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        await using var transaccion = await contexto.Database.BeginTransactionAsync();

        try
        {
            entrada.Proveedor = null;
            entrada.Total = entrada.Detalles.Sum(d => d.Cantidad * d.CostoUnitario);
            foreach (var d in entrada.Detalles)
                d.Libro = null;

            var (guardado, _) = entrada.EntradaId == 0
                ? await Insertar(entrada, contexto)
                : await Modificar(entrada, contexto);

            if (!guardado)
            {
                await transaccion.RollbackAsync();
                return false;
            }

            await transaccion.CommitAsync();
            return true;
        }
        catch
        {
            await transaccion.RollbackAsync();
            return false;
        }
    }

    private async Task<(bool, string)> Insertar(Entrada entrada, Contexto contexto)
    {
        var (afectado, error) = await AfectarExistencia(entrada.Detalles.ToArray(), TipoOperacion.Suma, contexto);
        if (!afectado)
            return (false, error);

        contexto.Entradas.Add(entrada);
        return (await contexto.SaveChangesAsync() > 0, string.Empty);
    }

    private async Task<(bool, string)> Modificar(Entrada entrada, Contexto contexto)
    {
        var detallesAntiguos = await contexto.EntradaDetalles
            .AsNoTracking()
            .Where(d => d.EntradaId == entrada.EntradaId)
            .ToArrayAsync();

        var (revOk, revErr) = await AfectarExistencia(detallesAntiguos, TipoOperacion.Resta, contexto);
        if (!revOk)
            return (false, revErr);

        await contexto.EntradaDetalles
            .Where(d => d.EntradaId == entrada.EntradaId)
            .ExecuteDeleteAsync();

        var (afectado, error) = await AfectarExistencia(entrada.Detalles.ToArray(), TipoOperacion.Suma, contexto);
        if (!afectado)
            return (false, error);

        foreach (var detalle in entrada.Detalles)
        {
            detalle.EntradaId = entrada.EntradaId;
            detalle.EntradaDetalleId = 0;
        }

        contexto.Update(entrada);
        return (await contexto.SaveChangesAsync() > 0, string.Empty);
    }

    private async Task<(bool, string)> AfectarExistencia(EntradaDetalle[] detalles, TipoOperacion operacion, Contexto contexto)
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
                    return (false, $"Existencia insuficiente para {libro.Titulo}");
                libro.Existencia -= detalle.Cantidad;
            }
        }
        return (true, string.Empty);
    }

    public async Task<bool> Eliminar(int entradaId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        await using var transaccion = await contexto.Database.BeginTransactionAsync();

        try
        {
            var entrada = await contexto.Entradas
                .Include(e => e.Detalles)
                .FirstOrDefaultAsync(e => e.EntradaId == entradaId);

            if (entrada == null)
                return false;

            var (afectado, _) = await AfectarExistencia(entrada.Detalles.ToArray(), TipoOperacion.Resta, contexto);
            if (!afectado)
            {
                await transaccion.RollbackAsync();
                return false;
            }

            contexto.Entradas.Remove(entrada);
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

    public async Task<Entrada?> Buscar(int entradaId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Entradas
            .Include(e => e.Proveedor)
            .Include(e => e.Detalles)
                .ThenInclude(d => d.Libro)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EntradaId == entradaId);
    }

    public async Task<List<Entrada>> Listar(Expression<Func<Entrada, bool>> criterio)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Entradas
            .Include(e => e.Proveedor)
            .Include(e => e.Detalles)
            .Where(criterio)
            .OrderByDescending(e => e.Fecha)
            .AsNoTracking()
            .ToListAsync();
    }
}
