using System;
using System.Collections.Generic;
using System.Text;

namespace ReservaLaboratorios.Negocio.Entidades;

/// <summary>Docente que solicita la reserva de un laboratorio.</summary>
public class Docente
{
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public TipoNotificacion Preferencia { get; set; }
}