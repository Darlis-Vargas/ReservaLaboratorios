using System;
using System.Collections.Generic;
using System.Text;
using ReservaLaboratorios.Negocio.Entidades;
using ReservaLaboratorios.Negocio.Interfaces;


namespace ReservaLaboratorios.Negocio.Servicios;

/// <summary>Aplica las reglas de negocio a una reserva nueva.</summary>
public class ValidadorReservas
{
    private readonly IRepositorioReservas repositorio;

    public ValidadorReservas(IRepositorioReservas repositorio) => this.repositorio = repositorio;

    public void Validar(Reserva nueva)
    {
        var config = Configuracion.Instancia;

        if (string.IsNullOrWhiteSpace(nueva.Docente.Nombre))
            throw new ReglaNegocioException("Debe indicar el nombre del docente.");

        if (nueva.Docente.Preferencia == TipoNotificacion.Correo && string.IsNullOrWhiteSpace(nueva.Docente.Correo))
            throw new ReglaNegocioException("Debe indicar el correo del docente para enviarle la notificación.");

        if (nueva.Docente.Preferencia == TipoNotificacion.SMS && string.IsNullOrWhiteSpace(nueva.Docente.Telefono))
            throw new ReglaNegocioException("Debe indicar el teléfono del docente para enviarle la notificación por SMS.");

        if (nueva.Fin <= nueva.Inicio)
            throw new ReglaNegocioException("La hora de fin debe ser posterior a la hora de inicio.");

        if (nueva.Inicio.TimeOfDay < config.HoraApertura || nueva.Fin.TimeOfDay > config.HoraCierre)
            throw new ReglaNegocioException(
                $"Fuera de horario: los laboratorios abren de {config.HoraApertura:hh\\:mm} a {config.HoraCierre:hh\\:mm}.");

        if (nueva.Duracion > config.DuracionMaxima)
            throw new ReglaNegocioException(
                $"La reserva dura {nueva.Duracion.TotalHours:0.#} horas y el máximo es {config.DuracionMaxima.TotalHours} horas.");

        var choque = repositorio.ObtenerTodas().FirstOrDefault(r =>
            r.Estado == EstadoReserva.Confirmada &&
            r.Laboratorio == nueva.Laboratorio &&
            r.SeCruzaCon(nueva));

        if (choque is not null)
            throw new ReglaNegocioException(
                $"Choque de horario: el {choque.Laboratorio} ya está reservado de " +
                $"{choque.Inicio:HH:mm} a {choque.Fin:HH:mm} por {choque.Docente.Nombre}.");
    }
}