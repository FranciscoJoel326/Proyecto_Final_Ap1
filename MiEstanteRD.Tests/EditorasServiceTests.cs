using MiEstanteRD.Models;
using MiEstanteRD.Services;

namespace MiEstanteRD.Tests;

public class EditorasServiceTests
{
    [Fact]
    public async Task Guardar_Inserta_Y_Modifica()
    {
        using var db = new TestDb();
        var svc = new EditorasService(db);

        Assert.True(await svc.Guardar(new Editora { Nombre = "Planeta", Pais = "España" }));
        var guardada = (await svc.Listar(e => e.EditoraId > 0)).Single();

        guardada.Pais = "México";
        Assert.True(await svc.Guardar(guardada));
        Assert.Equal("México", (await svc.Buscar(guardada.EditoraId))!.Pais);
    }

    [Fact]
    public async Task Guardar_Rechaza_Nombre_Duplicado()
    {
        using var db = new TestDb();
        var svc = new EditorasService(db);
        await svc.Guardar(new Editora { Nombre = "Planeta" });

        Assert.False(await svc.Guardar(new Editora { Nombre = "PLANETA" }));
    }

    [Fact]
    public async Task Eliminar_Borra_Editora_Sin_Libros()
    {
        using var db = new TestDb();
        var svc = new EditorasService(db);
        var edi = await db.NuevaEditora("Sola");

        Assert.True(await svc.Eliminar(edi.EditoraId));
        Assert.Null(await svc.Buscar(edi.EditoraId));
    }

    [Fact]
    public async Task Eliminar_No_Permite_Borrar_Editora_Con_Libros()
    {
        using var db = new TestDb();
        var svc = new EditorasService(db);
        var libro = await db.NuevoLibro();

        Assert.False(await svc.Eliminar(libro.EditoraId));
        Assert.NotNull(await svc.Buscar(libro.EditoraId));
    }
}
