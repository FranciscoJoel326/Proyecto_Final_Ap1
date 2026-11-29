using MiEstanteRD.Models;
using MiEstanteRD.Services;

namespace MiEstanteRD.Tests;

public class LibrosServiceTests
{
    private static async Task<Libro> Nuevo(TestDb db, string isbn = "999-1")
    {
        var cat = await db.NuevaCategoria($"C{Guid.NewGuid():N}");
        var edi = await db.NuevaEditora($"E{Guid.NewGuid():N}");
        return new Libro { Titulo = "Título", ISBN = isbn, Autor = "Autor", PrecioVenta = 500, Existencia = 5, CategoriaId = cat.CategoriaId, EditoraId = edi.EditoraId };
    }

    [Fact]
    public async Task Guardar_Inserta_Y_Modifica()
    {
        using var db = new TestDb();
        var svc = new LibrosService(db);

        Assert.True(await svc.Guardar(await Nuevo(db)));
        var libro = (await svc.Listar(l => l.LibroId > 0)).Single();

        libro.PrecioVenta = 750;
        Assert.True(await svc.Guardar(libro));
        Assert.Equal(750, (await svc.Buscar(libro.LibroId))!.PrecioVenta);
    }

    [Fact]
    public async Task Buscar_Incluye_Categoria_Y_Editora()
    {
        using var db = new TestDb();
        var libro = await db.NuevoLibro();

        var buscado = await new LibrosService(db).Buscar(libro.LibroId);

        Assert.NotNull(buscado!.Categoria);
        Assert.NotNull(buscado.Editora);
    }

    [Fact]
    public async Task Guardar_Rechaza_Isbn_Duplicado()
    {
        using var db = new TestDb();
        var svc = new LibrosService(db);
        await svc.Guardar(await Nuevo(db, "123-X"));

        Assert.False(await svc.Guardar(await Nuevo(db, "123-x")));
    }

    [Fact]
    public async Task Eliminar_Borra_Libro_Sin_Movimientos()
    {
        using var db = new TestDb();
        var libro = await db.NuevoLibro();
        var svc = new LibrosService(db);

        Assert.True(await svc.Eliminar(libro.LibroId));
        Assert.Null(await svc.Buscar(libro.LibroId));
    }

    [Fact]
    public async Task Eliminar_No_Permite_Borrar_Libro_Con_Pedidos()
    {
        using var db = new TestDb();
        var libro = await db.NuevoLibro();
        var cliente = await db.NuevoCliente();
        await new PedidosService(db).Guardar(new Pedido
        {
            UsuarioId = cliente.UsuarioId,
            Detalles = { new PedidoDetalle { LibroId = libro.LibroId, Cantidad = 1, PrecioUnitario = 1000 } }
        });

        Assert.False(await new LibrosService(db).Eliminar(libro.LibroId));
    }

    [Fact]
    public async Task Listar_Filtra_Por_Categoria()
    {
        using var db = new TestDb();
        var a = await db.NuevoLibro("A-1");
        await db.NuevoLibro("B-1");

        var lista = await new LibrosService(db).Listar(l => l.CategoriaId == a.CategoriaId);

        Assert.Single(lista);
    }
}
