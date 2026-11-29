using MiEstanteRD.Models;
using MiEstanteRD.Services;

namespace MiEstanteRD.Tests;

public class MetodosPagoServiceTests
{
    [Fact]
    public async Task Guardar_Inserta_Y_Modifica()
    {
        using var db = new TestDb();
        var svc = new MetodosPagoService(db);

        Assert.True(await svc.Guardar(new MetodoPago { Nombre = "Efectivo", Descripcion = "Contra entrega" }));
        var m = (await svc.Listar(x => x.MetodoPagoId > 0)).Single();

        m.Descripcion = "En mano";
        Assert.True(await svc.Guardar(m));
        Assert.Equal("En mano", (await svc.Buscar(m.MetodoPagoId))!.Descripcion);
    }

    [Fact]
    public async Task Guardar_Rechaza_Nombre_Duplicado()
    {
        using var db = new TestDb();
        var svc = new MetodosPagoService(db);
        await svc.Guardar(new MetodoPago { Nombre = "Tarjeta" });

        Assert.False(await svc.Guardar(new MetodoPago { Nombre = "TARJETA" }));
    }

    [Fact]
    public async Task Eliminar_Borra_Metodo_Sin_Pedidos()
    {
        using var db = new TestDb();
        var svc = new MetodosPagoService(db);
        await svc.Guardar(new MetodoPago { Nombre = "Cheque" });
        var m = (await svc.Listar(x => x.MetodoPagoId > 0)).Single();

        Assert.True(await svc.Eliminar(m.MetodoPagoId));
        Assert.Null(await svc.Buscar(m.MetodoPagoId));
    }

    [Fact]
    public async Task Eliminar_No_Permite_Borrar_Metodo_Usado_En_Pedidos()
    {
        using var db = new TestDb();
        var svc = new MetodosPagoService(db);
        await svc.Guardar(new MetodoPago { Nombre = "Efectivo" });
        var m = (await svc.Listar(x => x.MetodoPagoId > 0)).Single();
        var cliente = await db.NuevoCliente();
        var libro = await db.NuevoLibro();
        await new PedidosService(db).Guardar(new Pedido
        {
            UsuarioId = cliente.UsuarioId,
            MetodoPago = "Efectivo",
            Detalles = { new PedidoDetalle { LibroId = libro.LibroId, Cantidad = 1, PrecioUnitario = 1000 } }
        });

        Assert.False(await svc.Eliminar(m.MetodoPagoId));
    }
}
