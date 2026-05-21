namespace ReservasFodun.Web.ViewModels.Reservas;

public class EditarReservaViewModel
{
    public int ReservaId { get; set; }

    public int SitioId { get; set; }

    public int AlojamientoId { get; set; }

    public DateTime FechaLlegada { get; set; }

    public DateTime FechaSalida { get; set; }

    public int NumeroPersonas { get; set; }

    public int CapacidadMaxima { get; set; }

    public int NumeroHabitaciones { get; set; } = 1;

    public bool ServicioLavanderia { get; set; }

    public string NombreSede { get; set; } = string.Empty;

    public string Ciudad { get; set; } = string.Empty;

    public string NombreAlojamiento { get; set; } = string.Empty;

    public string TipoAlojamiento { get; set; } = string.Empty;

    public string Estado { get; set; } = string.Empty;

    public int NumeroNoches { get; set; }

    public int DiasOrdinarios { get; set; }

    public int DiasEspeciales { get; set; }

    public decimal ValorNoche { get; set; }

    public int PersonasAdicionales { get; set; }

    public decimal ValorPersonaAdicional { get; set; }

    public decimal ValorDiasOrdinarios { get; set; }

    public decimal ValorDiasEspeciales { get; set; }

    public decimal SubtotalAlojamiento { get; set; }

    public decimal SubtotalAdicionales { get; set; }

    public decimal ValorLavanderia { get; set; }

    public decimal ValorTotal { get; set; }

    public string Moneda { get; set; } = "COP";
}
