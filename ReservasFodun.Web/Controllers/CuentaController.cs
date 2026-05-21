using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ReservasFodun.Application.Interfaces;
using ReservasFodun.Infrastructure.Data;
using ReservasFodun.Infrastructure.Identity;
using ReservasFodun.Web.ViewModels.Cuenta;

namespace ReservasFodun.Web.Controllers;

public class CuentaController : Controller
{
    private readonly UserManager<UsuarioAplicacion> _userManager;
    private readonly SignInManager<UsuarioAplicacion> _signInManager;
    private readonly ApplicationDbContext _context;
    private readonly ServicioCorreo _servicioCorreo;

    public CuentaController(
        UserManager<UsuarioAplicacion> userManager,
        SignInManager<UsuarioAplicacion> signInManager,
        ApplicationDbContext context,
        ServicioCorreo servicioCorreo)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
        _servicioCorreo = servicioCorreo;
    }

    [HttpGet("/Cuenta/Registro")]
    public async Task<IActionResult> Registro()
    {
        var modelo = new RegistroUsuarioViewModel();
        await CargarListasRegistro(modelo);
        return View(modelo);
    }

    [HttpPost("/Cuenta/Registro")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registro(RegistroUsuarioViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            await CargarListasRegistro(modelo);
            return View(modelo);
        }

        var usuarioPorDocumento = await _userManager.FindByNameAsync(modelo.NumeroDocumento);
        if (usuarioPorDocumento is not null)
        {
            ModelState.AddModelError(nameof(modelo.NumeroDocumento), "Ya existe un usuario con este documento.");
            await CargarListasRegistro(modelo);
            return View(modelo);
        }

        var usuarioPorCorreo = await _userManager.FindByEmailAsync(modelo.Email);
        if (usuarioPorCorreo is not null)
        {
            ModelState.AddModelError(nameof(modelo.Email), "Ya existe un usuario con este correo.");
            await CargarListasRegistro(modelo);
            return View(modelo);
        }

        var usuario = new UsuarioAplicacion
        {
            UserName = modelo.NumeroDocumento,
            Email = modelo.Email,
            PhoneNumber = modelo.Celular,
            TipoDocumento = "CC",
            NumeroDocumento = modelo.NumeroDocumento,
            Nombres = modelo.Nombres,
            Apellidos = modelo.Apellidos,
            FechaNacimiento = modelo.FechaNacimiento,
            DepartamentoId = modelo.DepartamentoId,
            MunicipioId = modelo.MunicipioId,
            Barrio = modelo.Barrio,
            Direccion = modelo.Direccion,
            TelefonoResidencia = modelo.TelefonoResidencia,
            PreguntaSecreta = modelo.PreguntaSecreta,
            RespuestaSecreta = modelo.RespuestaSecreta,
            AutorizaEnvioCorreo = modelo.AutorizaEnvioCorreo,
            AutorizaEnvioCelular = modelo.AutorizaEnvioCelular,
            Activo = true,
            FechaRegistro = DateTime.Now
        };

        var resultado = await _userManager.CreateAsync(usuario, modelo.Password);
        if (resultado.Succeeded)
        {
            await _signInManager.SignInAsync(usuario, isPersistent: false);
            return Redirect("/Inicio");
        }

        foreach (var error in resultado.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        await CargarListasRegistro(modelo);
        return View(modelo);
    }

    [HttpGet("/Cuenta/Municipios-Por-Departamento")]
    public async Task<IActionResult> MunicipiosPorDepartamento(int departamentoId)
    {
        var municipios = await _context.Municipios
            .Where(m => m.DepartamentoId == departamentoId && m.Activo)
            .OrderBy(m => m.Nombre)
            .Select(m => new
            {
                id = m.Id,
                nombre = m.Nombre
            })
            .ToListAsync();

        return Json(municipios);
    }

    [HttpGet("/Cuenta/Ingreso")]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginViewModel
        {
            ReturnUrl = returnUrl
        });
    }

    [HttpPost("/Cuenta/Ingreso")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var resultado = await _signInManager.PasswordSignInAsync(
            modelo.NumeroDocumento,
            modelo.Password,
            modelo.Recordarme,
            lockoutOnFailure: false);

        if (resultado.Succeeded)
        {
            if (!string.IsNullOrWhiteSpace(modelo.ReturnUrl) && Url.IsLocalUrl(modelo.ReturnUrl))
            {
                return Redirect(modelo.ReturnUrl);
            }

            return Redirect("/Inicio");
        }

        ModelState.AddModelError(string.Empty, "Documento o clave incorrectos.");
        return View(modelo);
    }

    [HttpGet("/Cuenta/Recuperar-Clave")]
    public IActionResult RecuperarClave()
    {
        return View(new RecuperarClaveViewModel());
    }

    [HttpPost("/Cuenta/Recuperar-Clave")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RecuperarClave(RecuperarClaveViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var usuario = await _userManager.FindByEmailAsync(modelo.Email);
        if (usuario is null || !usuario.Activo)
        {
            return Redirect("/Cuenta/Confirmacion-Recuperar-Clave");
        }

        var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);
        var enlace = Url.Action(
            nameof(RestablecerClave),
            "Cuenta",
            new
            {
                userId = usuario.Id,
                token
            },
            Request.Scheme);

        var cuerpo = $@"
            <p>Hola {usuario.Nombres},</p>
            <p>Recibimos una solicitud para restablecer la clave de acceso al Sistema de Reservas.</p>
            <p>Para crear una nueva clave, ingrese al siguiente enlace:</p>
            <p><a href=""{enlace}"">Restablecer clave</a></p>
            <p>Si usted no realizo esta solicitud, puede ignorar este mensaje.</p>";

        await _servicioCorreo.EnviarCorreoAsync(usuario.Email!, "Recuperacion de clave - Sistema de Reservas", cuerpo);

        return Redirect("/Cuenta/Confirmacion-Recuperar-Clave");
    }

    [HttpGet("/Cuenta/Confirmacion-Recuperar-Clave")]
    public IActionResult ConfirmacionRecuperarClave()
    {
        return View();
    }

    [HttpGet("/Cuenta/Restablecer-Clave")]
    public async Task<IActionResult> RestablecerClave(string userId, string token)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
        {
            return Redirect("/Cuenta/Ingreso");
        }

        var usuario = await _userManager.FindByIdAsync(userId);
        if (usuario is null)
        {
            return Redirect("/Cuenta/Ingreso");
        }

        return View(new RestablecerClaveViewModel
        {
            UserId = userId,
            Token = token,
            PreguntaSecreta = usuario.PreguntaSecreta ?? "Pregunta secreta"
        });
    }

    [HttpPost("/Cuenta/Restablecer-Clave")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RestablecerClave(RestablecerClaveViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var usuario = await _userManager.FindByIdAsync(modelo.UserId);
        if (usuario is null)
        {
            return Redirect("/Cuenta/Ingreso");
        }

        modelo.PreguntaSecreta = usuario.PreguntaSecreta ?? "Pregunta secreta";

        if (!RespuestaSecretaValida(usuario.RespuestaSecreta, modelo.RespuestaSecreta))
        {
            ModelState.AddModelError(nameof(modelo.RespuestaSecreta), "La respuesta secreta no coincide con la registrada.");
            return View(modelo);
        }

        var resultado = await _userManager.ResetPasswordAsync(usuario, modelo.Token, modelo.Password);
        if (resultado.Succeeded)
        {
            TempData["Mensaje"] = "La clave fue actualizada correctamente. Ya puede iniciar sesion.";
            return Redirect("/Cuenta/Ingreso");
        }

        foreach (var error in resultado.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(modelo);
    }

    private static bool RespuestaSecretaValida(string? respuestaRegistrada, string respuestaIngresada)
    {
        if (string.IsNullOrWhiteSpace(respuestaRegistrada))
        {
            return false;
        }

        return string.Equals(
            respuestaRegistrada.Trim(),
            respuestaIngresada.Trim(),
            StringComparison.OrdinalIgnoreCase);
    }

    [HttpPost("/Cuenta/Cerrar-Sesion")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CerrarSesion()
    {
        await _signInManager.SignOutAsync();
        return Redirect("/Inicio");
    }

    [Authorize]
    [HttpGet("/Cuenta/Mis-Datos")]
    public async Task<IActionResult> MisDatos()
    {
        var usuario = await _userManager.GetUserAsync(User);
        if (usuario is null)
        {
            return Redirect("/Cuenta/Ingreso");
        }

        var modelo = new ModificarDatosViewModel
        {
            NumeroDocumento = usuario.NumeroDocumento,
            Nombres = usuario.Nombres,
            Apellidos = usuario.Apellidos,
            FechaNacimiento = usuario.FechaNacimiento,
            Celular = usuario.PhoneNumber,
            Email = usuario.Email ?? string.Empty,
            DepartamentoId = usuario.DepartamentoId,
            MunicipioId = usuario.MunicipioId,
            Barrio = usuario.Barrio ?? string.Empty,
            Direccion = usuario.Direccion ?? string.Empty,
            TelefonoResidencia = usuario.TelefonoResidencia ?? string.Empty,
            PreguntaSecreta = usuario.PreguntaSecreta ?? string.Empty,
            RespuestaSecreta = usuario.RespuestaSecreta ?? string.Empty,
            AutorizaEnvioCorreo = usuario.AutorizaEnvioCorreo,
            AutorizaEnvioCelular = usuario.AutorizaEnvioCelular
        };

        await CargarListasModificarDatos(modelo);
        return View(modelo);
    }

    [Authorize]
    [HttpPost("/Cuenta/Mis-Datos")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MisDatos(ModificarDatosViewModel modelo)
    {
        var usuario = await _userManager.GetUserAsync(User);
        if (usuario is null)
        {
            return Redirect("/Cuenta/Ingreso");
        }

        modelo.NumeroDocumento = usuario.NumeroDocumento;

        if (!ModelState.IsValid)
        {
            await CargarListasModificarDatos(modelo);
            return View(modelo);
        }

        var usuarioPorCorreo = await _userManager.FindByEmailAsync(modelo.Email);
        if (usuarioPorCorreo is not null && usuarioPorCorreo.Id != usuario.Id)
        {
            ModelState.AddModelError(nameof(modelo.Email), "Ya existe otro usuario con este correo.");
            await CargarListasModificarDatos(modelo);
            return View(modelo);
        }

        usuario.Nombres = modelo.Nombres;
        usuario.Apellidos = modelo.Apellidos;
        usuario.FechaNacimiento = modelo.FechaNacimiento;
        usuario.PhoneNumber = modelo.Celular;
        usuario.DepartamentoId = modelo.DepartamentoId;
        usuario.MunicipioId = modelo.MunicipioId;
        usuario.Barrio = modelo.Barrio;
        usuario.Direccion = modelo.Direccion;
        usuario.TelefonoResidencia = modelo.TelefonoResidencia;
        usuario.PreguntaSecreta = modelo.PreguntaSecreta;
        usuario.RespuestaSecreta = modelo.RespuestaSecreta;
        usuario.AutorizaEnvioCorreo = modelo.AutorizaEnvioCorreo;
        usuario.AutorizaEnvioCelular = modelo.AutorizaEnvioCelular;

        if (!string.Equals(usuario.Email, modelo.Email, StringComparison.OrdinalIgnoreCase))
        {
            var resultadoCorreo = await _userManager.SetEmailAsync(usuario, modelo.Email);
            if (!resultadoCorreo.Succeeded)
            {
                foreach (var error in resultadoCorreo.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                await CargarListasModificarDatos(modelo);
                return View(modelo);
            }
        }

        var resultado = await _userManager.UpdateAsync(usuario);
        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            await CargarListasModificarDatos(modelo);
            return View(modelo);
        }

        await _signInManager.RefreshSignInAsync(usuario);
        TempData["MensajeCuenta"] = "Los datos fueron actualizados correctamente.";
        return Redirect("/Cuenta/Mis-Datos");
    }

    private async Task CargarListasRegistro(RegistroUsuarioViewModel modelo)
    {
        modelo.Departamentos = await _context.Departamentos
            .Where(d => d.Activo)
            .OrderBy(d => d.Nombre)
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Nombre
            })
            .ToListAsync();

        if (modelo.DepartamentoId.HasValue)
        {
            modelo.Municipios = await _context.Municipios
                .Where(m => m.DepartamentoId == modelo.DepartamentoId.Value && m.Activo)
                .OrderBy(m => m.Nombre)
                .Select(m => new SelectListItem
                {
                    Value = m.Id.ToString(),
                    Text = m.Nombre
                })
                .ToListAsync();
        }
    }

    private async Task CargarListasModificarDatos(ModificarDatosViewModel modelo)
    {
        modelo.Departamentos = await _context.Departamentos
            .Where(d => d.Activo)
            .OrderBy(d => d.Nombre)
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Nombre
            })
            .ToListAsync();

        if (modelo.DepartamentoId.HasValue)
        {
            modelo.Municipios = await _context.Municipios
                .Where(m => m.DepartamentoId == modelo.DepartamentoId.Value && m.Activo)
                .OrderBy(m => m.Nombre)
                .Select(m => new SelectListItem
                {
                    Value = m.Id.ToString(),
                    Text = m.Nombre
                })
                .ToListAsync();
        }
    }
}
