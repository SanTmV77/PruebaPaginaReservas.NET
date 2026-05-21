USE [ReservasFodunDb]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER   PROCEDURE [dbo].[sp_HabitacionesDisponiblesPorFechasYPersonas]
    @FechaLlegada DATE,
    @FechaSalida DATE,
    @NumeroPersonas INT,
    @SitioId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @FechaLlegada >= @FechaSalida
    BEGIN
        RAISERROR('La fecha de llegada debe ser menor que la fecha de salida.', 16, 1);
        RETURN;
    END;

    IF @NumeroPersonas <= 0
    BEGIN
        RAISERROR('El numero de personas debe ser mayor que cero.', 16, 1);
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
      AND (
            a.Capacidad >= @NumeroPersonas
            OR (
                @NumeroPersonas <= 10
                AND EXISTS
                (
                    SELECT 1
                    FROM dbo.Tarifas tf
                    WHERE tf.AlojamientoId = a.Id
                      AND tf.Activo = 1
                      AND tf.ValorPersonaAdicional > 0
                      AND @NumeroPersonas >= tf.NumeroPersonasDesde
                )
            )
      )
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
    ORDER BY s.Nombre, a.Capacidad, a.Nombre;
END;
