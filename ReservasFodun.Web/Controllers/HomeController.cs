using System.Diagnostics;
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ReservasFodun.Infrastructure.Data;
using ReservasFodun.Web.Models;
using ReservasFodun.Web.ViewModels.Home;
using ReservasFodun.Web.ViewModels.Reservas;

namespace ReservasFodun.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    [HttpGet("/Inicio")]
    [HttpGet("/")]
    [HttpGet("/Home/Index")]
    public IActionResult Index()
    {
        if (Request.Path.Equals("/Home/Index", StringComparison.OrdinalIgnoreCase))
        {
            return Redirect("/Inicio");
        }

        return View();
    }

    [Authorize]
    [HttpGet("/Fondo-XYZ")]
    [HttpGet("/Reservas-Fodun")]
    [HttpGet("/Home/Privacy")]
    public async Task<IActionResult> Privacy()
    {
        if (Request.Path.Equals("/Home/Privacy", StringComparison.OrdinalIgnoreCase)
            || Request.Path.Equals("/Reservas-Fodun", StringComparison.OrdinalIgnoreCase))
        {
            return Redirect("/Fondo-XYZ");
        }

        var modelo = new SedesApartamentosViewModel
        {
            Disponibilidad = new DisponibilidadViewModel
            {
                FechaLlegada = DateTime.Today,
                FechaSalida = DateTime.Today.AddDays(1),
                NumeroPersonas = 1
            }
        };

        await CargarDatosSedes(modelo);
        return View(modelo);
    }

    [Authorize]
    [HttpPost("/Fondo-XYZ")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Privacy(SedesApartamentosViewModel modelo)
    {
        if (modelo.Disponibilidad.FechaLlegada.HasValue
            && modelo.Disponibilidad.FechaSalida.HasValue
            && modelo.Disponibilidad.FechaLlegada >= modelo.Disponibilidad.FechaSalida)
        {
            ModelState.AddModelError(
                nameof(modelo.Disponibilidad.FechaSalida),
                "La fecha de salida debe ser mayor que la fecha de llegada.");
        }

        if (ModelState.IsValid)
        {
            modelo.Disponibilidad.Resultados = await ConsultarHabitacionesDisponibles(modelo.Disponibilidad);
        }

        await CargarDatosSedes(modelo);
        return View(modelo);
    }

    [Authorize]
    [HttpGet("/Fondo-XYZ/Tarifas")]
    public async Task<IActionResult> Tarifas(int? sitioId)
    {
        var consulta = _context.Tarifas
            .AsNoTracking()
            .Include(t => t.Sitio)
            .Include(t => t.Alojamiento)
            .Include(t => t.Temporada)
            .Where(t => t.Activo
                && t.Sitio != null
                && t.Sitio.Activo
                && t.Alojamiento != null
                && t.Alojamiento.Activo
                && t.Temporada != null
                && t.Temporada.Activo);

        if (sitioId.HasValue)
        {
            consulta = consulta.Where(t => t.SitioId == sitioId.Value);
        }

        var tarifasBase = await consulta
            .OrderBy(t => t.Sitio!.Nombre)
            .ThenBy(t => t.Alojamiento!.Nombre)
            .ThenBy(t => t.Temporada!.EsAlta)
            .ThenBy(t => t.Temporada!.Nombre)
            .Select(t => new
            {
                sitioId = t.SitioId,
                alojamientoId = t.AlojamientoId,
                sede = t.Sitio!.Nombre,
                ciudad = t.Sitio.Ubicacion,
                alojamiento = t.Alojamiento!.Nombre,
                tipoAlojamiento = t.Alojamiento.TipoAlojamiento,
                esAlta = t.Temporada!.EsAlta,
                fechaInicio = t.Temporada.FechaInicio,
                fechaFin = t.Temporada.FechaFin,
                personasDesde = t.NumeroPersonasDesde,
                personasHasta = t.NumeroPersonasHasta,
                valorNoche = t.ValorNoche,
                valorPersonaAdicional = t.ValorPersonaAdicional,
                moneda = t.Moneda
            })
            .ToListAsync();

        var tarifas = tarifasBase
            .GroupBy(t => new
            {
                t.sitioId,
                t.alojamientoId,
                t.sede,
                t.ciudad,
                t.alojamiento,
                t.tipoAlojamiento,
                t.esAlta,
                t.personasDesde,
                t.personasHasta,
                t.valorNoche,
                t.valorPersonaAdicional,
                t.moneda
            })
            .Select(g =>
            {
                var item = g.Key;

                return new
                {
                    item.sede,
                    item.ciudad,
                    item.alojamiento,
                    item.tipoAlojamiento,
                    temporada = item.esAlta ? "Temporada Alta" : "Temporada Baja",
                    fechaInicio = g.Min(t => t.fechaInicio).ToString("yyyy-MM-dd"),
                    fechaFin = g.Max(t => t.fechaFin).ToString("yyyy-MM-dd"),
                    item.personasDesde,
                    item.personasHasta,
                    item.valorNoche,
                    item.valorPersonaAdicional,
                    item.moneda,
                    observacion = ObtenerObservacionTarifa(item.sede, item.esAlta, item.tipoAlojamiento)
                };
            })
            .OrderBy(t => t.sede)
            .ThenBy(t => t.alojamiento)
            .ThenBy(t => t.temporada)
            .ThenBy(t => t.personasDesde)
            .ToList();

        return Json(tarifas);
    }

    private static string ObtenerObservacionTarifa(string sede, bool esAlta, string tipoAlojamiento)
    {
        if (sede.Equals("Edificio Reina 1", StringComparison.OrdinalIgnoreCase))
        {
            return "Apto/noche. Lavanderia se calcula aparte si aplica.";
        }

        if (sede.Equals("Edificio Suramericana", StringComparison.OrdinalIgnoreCase))
        {
            return "Habitacion/noche.";
        }

        return esAlta
            ? "Tarifa normal por alojamiento/noche."
            : "Tarifa especial de lunes a jueves, excepto festivos, semana escolar y alta temporada.";
    }

    private async Task CargarDatosSedes(SedesApartamentosViewModel modelo)
    {
        var consultaSitios = _context.Sitios
            .Include(s => s.Alojamientos.Where(a => a.Activo))
            .Where(s => s.Activo);

        if (modelo.Disponibilidad.SitioId.HasValue)
        {
            consultaSitios = consultaSitios.Where(s => s.Id == modelo.Disponibilidad.SitioId.Value);
        }

        modelo.Sitios = await consultaSitios
            .OrderBy(s => s.TipoSitio)
            .ThenBy(s => s.Nombre)
            .ToListAsync();

        modelo.Disponibilidad.Sitios = await _context.Sitios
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

    [HttpGet("/Error")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
