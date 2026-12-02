using ReservaLaboratorios.Datos;
using ReservaLaboratorios.Negocio.Servicios;

namespace ReservaLaboratorios.Presentacion;

internal static class Program
{
    /// <summary>Punto de entrada: conecta las capas e inicia la aplicación.</summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var repositorio = new RepositorioReservasMemoria();
        var servicio = new ServicioReservas(repositorio);

        Application.Run(new FormPrincipal(servicio));
    }
}