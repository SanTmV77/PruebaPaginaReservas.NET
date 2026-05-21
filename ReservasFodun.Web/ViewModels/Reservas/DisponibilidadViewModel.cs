using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ReservasFodun.Web.ViewModels.Reservas;

public class DisponibilidadViewModel
{
    [Display(Name = "Sede")]
    public int? SitioId { get; set; }

    [Required(ErrorMessage = "La fecha de llegada es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de llegada")]
    public DateTime? FechaLlegada { get; set; }

    [Required(ErrorMessage = "La fecha de salida es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de salida")]
    public DateTime? FechaSalida { get; set; }

    [Required(ErrorMessage = "El numero de personas es obligatorio.")]
    [Range(1, 100, ErrorMessage = "El numero de personas debe ser mayor que cero.")]
    [Display(Name = "Numero de personas")]
    public int? NumeroPersonas { get; set; }

    public List<SelectListItem> Sitios { get; set; } = new();

    public List<DisponibilidadResultadoViewModel> Resultados { get; set; } = new();
}
