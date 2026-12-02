using System;
using System.Collections.Generic;
using System.Text;

using ReservaLaboratorios.Negocio.Entidades;
using ReservaLaboratorios.Negocio.Interfaces;
using ReservaLaboratorios.Negocio.Notificaciones;
namespace ReservaLaboratorios.Negocio.Observadores;


/// <summary>Notifica al docente por el medio que prefiere.</summary>
public class ObservadorDocente : IObservadorReserva
{
    private readonly Action<string> salida;

    public ObservadorDocente(Action<string> salida) => this.salida = salida;

    public void Actualizar(Reserva reserva, string evento)
    {
        var canal = FabricaNotificaciones.Crear(reserva.Docente.Preferencia);
        var destino = reserva.Docente.Preferencia == TipoNotificacion.Correo
            ? reserva.Docente.Correo
            : reserva.Docente.Telefono;
        var mensaje = $"Su reserva #{reserva.Id} del {reserva.Laboratorio} " +
                      $"({reserva.Inicio:dd/MM/yyyy HH:mm}-{reserva.Fin:HH:mm}) fue {evento}.";
        salida(canal.Enviar(destino, mensaje));
    }
}
