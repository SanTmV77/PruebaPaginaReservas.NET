using ReservasFodun.Domain.Entities;
using ReservasFodun.Web.ViewModels.Reservas;

namespace ReservasFodun.Web.ViewModels.Home;

public class SedesApartamentosViewModel
{
    public List<Sitio> Sitios { get; set; } = new();

    public DisponibilidadViewModel Disponibilidad { get; set; } = new();
}
