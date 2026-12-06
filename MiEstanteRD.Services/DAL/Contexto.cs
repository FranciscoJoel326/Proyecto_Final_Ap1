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

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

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
            new Categoria { CategoriaId = 1, Nombre = "Novela" },
            new Categoria { CategoriaId = 2, Nombre = "Cuento" },
            new Categoria { CategoriaId = 3, Nombre = "Historia" },
            new Categoria { CategoriaId = 4, Nombre = "Ensayo" },
            new Categoria { CategoriaId = 5, Nombre = "Poesía" }
        );

        modelBuilder.Entity<Editora>().HasData(
            new Editora { EditoraId = 1, Nombre = "Vintage Español", Telefono = "809-222-1000", Pais = "Estados Unidos" },
            new Editora { EditoraId = 2, Nombre = "Plume", Telefono = "809-222-2000", Pais = "Estados Unidos" },
            new Editora { EditoraId = 3, Nombre = "Editorial Periférica", Telefono = "809-222-3000", Pais = "España" },
            new Editora { EditoraId = 4, Nombre = "Editorial Porrúa", Telefono = "809-222-4000", Pais = "México" },
            new Editora { EditoraId = 5, Nombre = "Penguin Random House Grupo Editorial", Telefono = "809-222-5000", Pais = "España" },
            new Editora { EditoraId = 6, Nombre = "Edición dominicana", Telefono = "809-222-6000", Pais = "República Dominicana" },
            new Editora { EditoraId = 7, Nombre = "Editora Taller", Telefono = "809-222-7000", Pais = "República Dominicana" },
            new Editora { EditoraId = 8, Nombre = "Taller del Éxito", Telefono = "809-222-8000", Pais = "República Dominicana" },
            new Editora { EditoraId = 9, Nombre = "Fundación José Antonio Caro", Telefono = "809-222-9000", Pais = "República Dominicana" }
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
            new Libro { LibroId = 1, Titulo = "La Mañosa", ISBN = "978-9993410249", Autor = "Juan Bosch", PrecioVenta = 950, Existencia = 14, CategoriaId = 1, EditoraId = 6, PortadaUrl = "/portadas/01-la-manosa.jpg", Sinopsis = "Novela de Juan Bosch ambientada en el campo dominicano de comienzos del siglo XX. Retrata la vida campesina y los conflictos sociales y políticos que atraviesan a sus personajes." },
            new Libro { LibroId = 2, Titulo = "Enriquillo", ISBN = "978-9684521827", Autor = "Manuel de Jesús Galván", PrecioVenta = 800, Existencia = 4, CategoriaId = 1, EditoraId = 4, PortadaUrl = "/portadas/02-enriquillo.jpg", Sinopsis = "Novela histórica sobre el cacique taíno Enriquillo, criado por frailes en La Española. Cuando los abusos de los encomenderos españoles se vuelven insoportables, encabeza una larga resistencia en las montañas del Bahoruco." },
            new Libro { LibroId = 3, Titulo = "La maravillosa vida breve de Óscar Wao", ISBN = "978-8483466094", Autor = "Junot Díaz", PrecioVenta = 1450, Existencia = 9, CategoriaId = 1, EditoraId = 5, PortadaUrl = "/portadas/03-la-maravillosa-vida-breve-de-oscar-wao.jpg", Sinopsis = "Óscar es un joven dominicano de Nueva Jersey, fanático de la ciencia ficción y del amor que nunca llega. Su historia se mezcla con la de su familia, marcada por la dictadura de Trujillo y por la maldición del fukú." },
            new Libro { LibroId = 4, Titulo = "Así es como la pierdes", ISBN = "978-0345805249", Autor = "Junot Díaz", PrecioVenta = 1350, Existencia = 3, CategoriaId = 2, EditoraId = 1, PortadaUrl = "/portadas/04-asi-es-como-la-pierdes.jpg", Sinopsis = "Colección de cuentos narrados en gran parte por Yunior, un joven dominicano en Estados Unidos. Hablan de amores, infidelidades, rupturas y de lo que cuesta dejar ir a alguien." },
            new Libro { LibroId = 5, Titulo = "En el tiempo de las mariposas", ISBN = "978-0452286863", Autor = "Julia Álvarez", PrecioVenta = 1300, Existencia = 7, CategoriaId = 1, EditoraId = 2, PortadaUrl = "/portadas/05-en-el-tiempo-de-las-mariposas.jpg", Sinopsis = "Basada en las hermanas Mirabal, la novela cuenta cómo Patria, Minerva, María Teresa y Dedé pasaron de la vida cotidiana a enfrentarse a la dictadura de Trujillo, hasta su asesinato en 1960." },
            new Libro { LibroId = 6, Titulo = "De cómo las muchachas García perdieron el acento", ISBN = "978-1400096947", Autor = "Julia Álvarez", PrecioVenta = 1250, Existencia = 11, CategoriaId = 1, EditoraId = 1, PortadaUrl = "/portadas/06-de-como-las-muchachas-garcia-perdieron-el-acento.jpg", Sinopsis = "Cuatro hermanas García llegan a Nueva York tras huir de República Dominicana. La novela recorre su adaptación, su identidad y su pasado, retrocediendo en el tiempo hasta la infancia en la isla." },
            new Libro { LibroId = 7, Titulo = "La mucama de Omicunlé", ISBN = "978-8416291083", Autor = "Rita Indiana", PrecioVenta = 1500, Existencia = 12, CategoriaId = 1, EditoraId = 3, PortadaUrl = "/portadas/07-la-mucama-de-omicunle.jpg", Sinopsis = "Acilde trabaja como sirvienta en un Santo Domingo del futuro cercano, golpeado por la crisis ambiental. Su encuentro con una santera la lleva a un viaje entre épocas y a descubrir quién quiere ser." },
            new Libro { LibroId = 8, Titulo = "¡Yo!", ISBN = "978-0452281400", Autor = "Julia Álvarez", PrecioVenta = 1300, Existencia = 10, CategoriaId = 1, EditoraId = 2, PortadaUrl = "/portadas/08-yo.jpg", Sinopsis = "Yolanda García es una escritora dominicana en Estados Unidos. Cada capítulo lo cuenta alguien distinto de su entorno, y juntos arman el retrato de ella y de lo que significa escribir sobre los demás." },
            new Libro { LibroId = 9, Titulo = "Over", ISBN = "978-8484000006", Autor = "Ramón Marrero Aristy", PrecioVenta = 700, Existencia = 8, CategoriaId = 1, EditoraId = 7, PortadaUrl = "/portadas/09-over.jpg", Sinopsis = "Novela de denuncia sobre la vida de los trabajadores de los ingenios azucareros del este dominicano. Muestra la explotación y el sistema de deudas que atrapa a quienes cortan la caña." },
            new Libro { LibroId = 10, Titulo = "El masacre se pasa a pie", ISBN = "978-8484000181", Autor = "Freddy Prestol Castillo", PrecioVenta = 750, Existencia = 6, CategoriaId = 1, EditoraId = 7, PortadaUrl = "/portadas/10-el-masacre-se-pasa-a-pie.jpg", Sinopsis = "Relato testimonial sobre la matanza de haitianos ordenada por Trujillo en 1937 en la frontera. Recoge, desde la mirada del autor, el miedo y la violencia de aquellos días." },
            new Libro { LibroId = 11, Titulo = "Los que falsificaron la firma de Dios", ISBN = "978-8489539426", Autor = "Viriato Sención", PrecioVenta = 900, Existencia = 9, CategoriaId = 1, EditoraId = 8, PortadaUrl = "/portadas/11-los-que-falsificaron-la-firma-de-dios.jpg", Sinopsis = "Novela de Viriato Sención que retrata las tensiones sociales y políticas de la República Dominicana durante la era de Trujillo, a través de personajes marcados por el poder y el miedo." },
            new Libro { LibroId = 12, Titulo = "La isla al revés", ISBN = "978-8449993060", Autor = "Joaquín Balaguer", PrecioVenta = 1100, Existencia = 5, CategoriaId = 4, EditoraId = 9, PortadaUrl = "/portadas/12-la-isla-al-reves.jpg", Sinopsis = "Ensayo de Joaquín Balaguer sobre la isla de Santo Domingo y la relación entre República Dominicana y Haití. Expone su visión nacionalista sobre geografía, población e identidad." },
            new Libro { LibroId = 13, Titulo = "Hay un país en el mundo y otros poemas", ISBN = "978-8484002987", Autor = "Pedro Mir", PrecioVenta = 650, Existencia = 10, CategoriaId = 5, EditoraId = 7, PortadaUrl = "/portadas/13-hay-un-pais-en-el-mundo-y-otros-poemas.jpg", Sinopsis = "Poema extenso de Pedro Mir, canto a Santo Domingo y a su gente. Recorre el paisaje de la isla, denuncia la explotación del trabajo azucarero y el dominio extranjero." }
        );

        modelBuilder.Entity<Entrada>().HasData(
            new Entrada { EntradaId = 1, Fecha = new DateTime(2026, 10, 5), ProveedorId = 1, Observacion = "Reposición inicial", Total = 10750 },
            new Entrada { EntradaId = 2, Fecha = new DateTime(2026, 10, 12), ProveedorId = 2, Observacion = "Narrativa dominicana", Total = 4620 },
            new Entrada { EntradaId = 3, Fecha = new DateTime(2026, 10, 20), ProveedorId = 1, Observacion = "Autoras dominicanas", Total = 11600 },
            new Entrada { EntradaId = 4, Fecha = new DateTime(2026, 11, 3), ProveedorId = 3, Observacion = "Poesía y ensayo", Total = 5600 },
            new Entrada { EntradaId = 5, Fecha = new DateTime(2026, 11, 15), ProveedorId = 4, Observacion = "Reposición de novelas", Total = 5540 }
        );

        modelBuilder.Entity<EntradaDetalle>().HasData(
            new EntradaDetalle { EntradaDetalleId = 1, EntradaId = 1, LibroId = 1, Cantidad = 10, CostoUnitario = 600 },
            new EntradaDetalle { EntradaDetalleId = 2, EntradaId = 1, LibroId = 3, Cantidad = 5, CostoUnitario = 950 },
            new EntradaDetalle { EntradaDetalleId = 3, EntradaId = 2, LibroId = 9, Cantidad = 6, CostoUnitario = 450 },
            new EntradaDetalle { EntradaDetalleId = 4, EntradaId = 2, LibroId = 10, Cantidad = 4, CostoUnitario = 480 },
            new EntradaDetalle { EntradaDetalleId = 5, EntradaId = 3, LibroId = 5, Cantidad = 8, CostoUnitario = 850 },
            new EntradaDetalle { EntradaDetalleId = 6, EntradaId = 3, LibroId = 6, Cantidad = 6, CostoUnitario = 800 },
            new EntradaDetalle { EntradaDetalleId = 7, EntradaId = 4, LibroId = 13, Cantidad = 5, CostoUnitario = 420 },
            new EntradaDetalle { EntradaDetalleId = 8, EntradaId = 4, LibroId = 12, Cantidad = 5, CostoUnitario = 700 },
            new EntradaDetalle { EntradaDetalleId = 9, EntradaId = 5, LibroId = 7, Cantidad = 4, CostoUnitario = 950 },
            new EntradaDetalle { EntradaDetalleId = 10, EntradaId = 5, LibroId = 11, Cantidad = 3, CostoUnitario = 580 }
        );

        modelBuilder.Entity<Pedido>().HasData(
            new Pedido { PedidoId = 1, Fecha = new DateTime(2026, 11, 2), UsuarioId = 2, Estado = "Entregado", DireccionEntrega = "Calle Principal #10", MetodoPago = "Efectivo", Total = 2400 },
            new Pedido { PedidoId = 2, Fecha = new DateTime(2026, 11, 8), UsuarioId = 3, Estado = "Entregado", DireccionEntrega = "Av. Winston Churchill #45, Santo Domingo", MetodoPago = "Transferencia", Total = 2600 },
            new Pedido { PedidoId = 3, Fecha = new DateTime(2026, 11, 14), UsuarioId = 4, Estado = "En Proceso", DireccionEntrega = "Calle Duarte #12, Santiago", MetodoPago = "Tarjeta", Total = 2800 },
            new Pedido { PedidoId = 4, Fecha = new DateTime(2026, 11, 20), UsuarioId = 5, Estado = "Pendiente", DireccionEntrega = "Calle Mella #88, La Vega", MetodoPago = "Efectivo", Total = 1100 },
            new Pedido { PedidoId = 5, Fecha = new DateTime(2026, 11, 25), UsuarioId = 6, Estado = "Cancelado", DireccionEntrega = "Av. Independencia #300, Santo Domingo", MetodoPago = "Transferencia", Total = 1350 }
        );

        modelBuilder.Entity<PedidoDetalle>().HasData(
            new PedidoDetalle { PedidoDetalleId = 1, PedidoId = 1, LibroId = 1, Cantidad = 1, PrecioUnitario = 950 },
            new PedidoDetalle { PedidoDetalleId = 2, PedidoId = 1, LibroId = 3, Cantidad = 1, PrecioUnitario = 1450 },
            new PedidoDetalle { PedidoDetalleId = 3, PedidoId = 2, LibroId = 5, Cantidad = 2, PrecioUnitario = 1300 },
            new PedidoDetalle { PedidoDetalleId = 4, PedidoId = 3, LibroId = 7, Cantidad = 1, PrecioUnitario = 1500 },
            new PedidoDetalle { PedidoDetalleId = 5, PedidoId = 3, LibroId = 8, Cantidad = 1, PrecioUnitario = 1300 },
            new PedidoDetalle { PedidoDetalleId = 6, PedidoId = 4, LibroId = 12, Cantidad = 1, PrecioUnitario = 1100 },
            new PedidoDetalle { PedidoDetalleId = 7, PedidoId = 5, LibroId = 4, Cantidad = 1, PrecioUnitario = 1350 }
        );
    }
}