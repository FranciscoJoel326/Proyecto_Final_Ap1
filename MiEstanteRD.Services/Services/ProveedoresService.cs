using System.Linq.Expressions;
using MiEstanteRD.DAL;
using MiEstanteRD.Models;
using Microsoft.EntityFrameworkCore;

namespace MiEstanteRD.Services;

public class ProveedoresService(IDbContextFactory<Contexto> DbFactory) : IServicesResource<Proveedor>
{
    public async Task<bool> Guardar(Proveedor proveedor)
    {
        proveedor.Nombre = (proveedor.Nombre ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(proveedor.Nombre))
            return false;

        if (await ExisteNombre(proveedor.Nombre, proveedor.ProveedorId))
            return false;

        if (!await Existe(proveedor.ProveedorId))
            return await Insertar(proveedor);
        else
            return await Modificar(proveedor);
    }

    private async Task<bool> Existe(int proveedorId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Proveedores.AnyAsync(x => x.ProveedorId == proveedorId);
    }

    public async Task<bool> ExisteNombre(string nombre, int excluirId = 0)
    {
        var buscado = (nombre ?? string.Empty).Trim().ToLower();
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Proveedores
            .AnyAsync(x => x.Nombre.ToLower() == buscado && x.ProveedorId != excluirId);
    }

    private async Task<bool> Insertar(Proveedor proveedor)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.Proveedores.Add(proveedor);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Proveedor proveedor)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.Update(proveedor);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Proveedor?> Buscar(int proveedorId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Proveedores
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ProveedorId == proveedorId);
    }

    /// <summary>Indica si otros registros dependen de este y por eso no puede eliminarse.</summary>
    public async Task<bool> TieneRelaciones(int proveedorId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Entradas.AnyAsync(e => e.ProveedorId == proveedorId);
    }

    public async Task<bool> Eliminar(int proveedorId)
    {
        try
        {
            if (await TieneRelaciones(proveedorId))
                return false;

            await using var contexto = await DbFactory.CreateDbContextAsync();
            return await contexto.Proveedores
                .Where(x => x.ProveedorId == proveedorId)
                .ExecuteDeleteAsync() > 0;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<Proveedor>> Listar(Expression<Func<Proveedor, bool>> criterio)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Proveedores
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }
}
