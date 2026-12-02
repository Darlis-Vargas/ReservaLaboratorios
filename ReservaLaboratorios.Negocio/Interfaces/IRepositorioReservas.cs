using System;
using System.Collections.Generic;
using System.Text;
using ReservaLaboratorios.Negocio.Entidades;


namespace ReservaLaboratorios.Negocio.Interfaces;

/// <summary>Contrato de almacenamiento de reservas.</summary>
public interface IRepositorioReservas
{
    void Agregar(Reserva reserva);
    void Actualizar(Reserva reserva);
    Reserva? ObtenerPorId(int id);
    IReadOnlyList<Reserva> ObtenerTodas();
}