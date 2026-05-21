USE ReservasFodunDb;
GO

CREATE OR ALTER PROCEDURE dbo.sp_HabitacionesDisponiblesPorFechas
    @FechaLlegada DATE,
    @FechaSalida DATE,
    @SitioId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @FechaLlegada >= @FechaSalida
    BEGIN
        RAISERROR('La fecha de llegada debe ser menor que la fecha de salida.', 16, 1);
        RETURN;
    END;

    SELECT
        a.Id AS AlojamientoId,
        a.Nombre AS Alojamiento,
        a.TipoAlojamiento,
        a.Capacidad,
        a.CantidadHabitaciones,
        s.Id AS SitioId,
        s.Nombre AS Sitio,
        s.Ubicacion
    FROM dbo.Alojamientos a
    INNER JOIN dbo.Sitios s ON s.Id = a.SitioId
    WHERE a.Activo = 1
      AND s.Activo = 1
      AND (@SitioId IS NULL OR a.SitioId = @SitioId)
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.ReservaDetalles rd
          INNER JOIN dbo.Reservas r ON r.Id = rd.ReservaId
          WHERE rd.AlojamientoId = a.Id
            AND r.Estado IN ('Pendiente', 'Confirmada')
            AND r.FechaLlegada < @FechaSalida
            AND r.FechaSalida > @FechaLlegada
      )
    ORDER BY s.Nombre, a.Nombre;
END;
GO
