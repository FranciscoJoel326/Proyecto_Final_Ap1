using MiEstanteRD.DAL;
using MiEstanteRD.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MiEstanteRD.Tests;

/// <summary>
/// Base de datos SQLite en memoria para las pruebas. Por defecto se vacía para que
/// cada prueba cree sus propios datos; con conSemilla = true conserva los datos iniciales.
/// </summary>
public sealed class TestDb : IDbContextFactory<Contexto>, IDisposable
{
    private readonly SqliteConnection _conexion;
    private readonly DbContextOptions<Contexto> _opciones;

    public TestDb(bool conSemilla = false)
    {
        _conexion = new SqliteConnection("DataSource=:memory:");
        _conexion.Open();
        _opciones = new DbContextOptionsBuilder<Contexto>().UseSqlite(_conexion).Options;

        using var contexto = new Contexto(_opciones);
        contexto.Database.EnsureCreated();

        if (!conSemilla)
        {
            contexto.Database.ExecuteSqlRaw("PRAGMA foreign_keys = OFF;");
            foreach (var tabla in new[] { "PedidoDetalles", "Pedidos", "EntradaDetalles", "Entradas", "Libros", "MetodosPago", "Proveedores", "Editoras", "Categorias", "Usuarios" })
                contexto.Database.ExecuteSqlRaw($"DELETE FROM {tabla};");
            contexto.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");
        }
    }

    public Contexto CreateDbContext() => new Contexto(_opciones);

    public void Dispose() => _conexion.Dispose();

    // ---------- Ayudas para crear datos de prueba ----------

    public async Task<Categoria> NuevaCategoria(string nombre = "Programación")
    {
        await using var c = CreateDbContext();
        var x = new Categoria { Nombre = nombre };
        c.Categorias.Add(x);
        await c.SaveChangesAsync();
        return x;
    }

    public async Task<Editora> NuevaEditora(string nombre = "Pearson")
    {
        await using var c = CreateDbContext();
        var x = new Editora { Nombre = nombre, Telefono = "809-222-1000", Pais = "Estados Unidos" };
        c.Editoras.Add(x);
        await c.SaveChangesAsync();
        return x;
    }

    public async Task<Proveedor> NuevoProveedor(string nombre = "Distribuidora Nacional")
    {
        await using var c = CreateDbContext();
        var x = new Proveedor { Nombre = nombre, Telefono = "809-333-1111", Correo = "ventas@dn.com", Direccion = "Santo Domingo" };
        c.Proveedores.Add(x);
        await c.SaveChangesAsync();
        return x;
    }

    public async Task<Usuario> NuevoCliente(string correo = "cliente@test.com", string rol = "Cliente")
    {
        await using var c = CreateDbContext();
        var x = new Usuario { Nombre = "Cliente Prueba", Correo = correo, Clave = "123", Telefono = "809-555-0000", Direccion = "Calle 1", Rol = rol };
        c.Usuarios.Add(x);
        await c.SaveChangesAsync();
        return x;
    }

    public async Task<Libro> NuevoLibro(string isbn = "111-1", int existencia = 10, decimal precio = 1000)
    {
        var cat = await NuevaCategoria($"Cat {Guid.NewGuid():N}");
        var edi = await NuevaEditora($"Edi {Guid.NewGuid():N}");
        await using var c = CreateDbContext();
        var x = new Libro
        {
            Titulo = "Libro " + isbn, ISBN = isbn, Autor = "Autor", PrecioVenta = precio,
            Existencia = existencia, CategoriaId = cat.CategoriaId, EditoraId = edi.EditoraId
        };
        c.Libros.Add(x);
        await c.SaveChangesAsync();
        return x;
    }

    public async Task<int> ExistenciaDe(int libroId)
    {
        await using var c = CreateDbContext();
        return await c.Libros.Where(l => l.LibroId == libroId).Select(l => l.Existencia).SingleAsync();
    }
}
