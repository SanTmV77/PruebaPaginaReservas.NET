USE [ReservasFodunDb]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER   PROCEDURE [dbo].[sp_ConsultarTarifa]
    @SitioId INT,
    @TemporadaId INT,
    @NumeroPersonas INT,
    @AlojamientoId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1
        t.Id AS TarifaId,
        s.Nombre AS Sitio,
        a.Nombre AS Alojamiento,
        a.TipoAlojamiento,
        temp.Nombre AS Temporada,
        t.NumeroPersonasDesde,
        t.NumeroPersonasHasta,
        t.ValorNoche,
        t.ValorPersonaAdicional,
        t.Moneda
    FROM dbo.Tarifas t
    INNER JOIN dbo.Sitios s ON s.Id = t.SitioId
    INNER JOIN dbo.Alojamientos a ON a.Id = t.AlojamientoId
    INNER JOIN dbo.Temporadas temp ON temp.Id = t.TemporadaId
    WHERE t.Activo = 1
      AND t.SitioId = @SitioId
      AND t.TemporadaId = @TemporadaId
      AND t.AlojamientoId = @AlojamientoId
      AND @NumeroPersonas BETWEEN t.NumeroPersonasDesde AND t.NumeroPersonasHasta
    ORDER BY t.NumeroPersonasHasta ASC;
END;
