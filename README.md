# Mi Estante RD

Sistema de gestión de librería y tienda en línea hecho con **Blazor Server (.NET 10) + Entity Framework Core + SQLite**.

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

La base de datos SQLite (`Data/MiEstanteRD.db`) se crea sola al iniciar, con datos reales de prueba.
**Si ya tenías una base de datos anterior, borra el archivo `Data/MiEstanteRD.db` para que se genere con los datos y reglas nuevas.**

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

> Nota: por ser un proyecto académico las claves se guardan en texto plano.
