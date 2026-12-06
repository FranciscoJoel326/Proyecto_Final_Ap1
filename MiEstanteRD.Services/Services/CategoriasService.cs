using System.Linq.Expressions;
using MiEstanteRD.DAL;
using MiEstanteRD.Models;
using Microsoft.EntityFrameworkCore;

namespace MiEstanteRD.Services;

public class CategoriasService(IDbContextFactory<Contexto> DbFactory) : IServicesResource<Categoria>
{
    public async Task<bool> Guardar(Categoria categoria)
    {
        categoria.Nombre = (categoria.Nombre ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(categoria.Nombre))
            return false;

        if (await ExisteNombre(categoria.Nombre, categoria.CategoriaId))
            return false;

        if (!await Existe(categoria.CategoriaId))
            return await Insertar(categoria);
        else
            return await Modificar(categoria);
    }

    private async Task<bool> Existe(int categoriaId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Categorias.AnyAsync(x => x.CategoriaId == categoriaId);
    }

    public async Task<bool> ExisteNombre(string nombre, int excluirId = 0)
    {
        var buscado = (nombre ?? string.Empty).Trim().ToLower();
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Categorias
            .AnyAsync(x => x.Nombre.ToLower() == buscado && x.CategoriaId != excluirId);
    }

    private async Task<bool> Insertar(Categoria categoria)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.Categorias.Add(categoria);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Categoria categoria)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.Update(categoria);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Categoria?> Buscar(int categoriaId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Categorias
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CategoriaId == categoriaId);
    }

    /// <summary>Indica si otros registros dependen de este y por eso no puede eliminarse.</summary>
    public async Task<bool> TieneRelaciones(int categoriaId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Libros.AnyAsync(l => l.CategoriaId == categoriaId);
    }

    public async Task<bool> Eliminar(int categoriaId)
    {
        try
        {
            if (await TieneRelaciones(categoriaId))
                return false;

            await using var contexto = await DbFactory.CreateDbContextAsync();
            return await contexto.Categorias
                .Where(x => x.CategoriaId == categoriaId)
                .ExecuteDeleteAsync() > 0;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<Categoria>> Listar(Expression<Func<Categoria, bool>> criterio)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Categorias
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }
}
