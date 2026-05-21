using System.ComponentModel.DataAnnotations;

namespace ReservasFodun.Web.ViewModels.Cuenta;

public class LoginViewModel
{
    [Required(ErrorMessage = "El numero de documento es obligatorio.")]
    [Display(Name = "Nro Documento")]
    public string NumeroDocumento { get; set; } = string.Empty;

    [Required(ErrorMessage = "La clave es obligatoria.")]
    [DataType(DataType.Password)]
    [Display(Name = "Clave")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Recordarme")]
    public bool Recordarme { get; set; }

    public string? ReturnUrl { get; set; }
}
