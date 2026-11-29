using MiEstanteRD.Models;
using MiEstanteRD.Services;

namespace MiEstanteRD.Tests;

public class EntradasServiceTests
{
    private static Entrada NuevaEntrada(int proveedorId, int libroId, int cantidad, decimal costo, DateTime? fecha = null) => new()
    {
        ProveedorId = proveedorId,
        Fecha = fecha ?? DateTime.Today,
        Detalles = { new EntradaDetalle { LibroId = libroId, Cantidad = cantidad, CostoUnitario = costo } }
    };

    [Fact]
    public async Task Guardar_Suma_Existencia_Y_Calcula_Total()
    {
        using var db = new TestDb();
        var prov = await db.NuevoProveedor();
        var libro = await db.NuevoLibro(existencia: 10);
        var svc = new EntradasService(db);

        Assert.True(await svc.Guardar(NuevaEntrada(prov.ProveedorId, libro.LibroId, 5, 200)));

        Assert.Equal(15, await db.ExistenciaDe(libro.LibroId));
        var entrada = (await svc.Listar(e => e.EntradaId > 0)).Single();
        Assert.Equal(1000, entrada.Total);
        Assert.Single(entrada.Detalles);
    }

    [Fact]
    public async Task Guardar_Modificar_Reajusta_Existencia()
    {
        using var db = new TestDb();
        var prov = await db.NuevoProveedor();
        var libro = await db.NuevoLibro(existencia: 10);
        var svc = new EntradasService(db);
        await svc.Guardar(NuevaEntrada(prov.ProveedorId, libro.LibroId, 5, 200));

        var existente = await svc.Buscar((await svc.Listar(e => e.EntradaId > 0)).Single().EntradaId);
        existente!.Detalles.Clear();
        existente.Detalles.Add(new EntradaDetalle { LibroId = libro.LibroId, Cantidad = 8, CostoUnitario = 200 });

        Assert.True(await svc.Guardar(existente));
        Assert.Equal(18, await db.ExistenciaDe(libro.LibroId));
    }

    [Fact]
    public async Task Eliminar_Resta_Existencia_Y_Borra_Detalle()
    {
        using var db = new TestDb();
        var prov = await db.NuevoProveedor();
        var libro = await db.NuevoLibro(existencia: 10);
        var svc = new EntradasService(db);
        await svc.Guardar(NuevaEntrada(prov.ProveedorId, libro.LibroId, 5, 200));
        var id = (await svc.Listar(e => e.EntradaId > 0)).Single().EntradaId;

        Assert.True(await svc.Eliminar(id));

        Assert.Equal(10, await db.ExistenciaDe(libro.LibroId));
        Assert.Null(await svc.Buscar(id));
    }

    [Fact]
    public async Task Eliminar_Falla_Si_El_Stock_Ya_No_Alcanza()
    {
        using var db = new TestDb();
        var prov = await db.NuevoProveedor();
        var libro = await db.NuevoLibro(existencia: 0);
        var svc = new EntradasService(db);
        await svc.Guardar(NuevaEntrada(prov.ProveedorId, libro.LibroId, 5, 200));
        var cliente = await db.NuevoCliente();
        await new PedidosService(db).Guardar(new Pedido
        {
            UsuarioId = cliente.UsuarioId,
            Detalles = { new PedidoDetalle { LibroId = libro.LibroId, Cantidad = 4, PrecioUnitario = 1000 } }
        });
        var id = (await svc.Listar(e => e.EntradaId > 0)).Single().EntradaId;

        Assert.False(await svc.Eliminar(id));
        Assert.Equal(1, await db.ExistenciaDe(libro.LibroId));
        Assert.NotNull(await svc.Buscar(id));
    }

    [Fact]
    public async Task Guardar_Falla_Si_El_Libro_No_Existe()
    {
        using var db = new TestDb();
        var prov = await db.NuevoProveedor();

        Assert.False(await new EntradasService(db).Guardar(NuevaEntrada(prov.ProveedorId, 9999, 1, 100)));
    }

    [Fact]
    public async Task Listar_Filtra_Por_Rango_De_Fechas_Y_Proveedor()
    {
        using var db = new TestDb();
        var prov1 = await db.NuevoProveedor("Uno");
        var prov2 = await db.NuevoProveedor("Dos");
        var libro = await db.NuevoLibro();
        var svc = new EntradasService(db);
        await svc.Guardar(NuevaEntrada(prov1.ProveedorId, libro.LibroId, 1, 100, new DateTime(2026, 10, 5)));
        await svc.Guardar(NuevaEntrada(prov1.ProveedorId, libro.LibroId, 1, 100, new DateTime(2026, 11, 5)));
        await svc.Guardar(NuevaEntrada(prov2.ProveedorId, libro.LibroId, 1, 100, new DateTime(2026, 11, 6)));

        var desde = new DateTime(2026, 11, 1);
        var hasta = new DateTime(2026, 11, 30);
        var lista = await svc.Listar(e => e.Fecha >= desde && e.Fecha < hasta.AddDays(1) && e.ProveedorId == prov1.ProveedorId);

        Assert.Single(lista);
        Assert.Equal(new DateTime(2026, 11, 5), lista[0].Fecha);
    }
}
