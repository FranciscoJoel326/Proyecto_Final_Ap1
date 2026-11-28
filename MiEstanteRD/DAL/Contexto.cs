using MiEstanteRD.Models;
using Microsoft.EntityFrameworkCore;

namespace MiEstanteRD.DAL;

public class Contexto(DbContextOptions<Contexto> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Editora> Editoras { get; set; }
    public DbSet<Proveedor> Proveedores { get; set; }
    public DbSet<MetodoPago> MetodosPago { get; set; }
    public DbSet<Libro> Libros { get; set; }
    public DbSet<Entrada> Entradas { get; set; }
    public DbSet<EntradaDetalle> EntradaDetalles { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<PedidoDetalle> PedidoDetalles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Integridad: no se puede borrar un registro que otros registros usan.
        modelBuilder.Entity<Libro>()
            .HasOne(l => l.Categoria).WithMany().HasForeignKey(l => l.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Libro>()
            .HasOne(l => l.Editora).WithMany().HasForeignKey(l => l.EditoraId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Entrada>()
            .HasOne(e => e.Proveedor).WithMany().HasForeignKey(e => e.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Pedido>()
            .HasOne(p => p.Usuario).WithMany().HasForeignKey(p => p.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<EntradaDetalle>()
            .HasOne(d => d.Libro).WithMany().HasForeignKey(d => d.LibroId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<PedidoDetalle>()
            .HasOne(d => d.Libro).WithMany().HasForeignKey(d => d.LibroId)
            .OnDelete(DeleteBehavior.Restrict);

        // El detalle sí se elimina junto con su encabezado.
        modelBuilder.Entity<Entrada>()
            .HasMany(e => e.Detalles).WithOne().HasForeignKey(d => d.EntradaId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Pedido>()
            .HasMany(p => p.Detalles).WithOne().HasForeignKey(d => d.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Usuario>().HasData(
            new Usuario { UsuarioId = 1, Nombre = "Administrador", Correo = "admin@miestanterd.com", Clave = "123", Telefono = "809-555-0001", Direccion = "Sede Principal", Rol = "Admin", FechaRegistro = new DateTime(2026, 1, 1) },
            new Usuario { UsuarioId = 2, Nombre = "Cliente Demo", Correo = "cliente@miestanterd.com", Clave = "123", Telefono = "809-555-0002", Direccion = "Calle Principal #10", Rol = "Cliente", FechaRegistro = new DateTime(2026, 1, 2) },
            new Usuario { UsuarioId = 3, Nombre = "María Fernanda Peña", Correo = "mfpena@gmail.com", Clave = "123", Telefono = "809-555-0103", Direccion = "Av. Winston Churchill #45, Santo Domingo", Rol = "Cliente", FechaRegistro = new DateTime(2026, 2, 10) },
            new Usuario { UsuarioId = 4, Nombre = "Juan Carlos Rodríguez", Correo = "jcrodriguez@gmail.com", Clave = "123", Telefono = "829-555-0104", Direccion = "Calle Duarte #12, Santiago", Rol = "Cliente", FechaRegistro = new DateTime(2026, 3, 15) },
            new Usuario { UsuarioId = 5, Nombre = "Ana Lucía Martínez", Correo = "analucia.martinez@gmail.com", Clave = "123", Telefono = "849-555-0105", Direccion = "Calle Mella #88, La Vega", Rol = "Cliente", FechaRegistro = new DateTime(2026, 5, 20) },
            new Usuario { UsuarioId = 6, Nombre = "Pedro Antonio Santos", Correo = "psantos@hotmail.com", Clave = "123", Telefono = "809-555-0106", Direccion = "Av. Independencia #300, Santo Domingo", Rol = "Cliente", FechaRegistro = new DateTime(2026, 8, 5) }
        );

        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { CategoriaId = 1, Nombre = "Ingeniería" },
            new Categoria { CategoriaId = 2, Nombre = "Programación" },
            new Categoria { CategoriaId = 3, Nombre = "Ficción" },
            new Categoria { CategoriaId = 4, Nombre = "Negocios" },
            new Categoria { CategoriaId = 5, Nombre = "Historia" }
        );

        modelBuilder.Entity<Editora>().HasData(
            new Editora { EditoraId = 1, Nombre = "Pearson", Telefono = "809-222-1000", Pais = "Estados Unidos" },
            new Editora { EditoraId = 2, Nombre = "O'Reilly Media", Telefono = "809-222-2000", Pais = "Estados Unidos" },
            new Editora { EditoraId = 3, Nombre = "Planeta", Telefono = "809-222-3000", Pais = "España" },
            new Editora { EditoraId = 4, Nombre = "McGraw-Hill", Telefono = "809-222-4000", Pais = "Estados Unidos" },
            new Editora { EditoraId = 5, Nombre = "Penguin Random House", Telefono = "809-222-5000", Pais = "Estados Unidos" }
        );

        modelBuilder.Entity<Proveedor>().HasData(
            new Proveedor { ProveedorId = 1, Nombre = "Distribuidora Nacional RD", Telefono = "809-333-1111", Correo = "ventas@dnrd.com", Direccion = "Santo Domingo" },
            new Proveedor { ProveedorId = 2, Nombre = "Libros del Caribe SRL", Telefono = "809-333-2222", Correo = "pedidos@libroscaribe.com", Direccion = "Santiago" },
            new Proveedor { ProveedorId = 3, Nombre = "Importadora Dominicana de Libros", Telefono = "809-333-3333", Correo = "compras@idlibros.com", Direccion = "Santo Domingo" },
            new Proveedor { ProveedorId = 4, Nombre = "Mayorista Librero La Vega", Telefono = "809-333-4444", Correo = "info@mlvega.com", Direccion = "La Vega" },
            new Proveedor { ProveedorId = 5, Nombre = "Caribe Books Import", Telefono = "809-333-5555", Correo = "ventas@caribebooks.com", Direccion = "San Pedro de Macorís" }
        );

        modelBuilder.Entity<MetodoPago>().HasData(
            new MetodoPago { MetodoPagoId = 1, Nombre = "Efectivo", Descripcion = "Pago en efectivo contra entrega" },
            new MetodoPago { MetodoPagoId = 2, Nombre = "Transferencia", Descripcion = "Transferencia bancaria" },
            new MetodoPago { MetodoPagoId = 3, Nombre = "Tarjeta", Descripcion = "Tarjeta de crédito o débito" },
            new MetodoPago { MetodoPagoId = 4, Nombre = "Cheque", Descripcion = "Cheque a nombre de Mi Estante RD" },
            new MetodoPago { MetodoPagoId = 5, Nombre = "Depósito", Descripcion = "Depósito a cuenta bancaria" }
        );

        modelBuilder.Entity<Libro>().HasData(
            new Libro { LibroId = 1, Titulo = "Clean Code", ISBN = "978-0132350884", Autor = "Robert C. Martin", PrecioVenta = 1850, Existencia = 14, CategoriaId = 2, EditoraId = 1 },
            new Libro { LibroId = 2, Titulo = "Ingeniería de Software", ISBN = "978-6071503145", Autor = "Ian Sommerville", PrecioVenta = 2200, Existencia = 4, CategoriaId = 1, EditoraId = 1 },
            new Libro { LibroId = 3, Titulo = "C# 12 in a Nutshell", ISBN = "978-1098147440", Autor = "Joseph Albahari", PrecioVenta = 2450, Existencia = 9, CategoriaId = 2, EditoraId = 2 },
            new Libro { LibroId = 4, Titulo = "El Arte de la Estrategia", ISBN = "978-8498750492", Autor = "Avinash Dixit", PrecioVenta = 1350, Existencia = 3, CategoriaId = 4, EditoraId = 3 },
            new Libro { LibroId = 5, Titulo = "Patrones de Diseño", ISBN = "978-0201633610", Autor = "Erich Gamma", PrecioVenta = 2600, Existencia = 7, CategoriaId = 2, EditoraId = 1 },
            new Libro { LibroId = 6, Titulo = "Cien Años de Soledad", ISBN = "978-0307474728", Autor = "Gabriel García Márquez", PrecioVenta = 1500, Existencia = 11, CategoriaId = 3, EditoraId = 5 },
            new Libro { LibroId = 7, Titulo = "Padre Rico, Padre Pobre", ISBN = "978-1612680194", Autor = "Robert Kiyosaki", PrecioVenta = 1100, Existencia = 12, CategoriaId = 4, EditoraId = 5 },
            new Libro { LibroId = 8, Titulo = "Sapiens: De animales a dioses", ISBN = "978-0062316097", Autor = "Yuval Noah Harari", PrecioVenta = 1750, Existencia = 10, CategoriaId = 5, EditoraId = 5 }
        );

        modelBuilder.Entity<Entrada>().HasData(
            new Entrada { EntradaId = 1, Fecha = new DateTime(2026, 10, 5), ProveedorId = 1, Observacion = "Reposición inicial", Total = 21000 },
            new Entrada { EntradaId = 2, Fecha = new DateTime(2026, 10, 12), ProveedorId = 2, Observacion = "Libros técnicos", Total = 17600 },
            new Entrada { EntradaId = 3, Fecha = new DateTime(2026, 10, 20), ProveedorId = 1, Observacion = "Novelas y negocios", Total = 13800 },
            new Entrada { EntradaId = 4, Fecha = new DateTime(2026, 11, 3), ProveedorId = 3, Observacion = "Historia y estrategia", Total = 11700 },
            new Entrada { EntradaId = 5, Fecha = new DateTime(2026, 11, 15), ProveedorId = 4, Observacion = "Reposición de programación", Total = 10550 }
        );

        modelBuilder.Entity<EntradaDetalle>().HasData(
            new EntradaDetalle { EntradaDetalleId = 1, EntradaId = 1, LibroId = 1, Cantidad = 10, CostoUnitario = 1200 },
            new EntradaDetalle { EntradaDetalleId = 2, EntradaId = 1, LibroId = 3, Cantidad = 5, CostoUnitario = 1800 },
            new EntradaDetalle { EntradaDetalleId = 3, EntradaId = 2, LibroId = 2, Cantidad = 6, CostoUnitario = 1600 },
            new EntradaDetalle { EntradaDetalleId = 4, EntradaId = 2, LibroId = 5, Cantidad = 4, CostoUnitario = 2000 },
            new EntradaDetalle { EntradaDetalleId = 5, EntradaId = 3, LibroId = 6, Cantidad = 8, CostoUnitario = 850 },
            new EntradaDetalle { EntradaDetalleId = 6, EntradaId = 3, LibroId = 7, Cantidad = 10, CostoUnitario = 700 },
            new EntradaDetalle { EntradaDetalleId = 7, EntradaId = 4, LibroId = 8, Cantidad = 6, CostoUnitario = 1200 },
            new EntradaDetalle { EntradaDetalleId = 8, EntradaId = 4, LibroId = 4, Cantidad = 5, CostoUnitario = 900 },
            new EntradaDetalle { EntradaDetalleId = 9, EntradaId = 5, LibroId = 1, Cantidad = 4, CostoUnitario = 1250 },
            new EntradaDetalle { EntradaDetalleId = 10, EntradaId = 5, LibroId = 3, Cantidad = 3, CostoUnitario = 1850 }
        );

        modelBuilder.Entity<Pedido>().HasData(
            new Pedido { PedidoId = 1, Fecha = new DateTime(2026, 11, 2), UsuarioId = 2, Estado = "Entregado", DireccionEntrega = "Calle Principal #10", MetodoPago = "Efectivo", Total = 4300 },
            new Pedido { PedidoId = 2, Fecha = new DateTime(2026, 11, 8), UsuarioId = 3, Estado = "Entregado", DireccionEntrega = "Av. Winston Churchill #45, Santo Domingo", MetodoPago = "Transferencia", Total = 3000 },
            new Pedido { PedidoId = 3, Fecha = new DateTime(2026, 11, 14), UsuarioId = 4, Estado = "En Proceso", DireccionEntrega = "Calle Duarte #12, Santiago", MetodoPago = "Tarjeta", Total = 2850 },
            new Pedido { PedidoId = 4, Fecha = new DateTime(2026, 11, 20), UsuarioId = 5, Estado = "Pendiente", DireccionEntrega = "Calle Mella #88, La Vega", MetodoPago = "Efectivo", Total = 2200 },
            new Pedido { PedidoId = 5, Fecha = new DateTime(2026, 11, 25), UsuarioId = 6, Estado = "Cancelado", DireccionEntrega = "Av. Independencia #300, Santo Domingo", MetodoPago = "Transferencia", Total = 2600 }
        );

        modelBuilder.Entity<PedidoDetalle>().HasData(
            new PedidoDetalle { PedidoDetalleId = 1, PedidoId = 1, LibroId = 1, Cantidad = 1, PrecioUnitario = 1850 },
            new PedidoDetalle { PedidoDetalleId = 2, PedidoId = 1, LibroId = 3, Cantidad = 1, PrecioUnitario = 2450 },
            new PedidoDetalle { PedidoDetalleId = 3, PedidoId = 2, LibroId = 6, Cantidad = 2, PrecioUnitario = 1500 },
            new PedidoDetalle { PedidoDetalleId = 4, PedidoId = 3, LibroId = 8, Cantidad = 1, PrecioUnitario = 1750 },
            new PedidoDetalle { PedidoDetalleId = 5, PedidoId = 3, LibroId = 7, Cantidad = 1, PrecioUnitario = 1100 },
            new PedidoDetalle { PedidoDetalleId = 6, PedidoId = 4, LibroId = 2, Cantidad = 1, PrecioUnitario = 2200 },
            new PedidoDetalle { PedidoDetalleId = 7, PedidoId = 5, LibroId = 5, Cantidad = 1, PrecioUnitario = 2600 }
        );
    }
}
