using System;
using System.Collections.Generic;
using System.Text;

using ReservaLaboratorios.Negocio.Entidades;

namespace ReservaLaboratorios.Negocio.Interfaces;

/// <summary>Recibe avisos cuando una reserva cambia (patrón Observer).</summary>
public interface IObservadorReserva
{
    void Actualizar(Reserva reserva, string evento);
}