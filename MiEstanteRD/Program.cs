using MiEstanteRD.Components;
using MiEstanteRD.DAL;
using MiEstanteRD.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var conStr = builder.Configuration.GetConnectionString("ConStr");
builder.Services.AddDbContextFactory<Contexto>(o => o.UseSqlite(conStr));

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

var app = builder.Build();

Directory.CreateDirectory(Path.Combine(app.Environment.ContentRootPath, "Data"));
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
