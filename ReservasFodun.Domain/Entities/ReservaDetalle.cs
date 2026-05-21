namespace ReservasFodun.Domain.Entities;

public class ReservaDetalle
{
    public int Id { get; set; }

    public int ReservaId { get; set; }

    public int AlojamientoId { get; set; }

    public decimal ValorNoche { get; set; }

    public int NumeroNoches { get; set; }

    public decimal Subtotal { get; set; }

    public string Moneda { get; set; } = "COP";

    public Reserva? Reserva { get; set; }

    public Alojamiento? Alojamiento { get; set; }
}
