using MiEstanteRD.Models;
using MiEstanteRD.Services;

namespace MiEstanteRD.Tests;

public class UsuariosServiceTests
{
    [Fact]
    public async Task Guardar_Inserta_Y_Modifica()
    {
        using var db = new TestDb();
        var svc = new UsuariosService(db);

        Assert.True(await svc.Guardar(new Usuario { Nombre = "Ana", Correo = "ana@test.com", Clave = "1" }));
        var u = (await svc.Listar(x => x.UsuarioId > 0)).Single();

        u.Nombre = "Ana María";
        Assert.True(await svc.Guardar(u));
        Assert.Equal("Ana María", (await svc.Buscar(u.UsuarioId))!.Nombre);
    }

    [Fact]
    public async Task Guardar_Rechaza_Correo_Duplicado()
    {
        using var db = new TestDb();
        var svc = new UsuariosService(db);
        await svc.Guardar(new Usuario { Nombre = "Ana", Correo = "ana@test.com", Clave = "1" });

        Assert.False(await svc.Guardar(new Usuario { Nombre = "Otra", Correo = "ANA@test.com", Clave = "2" }));
    }

    [Fact]
    public async Task ExisteCorreo_Ignora_El_Propio_Usuario()
    {
        using var db = new TestDb();
        var svc = new UsuariosService(db);
        var u = await db.NuevoCliente("yo@test.com");

        Assert.True(await svc.ExisteCorreo("yo@test.com"));
        Assert.False(await svc.ExisteCorreo("yo@test.com", u.UsuarioId));
    }

    [Fact]
    public async Task Autenticar_Valida_Correo_Y_Clave()
    {
        using var db = new TestDb();
        var svc = new UsuariosService(db);
        await db.NuevoCliente("login@test.com");

        Assert.NotNull(await svc.Autenticar("LOGIN@test.com", "123"));
        Assert.Null(await svc.Autenticar("login@test.com", "incorrecta"));
        Assert.Null(await svc.Autenticar("nadie@test.com", "123"));
    }

    [Fact]
    public async Task Eliminar_Borra_Cliente_Sin_Pedidos()
    {
        using var db = new TestDb();
        var svc = new UsuariosService(db);
        var u = await db.NuevoCliente();

        Assert.True(await svc.Eliminar(u.UsuarioId));
        Assert.Null(await svc.Buscar(u.UsuarioId));
    }

    [Fact]
    public async Task Eliminar_No_Permite_Borrar_Cliente_Con_Pedidos()
    {
        using var db = new TestDb();
        var cliente = await db.NuevoCliente();
        var libro = await db.NuevoLibro();
        await new PedidosService(db).Guardar(new Pedido
        {
            UsuarioId = cliente.UsuarioId,
            Detalles = { new PedidoDetalle { LibroId = libro.LibroId, Cantidad = 1, PrecioUnitario = 1000 } }
        });

        Assert.False(await new UsuariosService(db).Eliminar(cliente.UsuarioId));
    }

    [Fact]
    public async Task Eliminar_No_Permite_Borrar_Administradores()
    {
        using var db = new TestDb();
        var admin = await db.NuevoCliente("admin@test.com", "Admin");

        Assert.False(await new UsuariosService(db).Eliminar(admin.UsuarioId));
    }

    [Fact]
    public async Task Listar_Filtra_Por_Rango_De_Fecha_De_Registro()
    {
        using var db = new TestDb();
        var svc = new UsuariosService(db);
        await svc.Guardar(new Usuario { Nombre = "A", Correo = "a@t.com", Clave = "1", FechaRegistro = new DateTime(2026, 1, 10) });
        await svc.Guardar(new Usuario { Nombre = "B", Correo = "b@t.com", Clave = "1", FechaRegistro = new DateTime(2026, 6, 10) });

        var desde = new DateTime(2026, 6, 1);
        var hasta = new DateTime(2026, 6, 30);
        var lista = await svc.Listar(u => u.FechaRegistro >= desde && u.FechaRegistro < hasta.AddDays(1));

        Assert.Single(lista);
        Assert.Equal("B", lista[0].Nombre);
    }
}
