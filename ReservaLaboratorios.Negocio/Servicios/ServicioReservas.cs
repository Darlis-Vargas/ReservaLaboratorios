using System;
using System.Collections.Generic;
using System.Text;
using ReservaLaboratorios.Negocio.Entidades;
using ReservaLaboratorios.Negocio.Interfaces;


namespace ReservaLaboratorios.Negocio.Servicios;

/// <summary>Gestiona las reservas y notifica a los observadores (sujeto del patrón Observer).</summary>
public class ServicioReservas
{
    private readonly IRepositorioReservas repositorio;
    private readonly ValidadorReservas validador;
    private readonly List<IObservadorReserva> observadores = new();

    public ServicioReservas(IRepositorioReservas repositorio)
    {
        this.repositorio = repositorio;
        validador = new ValidadorReservas(repositorio);
    }

    public void Suscribir(IObservadorReserva observador) => observadores.Add(observador);

    public void Desuscribir(IObservadorReserva observador) => observadores.Remove(observador);

    public Reserva Reservar(Reserva reserva)
    {
        validador.Validar(reserva);
        reserva.Estado = EstadoReserva.Confirmada;
        repositorio.Agregar(reserva);
        Notificar(reserva, "confirmada");
        return reserva;
    }

    public void Cancelar(int id)
    {
        var reserva = repositorio.ObtenerPorId(id)
            ?? throw new ReglaNegocioException($"No existe la reserva #{id}.");

        if (reserva.Estado == EstadoReserva.Cancelada)
            throw new ReglaNegocioException($"La reserva #{id} ya estaba cancelada.");

        reserva.Estado = EstadoReserva.Cancelada;
        repositorio.Actualizar(reserva);
        Notificar(reserva, "cancelada");
    }

    public IReadOnlyList<Reserva> ObtenerReservas() => repositorio.ObtenerTodas();

    private void Notificar(Reserva reserva, string evento)
    {
        foreach (var observador in observadores)
            observador.Actualizar(reserva, evento);
    }
}
