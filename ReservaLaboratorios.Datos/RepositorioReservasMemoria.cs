using ReservaLaboratorios.Negocio.Entidades;
using ReservaLaboratorios.Negocio.Interfaces;

namespace ReservaLaboratorios.Datos;

/// <summary>Almacena las reservas en memoria mientras la aplicación está abierta.</summary>
public class RepositorioReservasMemoria : IRepositorioReservas
{
    private readonly List<Reserva> reservas = new();
    private int siguienteId = 1;

    public void Agregar(Reserva reserva)
    {
        reserva.Id = siguienteId++;
        reservas.Add(reserva);
    }

    public void Actualizar(Reserva reserva)
    {
        var indice = reservas.FindIndex(r => r.Id == reserva.Id);
        if (indice >= 0) reservas[indice] = reserva;
    }

    public Reserva? ObtenerPorId(int id) => reservas.FirstOrDefault(r => r.Id == id);

    public IReadOnlyList<Reserva> ObtenerTodas() => reservas.OrderBy(r => r.Inicio).ToList();
}