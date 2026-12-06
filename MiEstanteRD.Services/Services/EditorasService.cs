using System.Linq.Expressions;
using MiEstanteRD.DAL;
using MiEstanteRD.Models;
using Microsoft.EntityFrameworkCore;

namespace MiEstanteRD.Services;

public class EditorasService(IDbContextFactory<Contexto> DbFactory) : IServicesResource<Editora>
{
    public async Task<bool> Guardar(Editora editora)
    {
        editora.Nombre = (editora.Nombre ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(editora.Nombre))
            return false;

        if (await ExisteNombre(editora.Nombre, editora.EditoraId))
            return false;

        if (!await Existe(editora.EditoraId))
            return await Insertar(editora);
        else
            return await Modificar(editora);
    }

    private async Task<bool> Existe(int editoraId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Editoras.AnyAsync(x => x.EditoraId == editoraId);
    }

    public async Task<bool> ExisteNombre(string nombre, int excluirId = 0)
    {
        var buscado = (nombre ?? string.Empty).Trim().ToLower();
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Editoras
            .AnyAsync(x => x.Nombre.ToLower() == buscado && x.EditoraId != excluirId);
    }

    private async Task<bool> Insertar(Editora editora)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.Editoras.Add(editora);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Editora editora)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.Update(editora);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Editora?> Buscar(int editoraId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Editoras
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.EditoraId == editoraId);
    }

    /// <summary>Indica si otros registros dependen de este y por eso no puede eliminarse.</summary>
    public async Task<bool> TieneRelaciones(int editoraId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Libros.AnyAsync(l => l.EditoraId == editoraId);
    }

    public async Task<bool> Eliminar(int editoraId)
    {
        try
        {
            if (await TieneRelaciones(editoraId))
                return false;

            await using var contexto = await DbFactory.CreateDbContextAsync();
            return await contexto.Editoras
                .Where(x => x.EditoraId == editoraId)
                .ExecuteDeleteAsync() > 0;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<Editora>> Listar(Expression<Func<Editora, bool>> criterio)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Editoras
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }
}
