using MiEstanteRD.Models;
using MiEstanteRD.Services;

namespace MiEstanteRD.Tests;

public class CarritoServiceTests
{
    private static Libro Libro(int id = 1, int existencia = 5, decimal precio = 100) =>
        new() { LibroId = id, Titulo = "L" + id, PrecioVenta = precio, Existencia = existencia };

    [Fact]
    public void Agregar_Suma_Cantidades_Y_Calcula_Total()
    {
        var carrito = new CarritoService();
        var libro = Libro();

        Assert.True(carrito.Agregar(libro, 2));
        Assert.True(carrito.Agregar(libro, 1));

        Assert.Equal(3, carrito.CantidadTotal);
        Assert.Equal(300, carrito.Total);
        Assert.Single(carrito.Items);
    }

    [Fact]
    public void Agregar_Rechaza_Mas_Cantidad_Que_La_Existencia()
    {
        var carrito = new CarritoService();
        var libro = Libro(existencia: 3);

        Assert.False(carrito.Agregar(libro, 4));
        Assert.True(carrito.Agregar(libro, 3));
        Assert.False(carrito.Agregar(libro, 1));
    }

    [Fact]
    public void Agregar_Rechaza_Cantidad_Invalida_O_Libro_Agotado()
    {
        var carrito = new CarritoService();

        Assert.False(carrito.Agregar(Libro(), 0));
        Assert.False(carrito.Agregar(Libro(existencia: 0), 1));
        Assert.Empty(carrito.Items);
    }

    [Fact]
    public void ActualizarCantidad_Cambia_Y_Elimina_Con_Cero()
    {
        var carrito = new CarritoService();
        carrito.Agregar(Libro(), 1);

        carrito.ActualizarCantidad(1, 4);
        Assert.Equal(4, carrito.CantidadTotal);

        carrito.ActualizarCantidad(1, 99); // excede existencia: se ignora
        Assert.Equal(4, carrito.CantidadTotal);

        carrito.ActualizarCantidad(1, 0);
        Assert.Empty(carrito.Items);
    }

    [Fact]
    public void Quitar_Y_Limpiar_Vacian_El_Carrito_Y_Notifican()
    {
        var carrito = new CarritoService();
        var cambios = 0;
        carrito.OnChange += () => cambios++;
        carrito.Agregar(Libro(1), 1);
        carrito.Agregar(Libro(2), 1);

        carrito.Quitar(1);
        Assert.Single(carrito.Items);

        carrito.Limpiar();
        Assert.Empty(carrito.Items);
        Assert.Equal(4, cambios);
    }
}

public class SesionServiceTests
{
    [Fact]
    public void Inicia_Sin_Sesion()
    {
        var sesion = new SesionService();

        Assert.False(sesion.EstaAutenticado);
        Assert.False(sesion.EsAdmin);
        Assert.Null(sesion.UsuarioActual);
    }

    [Fact]
    public void IniciarSesion_Reconoce_Admin_Y_Cliente()
    {
        var sesion = new SesionService();

        sesion.IniciarSesion(new Usuario { Rol = "Admin" });
        Assert.True(sesion.EstaAutenticado);
        Assert.True(sesion.EsAdmin);

        sesion.IniciarSesion(new Usuario { Rol = "Cliente" });
        Assert.True(sesion.EstaAutenticado);
        Assert.False(sesion.EsAdmin);
    }

    [Fact]
    public void CerrarSesion_Limpia_Usuario_Y_Notifica()
    {
        var sesion = new SesionService();
        var cambios = 0;
        sesion.OnChange += () => cambios++;
        sesion.IniciarSesion(new Usuario { Rol = "Admin" });

        sesion.CerrarSesion();

        Assert.False(sesion.EstaAutenticado);
        Assert.Equal(2, cambios);
    }
}

public class UiStateServiceTests
{
    [Fact]
    public void SetTitulo_Cambia_Y_Notifica_Solo_Si_Es_Distinto()
    {
        var ui = new UiStateService();
        var cambios = 0;
        ui.OnChange += () => cambios++;

        ui.SetTitulo("Pedidos");
        ui.SetTitulo("Pedidos");

        Assert.Equal("Pedidos", ui.TituloPagina);
        Assert.Equal(1, cambios);
    }

    [Fact]
    public void Drawer_Se_Abre_Y_Se_Cierra()
    {
        var ui = new UiStateService();

        ui.ToggleDrawer();
        Assert.True(ui.DrawerAbierto);

        ui.CerrarDrawer();
        Assert.False(ui.DrawerAbierto);
    }

    [Fact]
    public void Notificar_Muestra_El_Mensaje_Y_El_Tipo()
    {
        var ui = new UiStateService();

        ui.Notificar("Guardado", "error");

        Assert.True(ui.MostrarToast);
        Assert.Equal("Guardado", ui.MensajeToast);
        Assert.Equal("error", ui.TipoToast);
    }
}

public class DatosInicialesTests
{
    [Fact]
    public async Task Cada_Entidad_Tiene_Al_Menos_5_Registros_De_Prueba()
    {
        using var db = new TestDb(conSemilla: true);
        await using var c = db.CreateDbContext();

        Assert.True(c.Usuarios.Count(u => u.Rol == "Cliente") >= 5);
        Assert.True(c.Categorias.Count() >= 5);
        Assert.True(c.Editoras.Count() >= 5);
        Assert.True(c.Proveedores.Count() >= 5);
        Assert.True(c.MetodosPago.Count() >= 5);
        Assert.True(c.Libros.Count() >= 5);
        Assert.True(c.Entradas.Count() >= 5);
        Assert.True(c.Pedidos.Count() >= 5);
        Assert.True(c.EntradaDetalles.Count() >= 5);
        Assert.True(c.PedidoDetalles.Count() >= 5);
        await Task.CompletedTask;
    }

    [Fact]
    public async Task Los_Totales_Sembrados_Coinciden_Con_Sus_Detalles()
    {
        using var db = new TestDb(conSemilla: true);

        var entradas = await new EntradasService(db).Listar(e => e.EntradaId > 0);
        var pedidos = await new PedidosService(db).Listar(p => p.PedidoId > 0);

        Assert.All(entradas, e => Assert.Equal(e.Detalles.Sum(d => d.Cantidad * d.CostoUnitario), e.Total));
        Assert.All(pedidos, p => Assert.Equal(p.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario), p.Total));
    }
}
