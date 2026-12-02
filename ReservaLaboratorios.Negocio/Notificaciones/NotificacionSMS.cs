using System;
using System.Collections.Generic;
using System.Text;
using ReservaLaboratorios.Negocio.Interfaces;


namespace ReservaLaboratorios.Negocio.Notificaciones;

/// <summary>Envío simulado de notificaciones por mensaje de texto.</summary>
public class NotificacionSMS : INotificacion
{
    public string Enviar(string destinatario, string mensaje) =>
        $"[SMS {DateTime.Now:HH:mm:ss}] Para {destinatario}: {mensaje}";
}