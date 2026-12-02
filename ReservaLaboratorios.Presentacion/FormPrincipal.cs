using ReservaLaboratorios.Negocio;
using ReservaLaboratorios.Negocio.Entidades;
using ReservaLaboratorios.Negocio.Notificaciones;
using ReservaLaboratorios.Negocio.Observadores;
using ReservaLaboratorios.Negocio.Servicios;

namespace ReservaLaboratorios.Presentacion;

/// <summary>Pantalla principal para registrar y cancelar reservas.</summary>
public class FormPrincipal : Form
{
    private readonly ServicioReservas servicio;

    private readonly TextBox txtDocente = new() { Width = 220 };
    private readonly TextBox txtCorreo = new() { Width = 220 };
    private readonly TextBox txtTelefono = new() { Width = 220 };
    private readonly ComboBox cmbPreferencia = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cmbLaboratorio = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker dtpFecha = new() { Width = 220, Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker dtpInicio = CrearSelectorHora(9);
    private readonly DateTimePicker dtpFin = CrearSelectorHora(11);
    private readonly Label lblEstado = new() { AutoSize = false, Width = 330, Height = 60 };
    private readonly DataGridView dgvReservas = new();
    private readonly ListBox lstNotificaciones = new();

    public FormPrincipal(ServicioReservas servicio)
    {
        this.servicio = servicio;

        // Observadores suscritos al servicio: docente y encargado del laboratorio
        servicio.Suscribir(new ObservadorDocente(MostrarNotificacion));
        servicio.Suscribir(new ObservadorEncargado(
            FabricaNotificaciones.Crear(TipoNotificacion.Correo), MostrarNotificacion));

        ConstruirPantalla();
        RefrescarReservas();
    }

    private void ConstruirPantalla()
    {
        var config = Configuracion.Instancia;
        var negrita = new Font("Segoe UI", 10.5f, FontStyle.Bold);

        SuspendLayout();
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Sistema de Reserva de Laboratorios";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1100, 640);
        Font = new Font("Segoe UI", 9.5f);

        var lblTitulo = new Label
        {
            Text = $"Reserva de Laboratorios · {config.NombreInstituto}",
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 15)
        };
        var lblReglas = new Label
        {
            Text = $"Horario: {config.HoraApertura:hh\\:mm} a {config.HoraCierre:hh\\:mm}   ·   " +
                   $"Duración máxima: {config.DuracionMaxima.TotalHours} horas",
            AutoSize = true,
            ForeColor = Color.DimGray,
            Location = new Point(22, 50)
        };

        // Formulario de nueva reserva
        var grpNueva = new GroupBox { Text = "Nueva reserva", Location = new Point(20, 85), Size = new Size(360, 420) };
        cmbPreferencia.Items.AddRange(new object[] { TipoNotificacion.Correo, TipoNotificacion.SMS });
        cmbPreferencia.SelectedIndex = 0;
        cmbLaboratorio.Items.AddRange(config.Laboratorios);
        cmbLaboratorio.SelectedIndex = 0;

        AgregarCampo(grpNueva, "Docente", txtDocente, 0);
        AgregarCampo(grpNueva, "Correo", txtCorreo, 1);
        AgregarCampo(grpNueva, "Teléfono", txtTelefono, 2);
        AgregarCampo(grpNueva, "Notificar por", cmbPreferencia, 3);
        AgregarCampo(grpNueva, "Laboratorio", cmbLaboratorio, 4);
        AgregarCampo(grpNueva, "Fecha", dtpFecha, 5);
        AgregarCampo(grpNueva, "Hora inicio", dtpInicio, 6);
        AgregarCampo(grpNueva, "Hora fin", dtpFin, 7);

        var btnReservar = new Button { Text = "Reservar", Location = new Point(120, 300), Size = new Size(220, 34) };
        btnReservar.Click += (_, _) => Reservar();
        lblEstado.Location = new Point(15, 345);
        grpNueva.Controls.Add(btnReservar);
        grpNueva.Controls.Add(lblEstado);

        // Tabla de reservas
        var lblReservas = new Label { Text = "Reservas", Font = negrita, AutoSize = true, Location = new Point(400, 85) };
        dgvReservas.Location = new Point(400, 110);
        dgvReservas.Size = new Size(680, 250);
        dgvReservas.ReadOnly = true;
        dgvReservas.AllowUserToAddRows = false;
        dgvReservas.RowHeadersVisible = false;
        dgvReservas.MultiSelect = false;
        dgvReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        var btnCancelar = new Button { Text = "Cancelar reserva seleccionada", Location = new Point(400, 368), Size = new Size(240, 32) };
        btnCancelar.Click += (_, _) => Cancelar();

        // Lista de notificaciones enviadas
        var lblNotificaciones = new Label { Text = "Notificaciones enviadas", Font = negrita, AutoSize = true, Location = new Point(400, 412) };
        lstNotificaciones.Location = new Point(400, 437);
        lstNotificaciones.Size = new Size(680, 185);
        lstNotificaciones.HorizontalScrollbar = true;

        Controls.AddRange(new Control[]
        {
            lblTitulo, lblReglas, grpNueva, lblReservas, dgvReservas,
            btnCancelar, lblNotificaciones, lstNotificaciones
        });
        ResumeLayout(false);
        PerformLayout();
    }

