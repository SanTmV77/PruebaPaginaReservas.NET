USE [ReservasFodunDb]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER   PROCEDURE [dbo].[sp_CalcularValorReserva]
    @SitioId INT,
    @NumeroHabitaciones INT,
    @NumeroPersonas INT,
    @AlojamientoId INT,
    @TemporadaId INT,
    @FechaLlegada DATE,
    @FechaSalida DATE,
    @ServicioLavanderia BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    IF @FechaLlegada >= @FechaSalida
    BEGIN
        RAISERROR('La fecha de llegada debe ser menor que la fecha de salida.', 16, 1);
        RETURN;
    END;

    IF @NumeroHabitaciones <= 0 OR @NumeroPersonas <= 0
    BEGIN
        RAISERROR('El numero de habitaciones y personas debe ser mayor que cero.', 16, 1);
        RETURN;
    END;

    DECLARE @NumeroNoches INT = DATEDIFF(DAY, @FechaLlegada, @FechaSalida);
    DECLARE @DiasOrdinarios INT = 0;
    DECLARE @DiasEspeciales INT = 0;
    DECLARE @TemporadaOrdinariaId INT;
    DECLARE @TemporadaEspecialId INT;
    DECLARE @ValorNocheOrdinario DECIMAL(18,2);
    DECLARE @ValorNocheEspecial DECIMAL(18,2);
    DECLARE @ValorPersonaAdicionalOrdinario DECIMAL(18,2);
    DECLARE @ValorPersonaAdicionalEspecial DECIMAL(18,2);
    DECLARE @NumeroPersonasHastaOrdinario INT;
    DECLARE @NumeroPersonasHastaEspecial INT;
    DECLARE @Moneda NVARCHAR(3);
    DECLARE @PersonasAdicionalesOrdinario INT = 0;
    DECLARE @PersonasAdicionalesEspecial INT = 0;
    DECLARE @PersonasAdicionales INT = 0;
    DECLARE @ValorLavanderia DECIMAL(18,2) = 0;
    DECLARE @ValorDiasOrdinarios DECIMAL(18,2) = 0;
    DECLARE @ValorDiasEspeciales DECIMAL(18,2) = 0;
    DECLARE @SubtotalAlojamiento DECIMAL(18,2) = 0;
    DECLARE @SubtotalAdicionales DECIMAL(18,2) = 0;
    DECLARE @ValorTotal DECIMAL(18,2);

    ;WITH FechasReserva AS
    (
        SELECT @FechaLlegada AS Fecha
        UNION ALL
        SELECT DATEADD(DAY, 1, Fecha)
        FROM FechasReserva
        WHERE DATEADD(DAY, 1, Fecha) < @FechaSalida
    )
    SELECT TOP 1
        @DiasEspeciales = SUM(CASE WHEN te.Id IS NOT NULL THEN 1 ELSE 0 END),
        @DiasOrdinarios = SUM(CASE WHEN te.Id IS NULL THEN 1 ELSE 0 END)
    FROM FechasReserva fr
    OUTER APPLY
    (
        SELECT TOP 1 t.Id
        FROM dbo.Temporadas t
        WHERE t.Activo = 1
          AND t.EsAlta = 1
          AND fr.Fecha BETWEEN t.FechaInicio AND t.FechaFin
        ORDER BY t.FechaInicio DESC
    ) te
    OPTION (MAXRECURSION 366);

    SELECT TOP 1 @TemporadaOrdinariaId = Id
    FROM dbo.Temporadas
    WHERE Activo = 1
      AND EsAlta = 0
      AND FechaInicio < @FechaSalida
      AND FechaFin >= @FechaLlegada
    ORDER BY FechaInicio;

    SELECT TOP 1 @TemporadaEspecialId = Id
    FROM dbo.Temporadas
    WHERE Activo = 1
      AND EsAlta = 1
      AND FechaInicio < @FechaSalida
      AND FechaFin >= @FechaLlegada
    ORDER BY FechaInicio;

    IF @DiasOrdinarios > 0
    BEGIN
        SELECT TOP 1
            @ValorNocheOrdinario = t.ValorNoche,
            @ValorPersonaAdicionalOrdinario = t.ValorPersonaAdicional,
            @NumeroPersonasHastaOrdinario = t.NumeroPersonasHasta,
            @Moneda = t.Moneda
        FROM dbo.Tarifas t
        WHERE t.Activo = 1
          AND t.SitioId = @SitioId
          AND t.AlojamientoId = @AlojamientoId
          AND t.TemporadaId = @TemporadaOrdinariaId
          AND @NumeroPersonas >= t.NumeroPersonasDesde
        ORDER BY t.NumeroPersonasHasta ASC;
    END;

    IF @DiasEspeciales > 0
    BEGIN
        SELECT TOP 1
            @ValorNocheEspecial = t.ValorNoche,
            @ValorPersonaAdicionalEspecial = t.ValorPersonaAdicional,
            @NumeroPersonasHastaEspecial = t.NumeroPersonasHasta,
            @Moneda = COALESCE(@Moneda, t.Moneda)
        FROM dbo.Tarifas t
        WHERE t.Activo = 1
          AND t.SitioId = @SitioId
          AND t.AlojamientoId = @AlojamientoId
          AND t.TemporadaId = @TemporadaEspecialId
          AND @NumeroPersonas >= t.NumeroPersonasDesde
        ORDER BY t.NumeroPersonasHasta ASC;
    END;

    IF (@DiasOrdinarios > 0 AND @ValorNocheOrdinario IS NULL)
       OR (@DiasEspeciales > 0 AND @ValorNocheEspecial IS NULL)
    BEGIN
        RAISERROR('No se encontro una tarifa activa para los parametros indicados.', 16, 1);
        RETURN;
    END;

    SET @PersonasAdicionalesOrdinario =
        CASE
            WHEN @DiasOrdinarios > 0 AND @NumeroPersonas > @NumeroPersonasHastaOrdinario THEN @NumeroPersonas - @NumeroPersonasHastaOrdinario
            ELSE 0
        END;

    SET @PersonasAdicionalesEspecial =
        CASE
            WHEN @DiasEspeciales > 0 AND @NumeroPersonas > @NumeroPersonasHastaEspecial THEN @NumeroPersonas - @NumeroPersonasHastaEspecial
            ELSE 0
        END;

    SET @PersonasAdicionales =
        CASE
            WHEN @PersonasAdicionalesOrdinario > @PersonasAdicionalesEspecial THEN @PersonasAdicionalesOrdinario
            ELSE @PersonasAdicionalesEspecial
        END;

    SET @ValorDiasOrdinarios =
        ISNULL(@ValorNocheOrdinario, 0) * @DiasOrdinarios * @NumeroHabitaciones
        + ISNULL(@ValorPersonaAdicionalOrdinario, 0) * @PersonasAdicionalesOrdinario * @DiasOrdinarios;

    SET @ValorDiasEspeciales =
        ISNULL(@ValorNocheEspecial, 0) * @DiasEspeciales * @NumeroHabitaciones
        + ISNULL(@ValorPersonaAdicionalEspecial, 0) * @PersonasAdicionalesEspecial * @DiasEspeciales;

    IF @ServicioLavanderia = 1
    BEGIN
        SET @ValorLavanderia = 18000;
    END;

    SET @SubtotalAlojamiento =
        ISNULL(@ValorNocheOrdinario, 0) * @DiasOrdinarios * @NumeroHabitaciones
        + ISNULL(@ValorNocheEspecial, 0) * @DiasEspeciales * @NumeroHabitaciones;

    SET @SubtotalAdicionales =
        ISNULL(@ValorPersonaAdicionalOrdinario, 0) * @PersonasAdicionalesOrdinario * @DiasOrdinarios
        + ISNULL(@ValorPersonaAdicionalEspecial, 0) * @PersonasAdicionalesEspecial * @DiasEspeciales;

    SET @ValorTotal = @SubtotalAlojamiento + @SubtotalAdicionales + @ValorLavanderia;

    SELECT
        @SitioId AS SitioId,
        @AlojamientoId AS AlojamientoId,
        @TemporadaId AS TemporadaId,
        @FechaLlegada AS FechaLlegada,
        @FechaSalida AS FechaSalida,
        @NumeroNoches AS NumeroNoches,
        @DiasOrdinarios AS DiasOrdinarios,
        @DiasEspeciales AS DiasEspeciales,
        @NumeroHabitaciones AS NumeroHabitaciones,
        @NumeroPersonas AS NumeroPersonas,
        ISNULL(@ValorNocheOrdinario, @ValorNocheEspecial) AS ValorNoche,
        @PersonasAdicionales AS PersonasAdicionales,
        ISNULL(@ValorPersonaAdicionalOrdinario, @ValorPersonaAdicionalEspecial) AS ValorPersonaAdicional,
        @ValorDiasOrdinarios AS ValorDiasOrdinarios,
        @ValorDiasEspeciales AS ValorDiasEspeciales,
        @SubtotalAlojamiento AS SubtotalAlojamiento,
        @SubtotalAdicionales AS SubtotalAdicionales,
        @ValorLavanderia AS ValorLavanderia,
        @ValorTotal AS ValorTotal,
        @Moneda AS Moneda;
END;
