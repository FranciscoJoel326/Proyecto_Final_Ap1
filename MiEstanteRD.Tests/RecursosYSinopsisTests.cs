using MiEstanteRD.Services;

namespace MiEstanteRD.Tests;

public class RecursosYSinopsisTests
{
    [Fact]
    public void TodosLosServiciosHeredanDeIServicesResource()
    {
        var servicios = typeof(IServicesResource).Assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith("Service"))
            .ToList();

        Assert.NotEmpty(servicios);
        Assert.All(servicios, t => Assert.True(typeof(IServicesResource).IsAssignableFrom(t), t.Name));
    }

    [Fact]
    public async Task LibrosDeLaSemilla_TienenSinopsis()
    {
        using var db = new TestDb(conSemilla: true);
        var libros = await new LibrosService(db).Listar(l => l.LibroId > 0);

        Assert.NotEmpty(libros);
        Assert.All(libros, l => Assert.False(string.IsNullOrWhiteSpace(l.Sinopsis), l.Titulo));
    }
}
