using System.Linq.Expressions;
using MiEstanteRD.DAL;
using MiEstanteRD.Models;
using Microsoft.EntityFrameworkCore;

namespace MiEstanteRD.Services;

public class UsuariosService(IDbContextFactory<Contexto> DbFactory) : IServicesResource<Usuario>
{
    public async Task<bool> Guardar(Usuario usuario)
    {
        usuario.Correo = (usuario.Correo ?? string.Empty).Trim();
        if (await ExisteCorreo(usuario.Correo, usuario.UsuarioId))
            return false;

        if (!await Existe(usuario.UsuarioId))
            return await Insertar(usuario);
        else
            return await Modificar(usuario);
    }

    private async Task<bool> Existe(int usuarioId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Usuarios.AnyAsync(u => u.UsuarioId == usuarioId);
    }

    public async Task<bool> ExisteCorreo(string correo, int excluirId = 0)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Usuarios
            .AnyAsync(u => u.Correo.ToLower() == correo.ToLower() && u.UsuarioId != excluirId);
    }

    private async Task<bool> Insertar(Usuario usuario)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.Usuarios.Add(usuario);
        return await contexto.SaveChangesAsync() > 0;
    }

    private async Task<bool> Modificar(Usuario usuario)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        contexto.Update(usuario);
        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Usuario?> Buscar(int usuarioId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UsuarioId == usuarioId);
    }

    public async Task<Usuario?> Autenticar(string correo, string clave)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Correo.ToLower() == correo.ToLower() && u.Clave == clave);
    }

    /// <summary>Un usuario con pedidos, o un administrador, no puede eliminarse.</summary>
    public async Task<bool> TieneRelaciones(int usuarioId)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Pedidos.AnyAsync(p => p.UsuarioId == usuarioId);
    }

    public async Task<bool> Eliminar(int usuarioId)
    {
        try
        {
            if (await TieneRelaciones(usuarioId))
                return false;

            await using var contexto = await DbFactory.CreateDbContextAsync();
            return await contexto.Usuarios
                .Where(u => u.UsuarioId == usuarioId && u.Rol != "Admin")
                .ExecuteDeleteAsync() > 0;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<Usuario>> Listar(Expression<Func<Usuario, bool>> criterio)
    {
        await using var contexto = await DbFactory.CreateDbContextAsync();
        return await contexto.Usuarios
            .Where(criterio)
            .AsNoTracking()
            .ToListAsync();
    }
}
