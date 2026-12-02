using System;
using System.Collections.Generic;
using System.Text;

namespace ReservaLaboratorios.Negocio.Interfaces;

/// <summary>Canal de envío de notificaciones.</summary>
public interface INotificacion
{
    string Enviar(string destinatario, string mensaje);
}