using MiEstanteRD.Components;
using MiEstanteRD.DAL;
using MiEstanteRD.Models;
using MiEstanteRD.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var conStr = builder.Configuration.GetConnectionString("ConStr");
builder.Services.AddDbContextFactory<Contexto>(o => o.UseSqlServer(conStr));

builder.Services.AddScoped<UsuariosService>();
builder.Services.AddScoped<CategoriasService>();
builder.Services.AddScoped<EditorasService>();
builder.Services.AddScoped<ProveedoresService>();
builder.Services.AddScoped<MetodosPagoService>();
builder.Services.AddScoped<LibrosService>();
builder.Services.AddScoped<EntradasService>();
builder.Services.AddScoped<PedidosService>();
builder.Services.AddScoped<SesionService>();
builder.Services.AddScoped<CarritoService>();
builder.Services.AddScoped<UiStateService>();

// Contratos IServicesResource: apuntan a la misma instancia de cada servicio
builder.Services.AddScoped<IServicesResource<Usuario>>(sp => sp.GetRequiredService<UsuariosService>());
builder.Services.AddScoped<IServicesResource<Categoria>>(sp => sp.GetRequiredService<CategoriasService>());
builder.Services.AddScoped<IServicesResource<Editora>>(sp => sp.GetRequiredService<EditorasService>());
builder.Services.AddScoped<IServicesResource<Proveedor>>(sp => sp.GetRequiredService<ProveedoresService>());
builder.Services.AddScoped<IServicesResource<MetodoPago>>(sp => sp.GetRequiredService<MetodosPagoService>());
builder.Services.AddScoped<IServicesResource<Libro>>(sp => sp.GetRequiredService<LibrosService>());
builder.Services.AddScoped<IServicesResource<Entrada>>(sp => sp.GetRequiredService<EntradasService>());
builder.Services.AddScoped<IServicesResource<Pedido, (bool Ok, string Mensaje)>>(sp => sp.GetRequiredService<PedidosService>());

var app = builder.Build();

Directory.CreateDirectory(Path.Combine(app.Environment.WebRootPath, "portadas"));

using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<Contexto>>();
    await using var db = await factory.CreateDbContextAsync();
    await db.Database.EnsureCreatedAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();