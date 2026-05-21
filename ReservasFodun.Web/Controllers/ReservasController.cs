using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ReservasFodun.Domain.Entities;
using ReservasFodun.Infrastructure.Data;
using ReservasFodun.Infrastructure.Identity;
using ReservasFodun.Web.ViewModels.Reservas;

namespace ReservasFodun.Web.Controllers;

[Authorize]
public class ReservasController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<UsuarioAplicacion> _userManager;

    public ReservasController(ApplicationDbContext context, UserManager<UsuarioAplicacion> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet("/Reservas/Consultar-Disponibilidad")]
    public async Task<IActionResult> ConsultarDisponibilidad()
    {
        var modelo = new DisponibilidadViewModel
        {
            FechaLlegada = DateTime.Today,
            FechaSalida = DateTime.Today.AddDays(1),
            NumeroPersonas = 1
        };

        await CargarSitios(modelo);
        return View(modelo);
    }

    [HttpPost("/Reservas/Consultar-Disponibilidad")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConsultarDisponibilidad(DisponibilidadViewModel modelo)
    {
        if (modelo.FechaLlegada.HasValue && modelo.FechaSalida.HasValue && modelo.FechaLlegada >= modelo.FechaSalida)
        {
            ModelState.AddModelError(nameof(modelo.FechaSalida), "La fecha de salida debe ser mayor que la fecha de llegada.");
        }

        if (!ModelState.IsValid)
        {
            await CargarSitios(modelo);
            return View(modelo);
        }

        modelo.Resultados = await ConsultarHabitacionesDisponibles(modelo);
        await CargarSitios(modelo);

        return View(modelo);
    }

    private async Task CargarSitios(DisponibilidadViewModel modelo)
    {
        modelo.Sitios = await _context.Sitios
            .Where(s => s.Activo)
            .OrderBy(s => s.Nombre)
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = $"{s.Nombre} - {s.Ubicacion}"
            })
            .ToListAsync();
    }

    private async Task<List<DisponibilidadResultadoViewModel>> ConsultarHabitacionesDisponibles(DisponibilidadViewModel modelo)
    {
        var resultados = new List<DisponibilidadResultadoViewModel>();
        var conexion = _context.Database.GetDbConnection();

        await using var comando = conexion.CreateCommand();
        comando.CommandText = "dbo.sp_HabitacionesDisponiblesPorFechasYPersonas";
        comando.CommandType = CommandType.StoredProcedure;

        comando.Parameters.Add(new SqlParameter("@FechaLlegada", modelo.FechaLlegada!.Value.Date));
        comando.Parameters.Add(new SqlParameter("@FechaSalida", modelo.FechaSalida!.Value.Date));
        comando.Parameters.Add(new SqlParameter("@NumeroPersonas", modelo.NumeroPersonas!.Value));
        comando.Parameters.Add(new SqlParameter("@SitioId", modelo.SitioId.HasValue ? modelo.SitioId.Value : DBNull.Value));

        if (conexion.State != ConnectionState.Open)
        {
            await conexion.OpenAsync();
        }

        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
        {
            var capacidad = lector.GetInt32(lector.GetOrdinal("Capacidad"));

            resultados.Add(new DisponibilidadResultadoViewModel
            {
                AlojamientoId = lector.GetInt32(lector.GetOrdinal("AlojamientoId")),
                NombreAlojamiento = lector.GetString(lector.GetOrdinal("Alojamiento")),
                TipoAlojamiento = lector.GetString(lector.GetOrdinal("TipoAlojamiento")),
                Capacidad = capacidad,
                PersonasAdicionales = Math.Max(0, modelo.NumeroPersonas.Value - capacidad),
                CantidadHabitaciones = lector.GetInt32(lector.GetOrdinal("CantidadHabitaciones")),
                SitioId = lector.GetInt32(lector.GetOrdinal("SitioId")),
                NombreSede = lector.GetString(lector.GetOrdinal("Sitio")),
                Ciudad = lector.GetString(lector.GetOrdinal("Ubicacion"))
            });
        }

        return resultados;
    }

    [HttpPost("/Reservas/Confirmar-Reserva")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarReserva(
        int sitioId,
        int alojamientoId,
        DateTime fechaLlegada,
        DateTime fechaSalida,
        int numeroPersonas,
        bool servicioLavanderia = false)
    {
        if (fechaLlegada >= fechaSalida || numeroPersonas <= 0)
        {
            TempData["ErrorReserva"] = "Revise la fecha de llegada, la fecha de salida y el numero de personas.";
            return Redirect("/Fondo-XYZ");
        }

        var maximoPersonas = await ObtenerMaximoPersonasPermitido(alojamientoId);
        if (maximoPersonas.HasValue && numeroPersonas > maximoPersonas.Value)
        {
            var modeloCapacidad = await CrearModeloConfirmacionSinCalculo(
                sitioId,
                alojamientoId,
                fechaLlegada,
                fechaSalida,
                numeroPersonas,
                servicioLavanderia);

            ModelState.AddModelError(
                nameof(modeloCapacidad.NumeroPersonas),
                $"El alojamiento no permite esa cantidad de personas. El maximo permitido es {maximoPersonas.Value}.");

            return View(modeloCapacidad);
        }

        var disponible = await ConsultarHabitacionesDisponibles(new DisponibilidadViewModel
        {
            SitioId = sitioId,
            FechaLlegada = fechaLlegada,
            FechaSalida = fechaSalida,
            NumeroPersonas = numeroPersonas
        });

        if (!disponible.Any(d => d.AlojamientoId == alojamientoId))
        {
            TempData["ErrorReserva"] = "El alojamiento no esta disponible para las fechas o cantidad de personas indicadas.";
            return Redirect("/Fondo-XYZ");
        }

        var temporada = await ObtenerTemporada(fechaLlegada);
        if (temporada is null)
        {
            TempData["ErrorReserva"] = "No existe una temporada activa para la fecha seleccionada.";
            return Redirect("/Fondo-XYZ");
        }

        var modelo = await CalcularReserva(
            sitioId,
            alojamientoId,
            temporada.Id,
            fechaLlegada,
            fechaSalida,
            numeroPersonas,
            servicioLavanderia);

        return View(modelo);
    }

    [HttpPost("/Reservas/Guardar-Reserva")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarReserva(ConfirmarReservaViewModel modelo)
    {
        if (modelo.FechaLlegada >= modelo.FechaSalida || modelo.NumeroPersonas <= 0)
        {
            TempData["ErrorReserva"] = "Los datos de la reserva no son validos.";
            return Redirect("/Fondo-XYZ");
        }

        var usuario = await _userManager.GetUserAsync(User);
        if (usuario is null)
        {
            return Redirect("/Cuenta/Ingreso");
        }

        var maximoPersonas = await ObtenerMaximoPersonasPermitido(modelo.AlojamientoId);
        if (maximoPersonas.HasValue && modelo.NumeroPersonas > maximoPersonas.Value)
        {
            var modeloCapacidad = await CrearModeloConfirmacionSinCalculo(
                modelo.SitioId,
                modelo.AlojamientoId,
                modelo.FechaLlegada,
                modelo.FechaSalida,
                modelo.NumeroPersonas,
                modelo.ServicioLavanderia);

            ModelState.AddModelError(
                nameof(modeloCapacidad.NumeroPersonas),
                $"El alojamiento no permite esa cantidad de personas. El maximo permitido es {maximoPersonas.Value}.");

            return View(nameof(ConfirmarReserva), modeloCapacidad);
        }

        var disponible = await ConsultarHabitacionesDisponibles(new DisponibilidadViewModel
        {
            SitioId = modelo.SitioId,
            FechaLlegada = modelo.FechaLlegada,
            FechaSalida = modelo.FechaSalida,
            NumeroPersonas = modelo.NumeroPersonas
        });

        if (!disponible.Any(d => d.AlojamientoId == modelo.AlojamientoId))
        {
            TempData["ErrorReserva"] = "El alojamiento ya no esta disponible para las fechas seleccionadas.";
            return Redirect("/Fondo-XYZ");
        }

        var temporada = await ObtenerTemporada(modelo.FechaLlegada);
        if (temporada is null)
        {
            TempData["ErrorReserva"] = "No existe una temporada activa para la fecha seleccionada.";
            return Redirect("/Fondo-XYZ");
        }

        var calculo = await CalcularReserva(
            modelo.SitioId,
            modelo.AlojamientoId,
            temporada.Id,
            modelo.FechaLlegada,
            modelo.FechaSalida,
            modelo.NumeroPersonas,
            modelo.ServicioLavanderia);

        var reserva = new Reserva
        {
            UsuarioId = usuario.Id,
            SitioId = modelo.SitioId,
            FechaReserva = DateTime.Now,
            FechaLlegada = modelo.FechaLlegada,
            FechaSalida = modelo.FechaSalida,
            NumeroPersonas = modelo.NumeroPersonas,
            NumeroHabitaciones = calculo.NumeroHabitaciones,
            ServicioLavanderia = calculo.ServicioLavanderia,
            ValorLavanderia = calculo.ValorLavanderia,
            ValorTotal = calculo.ValorTotal,
            Moneda = calculo.Moneda,
            Estado = "Confirmada",
            FechaCreacion = DateTime.Now
        };

        reserva.Detalles.Add(new ReservaDetalle
        {
            AlojamientoId = modelo.AlojamientoId,
            ValorNoche = calculo.ValorNoche,
            NumeroNoches = calculo.NumeroNoches,
            Subtotal = calculo.SubtotalAlojamiento + calculo.SubtotalAdicionales,
            Moneda = calculo.Moneda
        });

        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync();

        TempData["MensajeReserva"] = "La reserva fue registrada correctamente.";
        return Redirect("/Reservas/Mis-Reservas");
    }

    [HttpGet("/Reservas/Mis-Reservas")]
    public async Task<IActionResult> MisReservas()
    {
        var usuario = await _userManager.GetUserAsync(User);
        if (usuario is null)
        {
            return Redirect("/Cuenta/Ingreso");
        }

        var reservas = await _context.Reservas
            .Include(r => r.Sitio)
            .Include(r => r.Detalles)
                .ThenInclude(d => d.Alojamiento)
            .Where(r => r.UsuarioId == usuario.Id)
            .OrderByDescending(r => r.FechaReserva)
            .ToListAsync();

        return View(reservas);
    }

    [HttpGet("/Reservas/Editar-Reserva/{id:int}")]
    public async Task<IActionResult> EditarReserva(int id)
    {
        var usuario = await _userManager.GetUserAsync(User);
        if (usuario is null)
        {
            return Redirect("/Cuenta/Ingreso");
        }

        var reserva = await ObtenerReservaUsuario(id, usuario.Id);
        if (reserva is null)
        {
            return Redirect("/Reservas/Mis-Reservas");
        }

        if (reserva.Estado == "Cancelada")
        {
            TempData["ErrorReserva"] = "No es posible editar una reserva cancelada.";
            return Redirect("/Reservas/Mis-Reservas");
        }

        var modelo = await CrearModeloEdicion(reserva);
        return View(modelo);
    }

    [HttpPost("/Reservas/Editar-Reserva")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarReserva(EditarReservaViewModel modelo)
    {
        var usuario = await _userManager.GetUserAsync(User);
        if (usuario is null)
        {
            return Redirect("/Cuenta/Ingreso");
        }

        var reserva = await ObtenerReservaUsuario(modelo.ReservaId, usuario.Id);
        if (reserva is null)
        {
            return Redirect("/Reservas/Mis-Reservas");
        }

        var modeloValidado = await ValidarYCalcularEdicion(reserva, modelo);
        return View(modeloValidado);
    }

    [HttpPost("/Reservas/Actualizar-Reserva")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActualizarReserva(EditarReservaViewModel modelo)
    {
        var usuario = await _userManager.GetUserAsync(User);
        if (usuario is null)
        {
            return Redirect("/Cuenta/Ingreso");
        }

        var reserva = await ObtenerReservaUsuario(modelo.ReservaId, usuario.Id);
        if (reserva is null)
        {
            return Redirect("/Reservas/Mis-Reservas");
        }

        if (reserva.Estado == "Cancelada")
        {
            TempData["ErrorReserva"] = "No es posible actualizar una reserva cancelada.";
            return Redirect("/Reservas/Mis-Reservas");
        }

        var modeloValidado = await ValidarYCalcularEdicion(reserva, modelo);
        if (!ModelState.IsValid)
        {
            return View(nameof(EditarReserva), modeloValidado);
        }

        var detalle = reserva.Detalles.First();

        reserva.FechaLlegada = modeloValidado.FechaLlegada;
        reserva.FechaSalida = modeloValidado.FechaSalida;
        reserva.NumeroPersonas = modeloValidado.NumeroPersonas;
        reserva.NumeroHabitaciones = modeloValidado.NumeroHabitaciones;
        reserva.ServicioLavanderia = modeloValidado.ServicioLavanderia;
        reserva.ValorLavanderia = modeloValidado.ValorLavanderia;
        reserva.ValorTotal = modeloValidado.ValorTotal;
        reserva.Moneda = modeloValidado.Moneda;
        reserva.Estado = "Confirmada";

        detalle.ValorNoche = modeloValidado.ValorNoche;
        detalle.NumeroNoches = modeloValidado.NumeroNoches;
        detalle.Subtotal = modeloValidado.SubtotalAlojamiento + modeloValidado.SubtotalAdicionales;
        detalle.Moneda = modeloValidado.Moneda;

        await _context.SaveChangesAsync();

        TempData["MensajeReserva"] = "La reserva fue actualizada correctamente.";
        return Redirect("/Reservas/Mis-Reservas");
    }

    [HttpPost("/Reservas/Cancelar-Reserva/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelarReserva(int id)
    {
        var usuario = await _userManager.GetUserAsync(User);
        if (usuario is null)
        {
            return Redirect("/Cuenta/Ingreso");
        }

        var reserva = await ObtenerReservaUsuario(id, usuario.Id);
        if (reserva is null)
        {
            return Redirect("/Reservas/Mis-Reservas");
        }

        reserva.Estado = "Cancelada";
        await _context.SaveChangesAsync();

        TempData["MensajeReserva"] = "La reserva fue cancelada correctamente.";
        return Redirect("/Reservas/Mis-Reservas");
    }

    private async Task<Temporada?> ObtenerTemporada(DateTime fechaLlegada)
    {
        return await _context.Temporadas
            .Where(t => t.Activo && t.FechaInicio <= fechaLlegada && t.FechaFin >= fechaLlegada)
            .OrderByDescending(t => t.EsAlta)
            .FirstOrDefaultAsync();
    }

    private async Task<ConfirmarReservaViewModel> CalcularReserva(
        int sitioId,
        int alojamientoId,
        int temporadaId,
        DateTime fechaLlegada,
        DateTime fechaSalida,
        int numeroPersonas,
        bool servicioLavanderia)
    {
        var alojamiento = await _context.Alojamientos
            .Include(a => a.Sitio)
            .FirstAsync(a => a.Id == alojamientoId);

        var modelo = new ConfirmarReservaViewModel
        {
            SitioId = sitioId,
            AlojamientoId = alojamientoId,
            TemporadaId = temporadaId,
            FechaLlegada = fechaLlegada.Date,
            FechaSalida = fechaSalida.Date,
            NumeroPersonas = numeroPersonas,
            CapacidadMaxima = await ObtenerMaximoPersonasPermitido(alojamientoId) ?? alojamiento.Capacidad,
            NumeroHabitaciones = 1,
            ServicioLavanderia = servicioLavanderia,
            NombreSede = alojamiento.Sitio?.Nombre ?? string.Empty,
            Ciudad = alojamiento.Sitio?.Ubicacion ?? string.Empty,
            NombreAlojamiento = alojamiento.Nombre,
            TipoAlojamiento = alojamiento.TipoAlojamiento
        };

        var conexion = _context.Database.GetDbConnection();
        await using var comando = conexion.CreateCommand();
        comando.CommandText = "dbo.sp_CalcularValorReserva";
        comando.CommandType = CommandType.StoredProcedure;

        comando.Parameters.Add(new SqlParameter("@SitioId", sitioId));
        comando.Parameters.Add(new SqlParameter("@NumeroHabitaciones", modelo.NumeroHabitaciones));
        comando.Parameters.Add(new SqlParameter("@NumeroPersonas", numeroPersonas));
        comando.Parameters.Add(new SqlParameter("@AlojamientoId", alojamientoId));
        comando.Parameters.Add(new SqlParameter("@TemporadaId", temporadaId));
        comando.Parameters.Add(new SqlParameter("@FechaLlegada", fechaLlegada.Date));
        comando.Parameters.Add(new SqlParameter("@FechaSalida", fechaSalida.Date));
        comando.Parameters.Add(new SqlParameter("@ServicioLavanderia", servicioLavanderia));

        if (conexion.State != ConnectionState.Open)
        {
            await conexion.OpenAsync();
        }

        await using var lector = await comando.ExecuteReaderAsync();
        if (await lector.ReadAsync())
        {
            modelo.NumeroNoches = lector.GetInt32(lector.GetOrdinal("NumeroNoches"));
            modelo.DiasOrdinarios = lector.GetInt32(lector.GetOrdinal("DiasOrdinarios"));
            modelo.DiasEspeciales = lector.GetInt32(lector.GetOrdinal("DiasEspeciales"));
            modelo.ValorNoche = lector.GetDecimal(lector.GetOrdinal("ValorNoche"));
            modelo.PersonasAdicionales = lector.GetInt32(lector.GetOrdinal("PersonasAdicionales"));
            modelo.ValorPersonaAdicional = lector.GetDecimal(lector.GetOrdinal("ValorPersonaAdicional"));
            modelo.ValorDiasOrdinarios = lector.GetDecimal(lector.GetOrdinal("ValorDiasOrdinarios"));
            modelo.ValorDiasEspeciales = lector.GetDecimal(lector.GetOrdinal("ValorDiasEspeciales"));
            modelo.SubtotalAlojamiento = lector.GetDecimal(lector.GetOrdinal("SubtotalAlojamiento"));
            modelo.SubtotalAdicionales = lector.GetDecimal(lector.GetOrdinal("SubtotalAdicionales"));
            modelo.ValorLavanderia = lector.GetDecimal(lector.GetOrdinal("ValorLavanderia"));
            modelo.ValorTotal = lector.GetDecimal(lector.GetOrdinal("ValorTotal"));
            modelo.Moneda = lector.GetString(lector.GetOrdinal("Moneda"));
        }

        return modelo;
    }

    private async Task<int?> ObtenerMaximoPersonasPermitido(int alojamientoId)
    {
        var datos = await _context.Alojamientos
            .Where(a => a.Id == alojamientoId && a.Activo)
            .Select(a => new
            {
                a.Capacidad,
                PermiteAdicionales = a.Tarifas.Any(t => t.Activo && t.ValorPersonaAdicional > 0)
            })
            .FirstOrDefaultAsync();

        if (datos is null)
        {
            return null;
        }

        return datos.PermiteAdicionales ? Math.Max(datos.Capacidad, 10) : datos.Capacidad;
    }

    private async Task<ConfirmarReservaViewModel> CrearModeloConfirmacionSinCalculo(
        int sitioId,
        int alojamientoId,
        DateTime fechaLlegada,
        DateTime fechaSalida,
        int numeroPersonas,
        bool servicioLavanderia)
    {
        var alojamiento = await _context.Alojamientos
            .Include(a => a.Sitio)
            .FirstAsync(a => a.Id == alojamientoId);

        return new ConfirmarReservaViewModel
        {
            SitioId = sitioId,
            AlojamientoId = alojamientoId,
            FechaLlegada = fechaLlegada.Date,
            FechaSalida = fechaSalida.Date,
            NumeroNoches = fechaLlegada < fechaSalida ? (int)(fechaSalida.Date - fechaLlegada.Date).TotalDays : 0,
            NumeroPersonas = numeroPersonas,
            CapacidadMaxima = await ObtenerMaximoPersonasPermitido(alojamientoId) ?? alojamiento.Capacidad,
            NumeroHabitaciones = 1,
            ServicioLavanderia = servicioLavanderia,
            NombreSede = alojamiento.Sitio?.Nombre ?? string.Empty,
            Ciudad = alojamiento.Sitio?.Ubicacion ?? string.Empty,
            NombreAlojamiento = alojamiento.Nombre,
            TipoAlojamiento = alojamiento.TipoAlojamiento
        };
    }

    private async Task<Reserva?> ObtenerReservaUsuario(int reservaId, string usuarioId)
    {
        return await _context.Reservas
            .Include(r => r.Sitio)
            .Include(r => r.Detalles)
                .ThenInclude(d => d.Alojamiento)
                    .ThenInclude(a => a!.Sitio)
            .FirstOrDefaultAsync(r => r.Id == reservaId && r.UsuarioId == usuarioId);
    }

    private async Task<EditarReservaViewModel> CrearModeloEdicion(Reserva reserva)
    {
        var detalle = reserva.Detalles.First();
        var alojamiento = detalle.Alojamiento!;
        var temporada = await ObtenerTemporada(reserva.FechaLlegada);

        if (temporada is null)
        {
            return await CrearModeloEdicionSinCalculo(reserva);
        }

        var calculo = await CalcularReserva(
            reserva.SitioId,
            alojamiento.Id,
            temporada.Id,
            reserva.FechaLlegada,
            reserva.FechaSalida,
            reserva.NumeroPersonas,
            reserva.ServicioLavanderia);

        return CrearModeloEdicionDesdeCalculo(reserva.Id, reserva.Estado, calculo);
    }

    private async Task<EditarReservaViewModel> ValidarYCalcularEdicion(Reserva reserva, EditarReservaViewModel modelo)
    {
        modelo.ReservaId = reserva.Id;
        modelo.SitioId = reserva.SitioId;
        modelo.AlojamientoId = reserva.Detalles.First().AlojamientoId;
        modelo.Estado = reserva.Estado;

        if (modelo.FechaLlegada >= modelo.FechaSalida || modelo.NumeroPersonas <= 0)
        {
            var modeloSinCalculo = await CrearModeloEdicionSinCalculo(reserva, modelo);
            ModelState.AddModelError(string.Empty, "Revise la fecha de llegada, la fecha de salida y el numero de personas.");
            return modeloSinCalculo;
        }

        var maximoPersonas = await ObtenerMaximoPersonasPermitido(modelo.AlojamientoId);
        if (maximoPersonas.HasValue && modelo.NumeroPersonas > maximoPersonas.Value)
        {
            var modeloSinCalculo = await CrearModeloEdicionSinCalculo(reserva, modelo);
            ModelState.AddModelError(
                nameof(modelo.NumeroPersonas),
                $"El alojamiento no permite esa cantidad de personas. El maximo permitido es {maximoPersonas.Value}.");
            return modeloSinCalculo;
        }

        var disponible = await AlojamientoDisponibleParaEditar(
            modelo.ReservaId,
            modelo.AlojamientoId,
            modelo.FechaLlegada,
            modelo.FechaSalida);

        if (!disponible)
        {
            var modeloSinCalculo = await CrearModeloEdicionSinCalculo(reserva, modelo);
            ModelState.AddModelError(string.Empty, "El alojamiento no esta disponible para las fechas seleccionadas.");
            return modeloSinCalculo;
        }

        var temporada = await ObtenerTemporada(modelo.FechaLlegada);
        if (temporada is null)
        {
            var modeloSinCalculo = await CrearModeloEdicionSinCalculo(reserva, modelo);
            ModelState.AddModelError(string.Empty, "No existe una temporada activa para la fecha seleccionada.");
            return modeloSinCalculo;
        }

        var calculo = await CalcularReserva(
            modelo.SitioId,
            modelo.AlojamientoId,
            temporada.Id,
            modelo.FechaLlegada,
            modelo.FechaSalida,
            modelo.NumeroPersonas,
            modelo.ServicioLavanderia);

        return CrearModeloEdicionDesdeCalculo(reserva.Id, reserva.Estado, calculo);
    }

    private async Task<bool> AlojamientoDisponibleParaEditar(
        int reservaId,
        int alojamientoId,
        DateTime fechaLlegada,
        DateTime fechaSalida)
    {
        return !await _context.ReservaDetalles
            .AnyAsync(detalle =>
                detalle.AlojamientoId == alojamientoId
                && detalle.ReservaId != reservaId
                && detalle.Reserva != null
                && (detalle.Reserva.Estado == "Pendiente" || detalle.Reserva.Estado == "Confirmada")
                && detalle.Reserva.FechaLlegada < fechaSalida.Date
                && detalle.Reserva.FechaSalida > fechaLlegada.Date);
    }

    private EditarReservaViewModel CrearModeloEdicionDesdeCalculo(
        int reservaId,
        string estado,
        ConfirmarReservaViewModel calculo)
    {
        return new EditarReservaViewModel
        {
            ReservaId = reservaId,
            SitioId = calculo.SitioId,
            AlojamientoId = calculo.AlojamientoId,
            FechaLlegada = calculo.FechaLlegada,
            FechaSalida = calculo.FechaSalida,
            NumeroPersonas = calculo.NumeroPersonas,
            CapacidadMaxima = calculo.CapacidadMaxima,
            NumeroHabitaciones = calculo.NumeroHabitaciones,
            ServicioLavanderia = calculo.ServicioLavanderia,
            NombreSede = calculo.NombreSede,
            Ciudad = calculo.Ciudad,
            NombreAlojamiento = calculo.NombreAlojamiento,
            TipoAlojamiento = calculo.TipoAlojamiento,
            Estado = estado,
            NumeroNoches = calculo.NumeroNoches,
            DiasOrdinarios = calculo.DiasOrdinarios,
            DiasEspeciales = calculo.DiasEspeciales,
            ValorNoche = calculo.ValorNoche,
            PersonasAdicionales = calculo.PersonasAdicionales,
            ValorPersonaAdicional = calculo.ValorPersonaAdicional,
            ValorDiasOrdinarios = calculo.ValorDiasOrdinarios,
            ValorDiasEspeciales = calculo.ValorDiasEspeciales,
            SubtotalAlojamiento = calculo.SubtotalAlojamiento,
            SubtotalAdicionales = calculo.SubtotalAdicionales,
            ValorLavanderia = calculo.ValorLavanderia,
            ValorTotal = calculo.ValorTotal,
            Moneda = calculo.Moneda
        };
    }

    private async Task<EditarReservaViewModel> CrearModeloEdicionSinCalculo(Reserva reserva)
    {
        var detalle = reserva.Detalles.First();
        var alojamiento = detalle.Alojamiento!;

        return new EditarReservaViewModel
        {
            ReservaId = reserva.Id,
            SitioId = reserva.SitioId,
            AlojamientoId = alojamiento.Id,
            FechaLlegada = reserva.FechaLlegada,
            FechaSalida = reserva.FechaSalida,
            NumeroPersonas = reserva.NumeroPersonas,
            CapacidadMaxima = await ObtenerMaximoPersonasPermitido(alojamiento.Id) ?? alojamiento.Capacidad,
            NumeroHabitaciones = reserva.NumeroHabitaciones,
            ServicioLavanderia = reserva.ServicioLavanderia,
            NombreSede = alojamiento.Sitio?.Nombre ?? reserva.Sitio?.Nombre ?? string.Empty,
            Ciudad = alojamiento.Sitio?.Ubicacion ?? reserva.Sitio?.Ubicacion ?? string.Empty,
            NombreAlojamiento = alojamiento.Nombre,
            TipoAlojamiento = alojamiento.TipoAlojamiento,
            Estado = reserva.Estado,
            NumeroNoches = detalle.NumeroNoches,
            ValorNoche = detalle.ValorNoche,
            SubtotalAlojamiento = detalle.Subtotal,
            ValorLavanderia = reserva.ValorLavanderia,
            ValorTotal = reserva.ValorTotal,
            Moneda = reserva.Moneda
        };
    }

    private async Task<EditarReservaViewModel> CrearModeloEdicionSinCalculo(
        Reserva reserva,
        EditarReservaViewModel datosFormulario)
    {
        var alojamiento = reserva.Detalles.First().Alojamiento
            ?? await _context.Alojamientos.Include(a => a.Sitio).FirstAsync(a => a.Id == datosFormulario.AlojamientoId);

        return new EditarReservaViewModel
        {
            ReservaId = reserva.Id,
            SitioId = reserva.SitioId,
            AlojamientoId = alojamiento.Id,
            FechaLlegada = datosFormulario.FechaLlegada.Date,
            FechaSalida = datosFormulario.FechaSalida.Date,
            NumeroPersonas = datosFormulario.NumeroPersonas,
            CapacidadMaxima = await ObtenerMaximoPersonasPermitido(alojamiento.Id) ?? alojamiento.Capacidad,
            NumeroHabitaciones = reserva.NumeroHabitaciones,
            ServicioLavanderia = datosFormulario.ServicioLavanderia,
            NombreSede = alojamiento.Sitio?.Nombre ?? reserva.Sitio?.Nombre ?? string.Empty,
            Ciudad = alojamiento.Sitio?.Ubicacion ?? reserva.Sitio?.Ubicacion ?? string.Empty,
            NombreAlojamiento = alojamiento.Nombre,
            TipoAlojamiento = alojamiento.TipoAlojamiento,
            Estado = reserva.Estado,
            NumeroNoches = datosFormulario.FechaLlegada < datosFormulario.FechaSalida
                ? (int)(datosFormulario.FechaSalida.Date - datosFormulario.FechaLlegada.Date).TotalDays
                : 0,
            Moneda = reserva.Moneda
        };
    }
}
