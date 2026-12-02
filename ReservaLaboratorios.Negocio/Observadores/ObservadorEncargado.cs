using System;
using System.Collections.Generic;
using System.Text;

using ReservaLaboratorios.Negocio.Entidades;
using ReservaLaboratorios.Negocio.Interfaces;
namespace ReservaLaboratorios.Negocio.Observadores;


/// <summary>Notifica al encargado del laboratorio.</summary>
public class ObservadorEncargado : IObservadorReserva
{
    private readonly INotificacion canal;
    private readonly Action<string> salida;

    public ObservadorEncargado(INotificacion canal, Action<string> salida)
    {
        this.canal = canal;
        this.salida = salida;
    }

    public void Actualizar(Reserva reserva, string evento)
    {
        var mensaje = $"Reserva #{reserva.Id} {evento}: {reserva.Laboratorio}, " +
                      $"{reserva.Docente.Nombre}, {reserva.Inicio:dd/MM/yyyy HH:mm}-{reserva.Fin:HH:mm}.";
        salida(canal.Enviar(Configuracion.Instancia.EncargadoLaboratorio, mensaje));
    }
}