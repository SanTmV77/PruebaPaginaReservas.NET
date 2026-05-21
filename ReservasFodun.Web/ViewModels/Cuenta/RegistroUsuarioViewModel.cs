using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ReservasFodun.Web.ViewModels.Cuenta;

public class RegistroUsuarioViewModel
{
    [Required(ErrorMessage = "El numero de documento es obligatorio.")]
    [Display(Name = "Nro Documento")]
    public string NumeroDocumento { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    public string Apellidos { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Nacimiento")]
    public DateTime? FechaNacimiento { get; set; }

    [Phone(ErrorMessage = "Ingrese un celular valido.")]
    public string? Celular { get; set; }

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingrese un correo valido.")]
    [Display(Name = "Direccion Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione un departamento.")]
    [Display(Name = "Departamento")]
    public int? DepartamentoId { get; set; }

    [Required(ErrorMessage = "Seleccione un municipio.")]
    [Display(Name = "Municipio")]
    public int? MunicipioId { get; set; }

    [Required(ErrorMessage = "El barrio es obligatorio.")]
    public string Barrio { get; set; } = string.Empty;

    [Required(ErrorMessage = "La direccion de residencia es obligatoria.")]
    [Display(Name = "Direccion Residencia")]
    public string Direccion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El telefono de residencia es obligatorio.")]
    [Display(Name = "Telefono Residencia")]
    public string TelefonoResidencia { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleccione una pregunta secreta.")]
    [Display(Name = "Pregunta Secreta")]
    public string PreguntaSecreta { get; set; } = string.Empty;

    [Required(ErrorMessage = "La respuesta secreta es obligatoria.")]
    [Display(Name = "Respuesta Secreta")]
    public string RespuestaSecreta { get; set; } = string.Empty;

    [Display(Name = "Autoriza envio de informacion al correo")]
    public bool AutorizaEnvioCorreo { get; set; }

    [Display(Name = "Autoriza envio de informacion al celular")]
    public bool AutorizaEnvioCelular { get; set; }

    [Required(ErrorMessage = "La clave es obligatoria.")]
    [DataType(DataType.Password)]
    [Display(Name = "Clave")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Debe confirmar la clave.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "La clave y la confirmacion no coinciden.")]
    [Display(Name = "Confirmar Clave")]
    public string ConfirmarPassword { get; set; } = string.Empty;

    public List<SelectListItem> Departamentos { get; set; } = new();

    public List<SelectListItem> Municipios { get; set; } = new();
}
