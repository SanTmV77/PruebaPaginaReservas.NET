namespace ReservasFodun.Domain.Entities;

public class Remitente
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string ServidorSmtp { get; set; } = string.Empty;

    public int Puerto { get; set; }

    public string UsuarioSmtp { get; set; } = string.Empty;

    public string ClaveSmtp { get; set; } = string.Empty;

    public bool UsarSsl { get; set; } = true;

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public DateTime? FechaActualizacion { get; set; }
}
