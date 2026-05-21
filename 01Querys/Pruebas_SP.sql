USE ReservasFodunDb;
GO

/*
    Consultas de prueba para validar procedimientos almacenados.
*/

DECLARE @SitioVilleta INT = (SELECT Id FROM Sitios WHERE Nombre = 'Sede Recreativa Villeta');
DECLARE @AlojamientoVilleta INT = (
    SELECT TOP 1 a.Id
    FROM Alojamientos a
    WHERE a.SitioId = @SitioVilleta
    ORDER BY a.Nombre
);
DECLARE @TemporadaBaja INT = (
    SELECT TOP 1 Id
    FROM Temporadas
    WHERE EsAlta = 0 AND '2026-05-19' BETWEEN FechaInicio AND FechaFin
);

EXEC dbo.sp_HabitacionesDisponiblesPorFechas
    @FechaLlegada = '2026-05-19',
    @FechaSalida = '2026-05-23',
    @SitioId = @SitioVilleta;

EXEC dbo.sp_HabitacionesDisponiblesPorFechasYPersonas
    @FechaLlegada = '2026-05-19',
    @FechaSalida = '2026-05-23',
    @NumeroPersonas = 9,
    @SitioId = @SitioVilleta;

EXEC dbo.sp_ConsultarTarifa
    @SitioId = @SitioVilleta,
    @TemporadaId = @TemporadaBaja,
    @NumeroPersonas = 9,
    @AlojamientoId = @AlojamientoVilleta;

EXEC dbo.sp_CalcularValorReserva
    @SitioId = @SitioVilleta,
    @NumeroHabitaciones = 1,
    @NumeroPersonas = 9,
    @AlojamientoId = @AlojamientoVilleta,
    @TemporadaId = @TemporadaBaja,
    @FechaLlegada = '2026-05-19',
    @FechaSalida = '2026-05-23',
    @ServicioLavanderia = 0;
GO
