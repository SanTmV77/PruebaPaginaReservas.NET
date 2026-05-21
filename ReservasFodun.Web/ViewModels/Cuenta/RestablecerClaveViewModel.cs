using System.ComponentModel.DataAnnotations;

namespace ReservasFodun.Web.ViewModels.Cuenta;

public class RestablecerClaveViewModel
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string Token { get; set; } = string.Empty;

    [Display(Name = "Pregunta secreta")]
    public string PreguntaSecreta { get; set; } = string.Empty;

    [Required(ErrorMessage = "Debe responder la pregunta secreta.")]
    [Display(Name = "Respuesta secreta")]
    public string RespuestaSecreta { get; set; } = string.Empty;

    [Required(ErrorMessage = "La nueva clave es obligatoria.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nueva clave")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Debe confirmar la nueva clave.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "La clave y la confirmacion no coinciden.")]
    [Display(Name = "Confirmar nueva clave")]
    public string ConfirmarPassword { get; set; } = string.Empty;
}
