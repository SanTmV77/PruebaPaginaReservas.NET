namespace ReservasFodun.Domain.Entities;

public class Sitio
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public string TipoSitio { get; set; } = string.Empty;

    public string Ubicacion { get; set; } = string.Empty;

    public string? ImagenUrl { get; set; }

    public bool Activo { get; set; } = true;

    public ICollection<Alojamiento> Alojamientos { get; set; } = new List<Alojamiento>();

    public ICollection<Tarifa> Tarifas { get; set; } = new List<Tarifa>();

    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
