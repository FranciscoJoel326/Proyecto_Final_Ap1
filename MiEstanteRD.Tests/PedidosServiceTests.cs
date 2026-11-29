using MiEstanteRD.Models;
using MiEstanteRD.Services;

namespace MiEstanteRD.Tests;

public class PedidosServiceTests
{
    private static Pedido NuevoPedido(int usuarioId, int libroId, int cantidad, decimal precio = 1000, string estado = "Pendiente", DateTime? fecha = null) => new()
    {
        UsuarioId = usuarioId,
        Estado = estado,
        Fecha = fecha ?? DateTime.Today,
        Detalles = { new PedidoDetalle { LibroId = libroId, Cantidad = cantidad, PrecioUnitario = precio } }
    };

    [Fact]
    public async Task Guardar_Descuenta_Existencia_Y_Calcula_Total()
    {
        using var db = new TestDb();
        var cliente = await db.NuevoCliente();
        var libro = await db.NuevoLibro(existencia: 10);
        var svc = new PedidosService(db);

        var (ok, _) = await svc.Guardar(NuevoPedido(cliente.UsuarioId, libro.LibroId, 3, 500));

        Assert.True(ok);
        Assert.Equal(7, await db.ExistenciaDe(libro.LibroId));
        Assert.Equal(1500, (await svc.Listar(p => p.PedidoId > 0)).Single().Total);
    }

    [Fact]
    public async Task Guardar_Falla_Por_Stock_Insuficiente_Y_No_Cambia_Nada()
    {
        using var db = new TestDb();
        var cliente = await db.NuevoCliente();
        var libro = await db.NuevoLibro(existencia: 2);
        var svc = new PedidosService(db);

        var (ok, mensaje) = await svc.Guardar(NuevoPedido(cliente.UsuarioId, libro.LibroId, 5));

        Assert.False(ok);
        Assert.Contains("Stock insuficiente", mensaje);
        Assert.Equal(2, await db.ExistenciaDe(libro.LibroId));
        Assert.Empty(await svc.Listar(p => p.PedidoId > 0));
    }

    [Fact]
    public async Task Guardar_Pedido_Cancelado_No_Descuenta_Stock()
    {
        using var db = new TestDb();
        var cliente = await db.NuevoCliente();
        var libro = await db.NuevoLibro(existencia: 10);

        var (ok, _) = await new PedidosService(db).Guardar(NuevoPedido(cliente.UsuarioId, libro.LibroId, 3, estado: "Cancelado"));

        Assert.True(ok);
        Assert.Equal(10, await db.ExistenciaDe(libro.LibroId));
    }

    [Fact]
    public async Task Guardar_Modificar_Reajusta_Existencia()
    {
        using var db = new TestDb();
        var cliente = await db.NuevoCliente();
        var libro = await db.NuevoLibro(existencia: 10);
        var svc = new PedidosService(db);
        await svc.Guardar(NuevoPedido(cliente.UsuarioId, libro.LibroId, 3));

        var pedido = await svc.Buscar((await svc.Listar(p => p.PedidoId > 0)).Single().PedidoId);
        pedido!.Detalles.Clear();
        pedido.Detalles.Add(new PedidoDetalle { LibroId = libro.LibroId, Cantidad = 5, PrecioUnitario = 1000 });

        var (ok, _) = await svc.Guardar(pedido);

        Assert.True(ok);
        Assert.Equal(5, await db.ExistenciaDe(libro.LibroId));
    }

    [Fact]
    public async Task CambiarEstado_A_Cancelado_Devuelve_Stock_Y_Reactivar_Lo_Descuenta()
    {
        using var db = new TestDb();
        var cliente = await db.NuevoCliente();
        var libro = await db.NuevoLibro(existencia: 10);
        var svc = new PedidosService(db);
        await svc.Guardar(NuevoPedido(cliente.UsuarioId, libro.LibroId, 4));
        var id = (await svc.Listar(p => p.PedidoId > 0)).Single().PedidoId;

        await svc.CambiarEstado(id, "Cancelado");
        Assert.Equal(10, await db.ExistenciaDe(libro.LibroId));

        await svc.CambiarEstado(id, "En Proceso");
        Assert.Equal(6, await db.ExistenciaDe(libro.LibroId));
        Assert.Equal("En Proceso", (await svc.Buscar(id))!.Estado);
    }

    [Fact]
    public async Task Eliminar_Devuelve_Stock_Y_Borra_El_Detalle()
    {
        using var db = new TestDb();
        var cliente = await db.NuevoCliente();
        var libro = await db.NuevoLibro(existencia: 10);
        var svc = new PedidosService(db);
        await svc.Guardar(NuevoPedido(cliente.UsuarioId, libro.LibroId, 4));
        var id = (await svc.Listar(p => p.PedidoId > 0)).Single().PedidoId;

        Assert.True(await svc.Eliminar(id));

        Assert.Equal(10, await db.ExistenciaDe(libro.LibroId));
        Assert.Null(await svc.Buscar(id));
        await using var c = db.CreateDbContext();
        Assert.Empty(c.PedidoDetalles);
    }

    [Fact]
    public async Task Listar_Filtra_Por_Rango_De_Fechas_Y_Estado()
    {
        using var db = new TestDb();
        var cliente = await db.NuevoCliente();
        var libro = await db.NuevoLibro(existencia: 50);
        var svc = new PedidosService(db);
        await svc.Guardar(NuevoPedido(cliente.UsuarioId, libro.LibroId, 1, fecha: new DateTime(2026, 10, 1)));
        await svc.Guardar(NuevoPedido(cliente.UsuarioId, libro.LibroId, 1, fecha: new DateTime(2026, 11, 10)));
        await svc.Guardar(NuevoPedido(cliente.UsuarioId, libro.LibroId, 1, estado: "Entregado", fecha: new DateTime(2026, 11, 12)));

        var desde = new DateTime(2026, 11, 1);
        var hasta = new DateTime(2026, 11, 30);
        var lista = await svc.Listar(p => p.Fecha >= desde && p.Fecha < hasta.AddDays(1) && p.Estado == "Pendiente");

        Assert.Single(lista);
        Assert.Equal(new DateTime(2026, 11, 10), lista[0].Fecha);
    }
}
