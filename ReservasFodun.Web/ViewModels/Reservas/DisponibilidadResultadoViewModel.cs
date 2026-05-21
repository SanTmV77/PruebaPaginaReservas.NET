namespace ReservasFodun.Web.ViewModels.Reservas;

public class DisponibilidadResultadoViewModel
{
    public int AlojamientoId { get; set; }

    public string NombreAlojamiento { get; set; } = string.Empty;

    public string TipoAlojamiento { get; set; } = string.Empty;

    public int Capacidad { get; set; }

    public int PersonasAdicionales { get; set; }

    public int CantidadHabitaciones { get; set; }

    public int SitioId { get; set; }

    public string NombreSede { get; set; } = string.Empty;

    public string Ciudad { get; set; } = string.Empty;
}