    private void Reservar()
    {
        var fecha = dtpFecha.Value.Date;
        var reserva = new Reserva
        {
            Laboratorio = cmbLaboratorio.Text,
            Docente = new Docente
            {
                Nombre = txtDocente.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Preferencia = (TipoNotificacion)cmbPreferencia.SelectedItem!
            },
            Inicio = fecha + dtpInicio.Value.TimeOfDay,
            Fin = fecha + dtpFin.Value.TimeOfDay
        };

        try
        {
            servicio.Reservar(reserva);
            MostrarEstado($"Reserva #{reserva.Id} confirmada.", Color.ForestGreen);
            RefrescarReservas();
            LimpiarDatosDocente();
        }
        catch (ReglaNegocioException ex)
        {
            MostrarEstado($"Reserva rechazada: {ex.Message}", Color.Firebrick);
            MessageBox.Show(ex.Message, "Reserva rechazada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void Cancelar()
    {
        if (dgvReservas.CurrentRow?.DataBoundItem is not FilaReserva fila)
        {
            MostrarEstado("Seleccione una reserva de la tabla.", Color.Firebrick);
            return;
        }

        try
        {
            servicio.Cancelar(fila.Id);
            MostrarEstado($"Reserva #{fila.Id} cancelada.", Color.DarkOrange);
            RefrescarReservas();
         
        }
        catch (ReglaNegocioException ex)
        {
            MostrarEstado(ex.Message, Color.Firebrick);
        }
    }

    private void RefrescarReservas()
    {
        dgvReservas.DataSource = servicio.ObtenerReservas()
     .Where(r => r.Estado == EstadoReserva.Confirmada)
     .Select(r => new FilaReserva(r.Id, r.Laboratorio, r.Docente.Nombre,
         r.Inicio.ToString("dd/MM/yyyy"), r.Inicio.ToString("HH:mm"),
                r.Fin.ToString("HH:mm"), r.Estado.ToString()))
            .ToList();
    }

    private void MostrarNotificacion(string mensaje) => lstNotificaciones.Items.Insert(0, mensaje);

    private void MostrarEstado(string mensaje, Color color)
    {
        lblEstado.Text = mensaje;
        lblEstado.ForeColor = color;
    }

    private void LimpiarDatosDocente()
    {
        txtDocente.Clear();
        txtCorreo.Clear();
        txtTelefono.Clear();
        txtDocente.Focus();
    }

    private static void AgregarCampo(Control contenedor, string etiqueta, Control control, int fila)
    {
        var y = 30 + fila * 33;
        contenedor.Controls.Add(new Label { Text = etiqueta, AutoSize = true, Location = new Point(15, y + 4) });
        control.Location = new Point(120, y);
        contenedor.Controls.Add(control);
    }

    private static DateTimePicker CrearSelectorHora(int hora) => new()
    {
        Width = 220,
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "HH:mm",
        ShowUpDown = true,
        Value = DateTime.Today.AddHours(hora)
    };

    /// <summary>Fila que se muestra en la tabla de reservas.</summary>
    public record FilaReserva(int Id, string Laboratorio, string Docente,
        string Fecha, string Inicio, string Fin, string Estado);
}