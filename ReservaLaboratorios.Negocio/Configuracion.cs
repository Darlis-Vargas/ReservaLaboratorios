using System;
using System.Collections.Generic;
using System.Text;


namespace ReservaLaboratorios.Negocio;

/// <summary>Configuración global del sistema (patrón Singleton).</summary>
public sealed class Configuracion
{
    private static Configuracion? instancia;
    private static readonly object candado = new();

    public string NombreInstituto { get; } = "Instituto Tecnológico de Las Américas (ITLA)";
    public TimeSpan HoraApertura { get; } = new(8, 0, 0);
    public TimeSpan HoraCierre { get; } = new(22, 0, 0);
    public TimeSpan DuracionMaxima { get; } = TimeSpan.FromHours(3);
    public string EncargadoLaboratorio { get; } = "Encargado de laboratorios";
    public string[] Laboratorios { get; } = { "Laboratorio 1", "Laboratorio 2", "Laboratorio 3" };

    private Configuracion() { }

    public static Configuracion Instancia
    {
        get
        {
            lock (candado)
            {
                instancia ??= new Configuracion();
                return instancia;
            }
        }
    }
}