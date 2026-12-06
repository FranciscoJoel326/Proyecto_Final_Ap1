using System.Linq.Expressions;
using MiEstanteRD.DAL;
using MiEstanteRD.Models;
using Microsoft.EntityFrameworkCore;

namespace MiEstanteRD.Services;

public class MetodosPagoService(IDbContextFactory<Contexto> DbFactory) : IServicesResource<MetodoPago>
{
    public async Task<bool> Guardar(MetodoPago metodoPago)
    {
        metodoPago.Nombre = (metodoPago.Nombre ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(metodoPago.Nombre))
            return false;

        if (await ExisteNombre(metodoPago.Nombre, metodoPago.MetodoPagoId))
            return false;

        if (!await Existe(metodoPago.MetodoPagoId))
            return await Insertar(metodoPago);
        else
            return await Modificar(metodoPago);
    }

    private async Task<bool> Existe(int metodoPagoId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.MetodosPago.AnyAsync(x => x.MetodoPagoId == metodoPagoId);
    }

    public async Task<bool> ExisteNombre(string nombre, int excluirId = 0)
    {
        var buscado = (nombre ?? string.Empty).Trim().ToLower();
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.MetodosPago
            .AnyAsync(x => x.Nombre.ToLower() == buscado && x.MetodoPagoId != excluirId);
    }

    private async Task<bool> Insertar(MetodoPago metodoPago)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.MetodosPago.Add(metodoPago);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(MetodoPago metodoPago)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.Update(metodoPago);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<MetodoPago?> Buscar(int metodoPagoId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.MetodosPago
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.MetodoPagoId == metodoPagoId);
    }

    /// <summary>Indica si otros registros dependen de este y por eso no puede eliminarse.</summary>
    public async Task<bool> TieneRelaciones(int metodoPagoId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        var nombre = await contexto.MetodosPago.Where(m => m.MetodoPagoId == metodoPagoId).Select(m => m.Nombre).FirstOrDefaultAsync();
        if (nombre == null)
            return false;
        return await contexto.Pedidos.AnyAsync(p => p.MetodoPago == nombre);
    }

    public async Task<bool> Eliminar(int metodoPagoId)
    {
        try
        {
            if (await TieneRelaciones(metodoPagoId))
                return false;

            await using var contexto = await DbFactory.CreateDbContextAsync();
            return await contexto.MetodosPago
                .Where(x => x.MetodoPagoId == metodoPagoId)
                .ExecuteDeleteAsync() > 0;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<MetodoPago>> Listar(Expression<Func<MetodoPago, bool>> criterio)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.MetodosPago
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }
}
