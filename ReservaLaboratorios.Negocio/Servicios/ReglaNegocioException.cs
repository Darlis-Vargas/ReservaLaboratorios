using System;
using System.Collections.Generic;
using System.Text;

namespace ReservaLaboratorios.Negocio.Servicios;

/// <summary>Error que se produce cuando una reserva incumple una regla de negocio.</summary>
public class ReglaNegocioException : Exception
{
    public ReglaNegocioException(string mensaje) : base(mensaje) { }
}