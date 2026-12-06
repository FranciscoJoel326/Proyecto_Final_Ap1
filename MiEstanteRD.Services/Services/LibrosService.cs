using System.Linq.Expressions;
using MiEstanteRD.DAL;
using MiEstanteRD.Models;
using Microsoft.EntityFrameworkCore;

namespace MiEstanteRD.Services;

public class LibrosService(IDbContextFactory<Contexto> DbFactory) : IServicesResource<Libro>
{
    public async Task<bool> Guardar(Libro libro)
    {
        libro.Categoria = null;
        libro.Editora = null;
        libro.Titulo = (libro.Titulo ?? string.Empty).Trim();
        libro.ISBN = (libro.ISBN ?? string.Empty).Trim();

        if (await ExisteIsbn(libro.ISBN, libro.LibroId))
            return false;

        if (!await Existe(libro.LibroId))
            return await Insertar(libro);
        else
            return await Modificar(libro);
    }

    private async Task<bool> Existe(int libroId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Libros.AnyAsync(l => l.LibroId == libroId);
    }

    public async Task<bool> ExisteIsbn(string isbn, int excluirId = 0)
    {
        var buscado = (isbn ?? string.Empty).Trim().ToLower();
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Libros.AnyAsync(l => l.ISBN.ToLower() == buscado && l.LibroId != excluirId);
    }

    private async Task<bool> Insertar(Libro libro)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.Libros.Add(libro);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Libro libro)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.Update(libro);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Libro?> Buscar(int libroId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Libros
            .Include(l => l.Categoria)
            .Include(l => l.Editora)
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.LibroId == libroId);
    }

    /// <summary>Un libro con entradas o pedidos registrados no puede eliminarse.</summary>
    public async Task<bool> TieneRelaciones(int libroId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.EntradaDetalles.AnyAsync(d => d.LibroId == libroId)
            || await contexto.PedidoDetalles.AnyAsync(d => d.LibroId == libroId);
    }

    public async Task<bool> Eliminar(int libroId)
    {
        try
        {
            if (await TieneRelaciones(libroId))
                return false;

            await using var contexto = await DbFactory.CreateDbContextAsync();
            return await contexto.Libros
                .Where(l => l.LibroId == libroId)
                .ExecuteDeleteAsync() > 0;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<Libro>> Listar(Expression<Func<Libro, bool>> criterio)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Libros
            .Include(l => l.Categoria)
            .Include(l => l.Editora)
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }
}
