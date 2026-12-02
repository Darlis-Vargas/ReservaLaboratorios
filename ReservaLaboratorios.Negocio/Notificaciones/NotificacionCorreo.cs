using System;
using System.Collections.Generic;
using System.Text;
using ReservaLaboratorios.Negocio.Interfaces;


namespace ReservaLaboratorios.Negocio.Notificaciones;

/// <summary>Envío simulado de notificaciones por correo electrónico.</summary>
public class NotificacionCorreo : INotificacion
{
    public string Enviar(string destinatario, string mensaje) =>
        $"[CORREO {DateTime.Now:HH:mm:ss}] Para {destinatario}: {mensaje}";
}