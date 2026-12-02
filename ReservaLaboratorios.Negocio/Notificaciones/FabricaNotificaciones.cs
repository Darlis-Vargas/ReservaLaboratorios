using System;
using System.Collections.Generic;
using System.Text;
using ReservaLaboratorios.Negocio.Entidades;
using ReservaLaboratorios.Negocio.Interfaces;


namespace ReservaLaboratorios.Negocio.Notificaciones;

/// <summary>Crea el canal de notificación según la preferencia (patrón Factory).</summary>
public static class FabricaNotificaciones
{
    public static INotificacion Crear(TipoNotificacion tipo) => tipo switch
    {
        TipoNotificacion.Correo => new NotificacionCorreo(),
        TipoNotificacion.SMS => new NotificacionSMS(),
        _ => throw new ArgumentOutOfRangeException(nameof(tipo))
    };
}