namespace ReservasFodun.Domain.Entities;

public class Alojamiento
{
    public int Id { get; set; }

    public int SitioId { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public string TipoAlojamiento { get; set; } = string.Empty;

    public int Capacidad { get; set; }

    public int CantidadHabitaciones { get; set; }

    public bool PermiteLavanderia { get; set; }

    public bool Activo { get; set; } = true;

    public Sitio? Sitio { get; set; }

    public ICollection<Tarifa> Tarifas { get; set; } = new List<Tarifa>();

    public ICollection<ReservaDetalle> ReservaDetalles { get; set; } = new List<ReservaDetalle>();
}
