namespace MiEstanteRD.Services;

public class UiStateService : IServicesResource
{
    public string TituloPagina { get; private set; } = "Dashboard";
    public bool DrawerAbierto { get; private set; }
    public string MensajeToast { get; private set; } = string.Empty;
    public string TipoToast { get; private set; } = "success";
    public bool MostrarToast { get; private set; }

    public event Action? OnChange;

    public void SetTitulo(string titulo)
    {
        if (TituloPagina != titulo)
        {
            TituloPagina = titulo;
            OnChange?.Invoke();
        }
    }

    public void ToggleDrawer()
    {
        DrawerAbierto = !DrawerAbierto;
        OnChange?.Invoke();
    }

    public void CerrarDrawer()
    {
        if (DrawerAbierto)
        {
            DrawerAbierto = false;
            OnChange?.Invoke();
        }
    }

    public async void Notificar(string mensaje, string tipo = "success")
    {
        MensajeToast = mensaje;
        TipoToast = tipo;
        MostrarToast = true;
        OnChange?.Invoke();

        await Task.Delay(3200);
        MostrarToast = false;
        OnChange?.Invoke();
    }
}
