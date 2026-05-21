using Microsoft.AspNetCore.Identity;
using ReservasFodun.Domain.Entities;

namespace ReservasFodun.Infrastructure.Identity;

public class UsuarioAplicacion : IdentityUser
{
    public string TipoDocumento { get; set; } = string.Empty;

    public string NumeroDocumento { get; set; } = string.Empty;

    public string Nombres { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public DateTime? FechaNacimiento { get; set; }

    public int? DepartamentoId { get; set; }

    public int? MunicipioId { get; set; }

    public string? Barrio { get; set; }

    public string? Direccion { get; set; }

    public string? TelefonoResidencia { get; set; }

    public string? NumeroAsociado { get; set; }

    public string? PreguntaSecreta { get; set; }

    public string? RespuestaSecreta { get; set; }

    public bool AutorizaEnvioCorreo { get; set; }

    public bool AutorizaEnvioCelular { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public Departamento? Departamento { get; set; }

    public Municipio? Municipio { get; set; }
}
