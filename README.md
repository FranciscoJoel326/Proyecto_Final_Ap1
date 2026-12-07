# Mi Estante RD

Sistema de gestión de librería y tienda en línea hecho con **Blazor Server (.NET 11) + Entity Framework Core + SQL Server**.

## Usuario y clave para revisar el proyecto

| Rol | Usuario (correo) | Clave |
|---|---|---|
| Administrador | `admin@miestanterd.com` | `123` |
| Cliente | `cliente@miestanterd.com` | `123` |

> Las demás cuentas de clientes de prueba (por ejemplo `mfpena@gmail.com`, `jcrodriguez@gmail.com`) también usan la clave `123`.

## Cómo ejecutarlo

```bash
cd MiEstanteRD
dotnet restore
dotnet build
dotnet run
```

La base de datos SQL Server (`MiEstanteRD`) se crea sola al iniciar, con datos reales de prueba. Por defecto usa **SQL Server LocalDB** (viene con Visual Studio); si usas otra instancia, cambia `ConnectionStrings:ConStr` en `MiEstanteRD/appsettings.json`.

## Estructura

| Proyecto | Contenido |
|---|---|
| `MiEstanteRD.Services` | Class library: `Models`, `DAL` (Contexto) y `Services`. Todos los servicios heredan de `IServicesResource`. Se nombra `<Proyecto>.Services`, igual que `INTECH.Services`. |
| `MiEstanteRD` | Blazor Server (interfaz). Referencia a `MiEstanteRD.Services`. |
| `MiEstanteRD.Tests` | Pruebas xUnit (usan SQLite en memoria). |

## Cómo ejecutar las pruebas

```bash
dotnet test
```

El proyecto `MiEstanteRD.Tests` (xUnit + SQLite en memoria) tiene pruebas de **cada clase de la carpeta Services**: Usuarios, Categorías, Editoras, Proveedores, Métodos de Pago, Libros, Entradas, Pedidos, Carrito, Sesión y UiState, además de una prueba que verifica que cada entidad tenga al menos 5 registros de prueba.

## Mini manual: qué hace el proyecto

### Tienda (cliente)
1. **Catálogo** (`/`): el cliente ve los libros, los busca y los agrega al carrito.
2. **Carrito**: valida la existencia disponible, pide dirección y método de pago, y confirma el pedido (queda *Pendiente* y descuenta el stock).
3. **Mis Pedidos**: historial de pedidos del cliente.
4. **Registro / Login**: cualquier persona puede crear su cuenta.

### Administración (rol Admin)
Son **8 registros**, cada uno con crear, modificar, eliminar y validaciones:

| # | Registro | Tipo | Ruta |
|---|---|---|---|
| 1 | Categorías | Simple | `/Admin/Categorias` |
| 2 | Editoras | Simple | `/Admin/Editoras` |
| 3 | Proveedores | Simple | `/Admin/Proveedores` |
| 4 | Métodos de Pago | Simple | `/Admin/MetodosPago` (menú ☰) |
| 5 | Clientes | Simple | `/Admin/Clientes` |
| 6 | Libros | Simple | `/Admin/Libros` |
| 7 | Entradas de inventario | Master / Detail | `/Admin/Entradas` |
| 8 | Pedidos | Master / Detail | `/Admin/Pedidos` |

**Master / Detail afectando una tercera tabla:**
- *Entradas* (encabezado) + *EntradaDetalles* (detalle) → **suman** la existencia en *Libros*. Al modificar se revierte y se reaplica; al eliminar se resta.
- *Pedidos* (encabezado) + *PedidoDetalles* (detalle) → **restan** la existencia en *Libros*. Al cancelar o eliminar un pedido el stock se devuelve.

### Validaciones principales
- Campos obligatorios, longitudes máximas, formato de correo y de teléfono.
- No se permiten nombres duplicados (categoría, editora, proveedor, método de pago), ISBN duplicado ni correo duplicado.
- No se puede eliminar un registro que otros usan (categoría/editora con libros, proveedor con entradas, cliente con pedidos, libro con movimientos, método de pago usado en pedidos, ni administradores); se muestra un mensaje.
- Stock insuficiente en pedidos y al revertir entradas.

### Consultas y filtros
Cada registro tiene su consulta (buscador). Las consultas de los registros que tienen fecha —**Entradas, Pedidos y Clientes (fecha de registro)**— filtran por **rango de fechas (Desde / Hasta)** combinado con los demás campos (proveedor, estado, cliente, texto).

### Reportes
Cada pantalla de consulta y cada registro master/detail tiene el botón **Imprimir reporte**. Genera una vista limpia con encabezado, fecha de generación y los filtros aplicados; desde el cuadro de impresión del navegador se puede guardar como PDF.

### Fechas
Todas las fechas se muestran en formato corto `dd/MM/yyyy`. (Los campos de fecha de los formularios usan el selector del navegador, que muestra el formato según la configuración regional del equipo.)

### Datos de prueba
Cada opción se entrega con al menos 5 entidades con datos reales: 5 clientes, 5 categorías, 5 editoras, 5 proveedores, 5 métodos de pago, 13 libros dominicanos con portada, 5 entradas (con detalle) y 5 pedidos (con detalle).

## Despliegue en Azure (App Service + Azure SQL)

1. **Runtime:** crea el App Service con **.NET 11** (ya disponible en Windows y Linux).
2. **Base de datos:** crea antes la base `MiEstanteRD` en Azure SQL y permite el acceso del App Service en el firewall del servidor. La app crea las tablas y los datos de prueba al iniciar.
3. **Cadena de conexión:** no la pongas en `appsettings.json`. En el App Service ve a *Environment variables > Connection strings*, crea una llamada `ConStr` de tipo `SQLAzure` con algo así:
   `Server=tcp:<servidor>.database.windows.net,1433;Initial Catalog=MiEstanteRD;User ID=<usuario>;Password=<clave>;Encrypt=True;TrustServerCertificate=False;MultipleActiveResultSets=True`
4. **Blazor Server:** activa **Web sockets** en *Configuration > General settings* y deja **Session affinity** encendido.
5. El `appsettings.json` conserva LocalDB solo para ejecutar en tu PC.
