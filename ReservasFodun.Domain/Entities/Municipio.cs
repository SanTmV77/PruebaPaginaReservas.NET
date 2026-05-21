namespace ReservasFodun.Domain.Entities;

public class Municipio
{
    public int Id { get; set; }

    public int DepartamentoId { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? CodigoDane { get; set; }

    public bool Activo { get; set; } = true;

    public Departamento? Departamento { get; set; }
}
