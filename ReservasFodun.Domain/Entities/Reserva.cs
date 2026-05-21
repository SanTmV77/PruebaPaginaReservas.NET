namespace ReservasFodun.Domain.Entities;

public class Reserva
{
    public int Id { get; set; }

    public string UsuarioId { get; set; } = string.Empty;

    public int SitioId { get; set; }

    public DateTime FechaReserva { get; set; } = DateTime.Now;

    public DateTime FechaLlegada { get; set; }

    public DateTime FechaSalida { get; set; }

    public int NumeroPersonas { get; set; }

    public int NumeroHabitaciones { get; set; }

    public bool ServicioLavanderia { get; set; }

    public decimal ValorLavanderia { get; set; }

    public decimal ValorTotal { get; set; }

    public string Moneda { get; set; } = "COP";

    public string Estado { get; set; } = "Pendiente";

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public Sitio? Sitio { get; set; }

    public ICollection<ReservaDetalle> Detalles { get; set; } = new List<ReservaDetalle>();
}
