using System.ComponentModel.DataAnnotations;

namespace ReservasFodun.Web.ViewModels.Cuenta;

public class RecuperarClaveViewModel
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo valido.")]
    [Display(Name = "Correo electronico")]
    public string Email { get; set; } = string.Empty;
}
