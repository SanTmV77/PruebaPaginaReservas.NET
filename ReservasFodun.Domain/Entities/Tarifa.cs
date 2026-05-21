namespace ReservasFodun.Domain.Entities;

public class Tarifa
{
    public int Id { get; set; }

    public int SitioId { get; set; }

    public int AlojamientoId { get; set; }

    public int TemporadaId { get; set; }

    public int NumeroPersonasDesde { get; set; }

    public int NumeroPersonasHasta { get; set; }

    public decimal ValorNoche { get; set; }

    public decimal ValorPersonaAdicional { get; set; }

    public string Moneda { get; set; } = "COP";

    public bool Activo { get; set; } = true;

    public Sitio? Sitio { get; set; }

    public Alojamiento? Alojamiento { get; set; }

    public Temporada? Temporada { get; set; }
}
