using MiEstanteRD.Models;
using MiEstanteRD.Services;

namespace MiEstanteRD.Tests;

public class CategoriasServiceTests
{
    [Fact]
    public async Task Guardar_Inserta_Y_Buscar_Lo_Encuentra()
    {
        using var db = new TestDb();
        var svc = new CategoriasService(db);

        Assert.True(await svc.Guardar(new Categoria { Nombre = "Ficción" }));

        var lista = await svc.Listar(c => c.CategoriaId > 0);
        Assert.Single(lista);
        var buscada = await svc.Buscar(lista[0].CategoriaId);
        Assert.Equal("Ficción", buscada!.Nombre);
    }

    [Fact]
    public async Task Guardar_Modifica_Registro_Existente()
    {
        using var db = new TestDb();
        var svc = new CategoriasService(db);
        var cat = await db.NuevaCategoria("Vieja");

        Assert.True(await svc.Guardar(new Categoria { CategoriaId = cat.CategoriaId, Nombre = "Nueva" }));
        Assert.Equal("Nueva", (await svc.Buscar(cat.CategoriaId))!.Nombre);
    }

    [Fact]
    public async Task Guardar_Rechaza_Nombre_Duplicado_Sin_Importar_Mayusculas()
    {
        using var db = new TestDb();
        var svc = new CategoriasService(db);
        await svc.Guardar(new Categoria { Nombre = "Historia" });

        Assert.False(await svc.Guardar(new Categoria { Nombre = "  historia " }));
        Assert.Single(await svc.Listar(c => c.CategoriaId > 0));
    }

    [Fact]
    public async Task Guardar_Rechaza_Nombre_Vacio()
    {
        using var db = new TestDb();
        Assert.False(await new CategoriasService(db).Guardar(new Categoria { Nombre = "   " }));
    }

    [Fact]
    public async Task Eliminar_Borra_Categoria_Sin_Libros()
    {
        using var db = new TestDb();
        var svc = new CategoriasService(db);
        var cat = await db.NuevaCategoria("Sola");

        Assert.True(await svc.Eliminar(cat.CategoriaId));
        Assert.Null(await svc.Buscar(cat.CategoriaId));
    }

    [Fact]
    public async Task Eliminar_No_Permite_Borrar_Categoria_Con_Libros()
    {
        using var db = new TestDb();
        var svc = new CategoriasService(db);
        var libro = await db.NuevoLibro();

        Assert.False(await svc.Eliminar(libro.CategoriaId));
        Assert.NotNull(await svc.Buscar(libro.CategoriaId));
    }
}
