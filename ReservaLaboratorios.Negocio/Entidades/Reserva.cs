using System;
using System.Collections.Generic;
using System.Text;


namespace ReservaLaboratorios.Negocio.Entidades;

/// <summary>Reserva de un laboratorio en un rango de horas.</summary>
public class Reserva
{
    public int Id { get; set; }
    public string Laboratorio { get; set; } = string.Empty;
    public Docente Docente { get; set; } = new();
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public EstadoReserva Estado { get; set; } = EstadoReserva.Confirmada;

    public TimeSpan Duracion => Fin - Inicio;

    /// <summary>Indica si esta reserva se cruza en horario con otra.</summary>
    public bool SeCruzaCon(Reserva otra) => Inicio < otra.Fin && otra.Inicio < Fin;
}