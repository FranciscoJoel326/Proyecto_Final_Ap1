using MiEstanteRD.Models;

namespace MiEstanteRD.Services;

public class SesionService : IServicesResource
{
    public Usuario? UsuarioActual { get; private set; }
    public bool EstaAutenticado => UsuarioActual != null;
    public bool EsAdmin => UsuarioActual?.Rol == "Admin";
    public event Action? OnChange;

    public void IniciarSesion(Usuario usuario)
    {
        UsuarioActual = usuario;
        OnChange?.Invoke();
    }

    public void CerrarSesion()
    {
        UsuarioActual = null;
        OnChange?.Invoke();
    }
}
