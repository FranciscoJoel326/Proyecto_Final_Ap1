using MiEstanteRD.Models;
using MiEstanteRD.Services;

namespace MiEstanteRD.Tests;

public class ProveedoresServiceTests
{
    [Fact]
    public async Task Guardar_Inserta_Modifica_Y_Busca()
    {
        using var db = new TestDb();
        var svc = new ProveedoresService(db);

        Assert.True(await svc.Guardar(new Proveedor { Nombre = "Libros del Caribe", Correo = "a@b.com" }));
        var p = (await svc.Listar(x => x.ProveedorId > 0)).Single();

        p.Telefono = "809-111-2222";
        Assert.True(await svc.Guardar(p));
        Assert.Equal("809-111-2222", (await svc.Buscar(p.ProveedorId))!.Telefono);
    }

    [Fact]
    public async Task Guardar_Rechaza_Nombre_Duplicado()
    {
        using var db = new TestDb();
        var svc = new ProveedoresService(db);
        await svc.Guardar(new Proveedor { Nombre = "Caribe" });

        Assert.False(await svc.Guardar(new Proveedor { Nombre = "caribe" }));
    }

    [Fact]
    public async Task Eliminar_Borra_Proveedor_Sin_Entradas()
    {
        using var db = new TestDb();
        var svc = new ProveedoresService(db);
        var p = await db.NuevoProveedor();

        Assert.True(await svc.Eliminar(p.ProveedorId));
        Assert.Null(await svc.Buscar(p.ProveedorId));
    }

    [Fact]
    public async Task Eliminar_No_Permite_Borrar_Proveedor_Con_Entradas()
    {
        using var db = new TestDb();
        var prov = await db.NuevoProveedor();
        var libro = await db.NuevoLibro();
        await new EntradasService(db).Guardar(new Entrada
        {
            ProveedorId = prov.ProveedorId,
            Detalles = { new EntradaDetalle { LibroId = libro.LibroId, Cantidad = 2, CostoUnitario = 500 } }
        });

        Assert.False(await new ProveedoresService(db).Eliminar(prov.ProveedorId));
    }
}
