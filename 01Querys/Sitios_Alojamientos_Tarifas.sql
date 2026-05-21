USE ReservasFodunDb;
GO

/*
    Datos iniciales basados en el documento de la prueba tecnica.
    La moneda por defecto es COP. El modelo tambien permite USD en el campo Moneda.
*/

IF NOT EXISTS (SELECT 1 FROM Temporadas)
BEGIN
    DECLARE @Anio INT = 2020;

    WHILE @Anio <= 2030
    BEGIN
        INSERT INTO Temporadas (Nombre, FechaInicio, FechaFin, EsAlta, Activo)
        VALUES
        (CONCAT('Temporada Baja ', @Anio), DATEFROMPARTS(@Anio, 1, 1), DATEFROMPARTS(@Anio, 6, 30), 0, 1),
        (CONCAT('Temporada Alta ', @Anio), DATEFROMPARTS(@Anio, 7, 1), DATEFROMPARTS(@Anio, 12, 31), 1, 1);

        SET @Anio += 1;
    END;
END;
GO

IF NOT EXISTS (SELECT 1 FROM Sitios WHERE Nombre = 'Sede Recreativa Villeta')
BEGIN
    INSERT INTO Sitios (Nombre, Descripcion, TipoSitio, Ubicacion, ImagenUrl, Activo)
    VALUES
    ('Sede Recreativa Villeta',
     'Ocho habitaciones, cada una con alcoba, cama doble, camarote, baño, nevera, televisor y terraza cubierta. Capacidad total hasta 32 personas.',
     'Sede Recreativa',
     'Villeta',
     NULL,
     1),
    ('Sede Recreativa El Placer',
     'Sede ubicada en Fusagasuga con alojamientos y bloque de cabanas. Capacidad total hasta 34 personas.',
     'Sede Recreativa',
     'Fusagasuga',
     NULL,
     1),
    ('Edificio Suramericana',
     'Apartamento en Medellin con habitaciones para alojamiento de asociados.',
     'Apartamento',
     'Medellin',
     NULL,
     1),
    ('Edificio Reina 1',
     'Apartamentos en Santa Marta, sector El Rodadero.',
     'Apartamento',
     'Santa Marta',
     NULL,
     1),
    ('Sede Recreativa Gonzalo Morante',
     'Sede ubicada en Chinchina con alojamientos y cabanas. Capacidad total hasta 30 personas.',
     'Sede Recreativa',
     'Chinchina',
     NULL,
     1),
    ('Sede Recreativa Tablones',
     'Sede ubicada en Palmira con cuatro alojamientos. Capacidad total hasta 24 personas.',
     'Sede Recreativa',
     'Palmira',
     NULL,
     1),
    ('Sede Recreativa Manguruma',
     'Sede ubicada en Santa Fe de Antioquia con alojamientos y bloque nuevo. Capacidad total hasta 46 personas.',
     'Sede Recreativa',
     'Santa Fe de Antioquia',
     NULL,
     1),
    ('Sede Federman',
     'Sede ubicada en Bogota con zona humeda, gimnasio, juegos y habitaciones para asociados.',
     'Sede Recreativa',
     'Bogota',
     NULL,
     1);
END;
GO

IF NOT EXISTS (SELECT 1 FROM Alojamientos)
BEGIN
    DECLARE @Villeta INT = (SELECT Id FROM Sitios WHERE Nombre = 'Sede Recreativa Villeta');
    DECLARE @ElPlacer INT = (SELECT Id FROM Sitios WHERE Nombre = 'Sede Recreativa El Placer');
    DECLARE @Suramericana INT = (SELECT Id FROM Sitios WHERE Nombre = 'Edificio Suramericana');
    DECLARE @Reina1 INT = (SELECT Id FROM Sitios WHERE Nombre = 'Edificio Reina 1');
    DECLARE @Chinchina INT = (SELECT Id FROM Sitios WHERE Nombre = 'Sede Recreativa Gonzalo Morante');
    DECLARE @Palmira INT = (SELECT Id FROM Sitios WHERE Nombre = 'Sede Recreativa Tablones');
    DECLARE @Manguruma INT = (SELECT Id FROM Sitios WHERE Nombre = 'Sede Recreativa Manguruma');
    DECLARE @Federman INT = (SELECT Id FROM Sitios WHERE Nombre = 'Sede Federman');

    INSERT INTO Alojamientos (SitioId, Nombre, Descripcion, TipoAlojamiento, Capacidad, CantidadHabitaciones, PermiteLavanderia, Activo)
    VALUES
    (@Villeta, 'Habitacion 1', 'Alcoba con cama doble, camarote, baño, nevera, televisor y terraza cubierta.', 'Habitacion', 4, 1, 0, 1),
    (@Villeta, 'Habitacion 2', 'Alcoba con cama doble, camarote, baño, nevera, televisor y terraza cubierta.', 'Habitacion', 4, 1, 0, 1),
    (@Villeta, 'Habitacion 3', 'Alcoba con cama doble, camarote, baño, nevera, televisor y terraza cubierta.', 'Habitacion', 4, 1, 0, 1),
    (@Villeta, 'Habitacion 4', 'Alcoba con cama doble, camarote, baño, nevera, televisor y terraza cubierta.', 'Habitacion', 4, 1, 0, 1),
    (@Villeta, 'Habitacion 5', 'Alcoba con cama doble, camarote, baño, nevera, televisor y terraza cubierta.', 'Habitacion', 4, 1, 0, 1),
    (@Villeta, 'Habitacion 6', 'Alcoba con cama doble, camarote, baño, nevera, televisor y terraza cubierta.', 'Habitacion', 4, 1, 0, 1),
    (@Villeta, 'Habitacion 7', 'Alcoba con cama doble, camarote, baño, nevera, televisor y terraza cubierta.', 'Habitacion', 4, 1, 0, 1),
    (@Villeta, 'Habitacion 8', 'Alcoba con cama doble, camarote, baño, nevera, televisor y terraza cubierta.', 'Habitacion', 4, 1, 0, 1),

    (@ElPlacer, 'Alojamiento 1', 'Dos habitaciones, baño y televisor. Una habitacion con cama doble y sencilla, otra con cama sencilla.', 'Alojamiento', 4, 2, 0, 1),
    (@ElPlacer, 'Alojamiento 2', 'Dos habitaciones, baño y televisor. Una habitacion con cama doble, otra con cuatro camas sencillas.', 'Alojamiento', 6, 2, 0, 1),
    (@ElPlacer, 'Alojamiento 3', 'Una habitacion con cama doble y dos camas sencillas, baño y televisor.', 'Alojamiento', 4, 1, 0, 1),
    (@ElPlacer, 'Alojamiento 4', 'Dos habitaciones, baño y televisor. Una habitacion con cama doble y sencilla, otra con cama sencilla.', 'Alojamiento', 4, 2, 0, 1),
    (@ElPlacer, 'Cabana 5', 'Sala de estar con sofa cama y televisor, baño, habitacion con cama doble y sencilla, cocineta, nevera y terraza comedor.', 'Cabana', 4, 1, 0, 1),
    (@ElPlacer, 'Cabana 6', 'Sala de estar con sofa cama y televisor, baño, habitacion con cama doble y sencilla, cocineta, nevera y terraza comedor.', 'Cabana', 4, 1, 0, 1),
    (@ElPlacer, 'Cabana 7', 'Sala de estar con sofa cama y televisor, baño, habitacion con cama doble y sencilla, cocineta, nevera y terraza comedor.', 'Cabana', 4, 1, 0, 1),
    (@ElPlacer, 'Cabana 8', 'Sala de estar con sofa cama y televisor, baño, habitacion con cama doble y sencilla, cocineta, nevera y terraza comedor.', 'Cabana', 4, 1, 0, 1),

    (@Suramericana, 'Habitacion 1', 'Habitacion con dos camas sencillas y baño privado.', 'Habitacion', 2, 1, 0, 1),
    (@Suramericana, 'Habitacion 2', 'Habitacion con dos camas sencillas.', 'Habitacion', 2, 1, 0, 1),
    (@Suramericana, 'Habitacion 3', 'Habitacion con dos camas sencillas.', 'Habitacion', 2, 1, 0, 1),
    (@Suramericana, 'Habitacion 4', 'Habitacion con dos camas sencillas.', 'Habitacion', 2, 1, 0, 1),
    (@Suramericana, 'Habitacion 5', 'Habitacion con una cama sencilla y baño privado.', 'Habitacion', 1, 1, 0, 1),

    (@Reina1, 'Apartamento 202', 'Sala comedor, cocina, dos baños, tres habitaciones y parqueadero.', 'Apartamento', 8, 3, 1, 1),
    (@Reina1, 'Apartamento 301', 'Sala comedor, cocina, un baño, dos habitaciones y parqueadero.', 'Apartamento', 6, 2, 1, 1),
    (@Reina1, 'Apartamento 401', 'Sala comedor, cocina, un baño, dos habitaciones y parqueadero.', 'Apartamento', 6, 2, 1, 1),

    (@Chinchina, 'Alojamiento 1', 'Cocineta, baño, televisor y dos habitaciones.', 'Alojamiento', 7, 2, 0, 1),
    (@Chinchina, 'Alojamiento 2', 'Cocineta, baño, televisor y dos habitaciones.', 'Alojamiento', 7, 2, 0, 1),
    (@Chinchina, 'Alojamiento 3 Tipo A', 'Cocineta, dos baños, sala comedor, televisor y dos habitaciones.', 'Cabana', 6, 2, 0, 1),
    (@Chinchina, 'Alojamiento 4', 'Cocineta, baño, televisor y una habitacion con cama doble y sencilla.', 'Alojamiento', 4, 1, 0, 1),
    (@Chinchina, 'Alojamiento 5 Tipo B', 'Cocineta, baño, sala con sofa, televisor y una habitacion con cama doble y sencilla.', 'Cabana', 3, 1, 0, 1),
    (@Chinchina, 'Alojamiento 6 Tipo B', 'Cocineta, baño, sala con sofa, televisor y una habitacion con cama doble y sencilla.', 'Cabana', 3, 1, 0, 1),

    (@Palmira, 'Alojamiento 1', 'Una habitacion con cama doble y camarote. Televisor, baño, cocineta con nevera y comedor.', 'Alojamiento', 4, 1, 0, 1),
    (@Palmira, 'Alojamiento 2', 'Una habitacion con cama doble y camarote. Televisor, baño, cocineta con nevera y comedor.', 'Alojamiento', 4, 1, 0, 1),
    (@Palmira, 'Alojamiento 3', 'Dos habitaciones, sala de estar con televisor, baño y cocineta.', 'Alojamiento', 8, 2, 0, 1),
    (@Palmira, 'Alojamiento 4', 'Dos habitaciones, sala de estar con televisor, baño y cocineta.', 'Alojamiento', 8, 2, 0, 1),

    (@Manguruma, 'Alojamiento 1', 'Una cama doble y un camarote. baño, terraza y televisor.', 'Alojamiento', 4, 1, 0, 1),
    (@Manguruma, 'Alojamiento 2', 'Una cama doble, camarote y sofa cama. baño, terraza y televisor.', 'Alojamiento', 5, 1, 0, 1),
    (@Manguruma, 'Alojamiento 3', 'Una cama doble, camarote y sofa cama. baño, terraza y televisor.', 'Alojamiento', 5, 1, 0, 1),
    (@Manguruma, 'Bloque Nuevo 4', 'Habitacion con dos camas gemelas y camarote, baño, terraza comedor, cocina, nevera y televisor.', 'Bloque Nuevo', 4, 1, 0, 1),
    (@Manguruma, 'Bloque Nuevo 5', 'Habitacion con dos camas gemelas y camarote, baño, terraza comedor, cocina, nevera y televisor.', 'Bloque Nuevo', 4, 1, 0, 1),
    (@Manguruma, 'Bloque Nuevo 6', 'Habitacion con dos camas gemelas y camarote, baño, terraza comedor, cocina, nevera y televisor.', 'Bloque Nuevo', 4, 1, 0, 1),
    (@Manguruma, 'Bloque Nuevo 7', 'Habitacion con dos camas gemelas y camarote, baño, terraza comedor, cocina, nevera y televisor.', 'Bloque Nuevo', 4, 1, 0, 1),
    (@Manguruma, 'Bloque Nuevo 8', 'Habitacion con dos camas gemelas y camarote, baño, terraza comedor, cocina, nevera y televisor.', 'Bloque Nuevo', 4, 1, 0, 1),
    (@Manguruma, 'Bloque Nuevo 9', 'Habitacion con dos camas gemelas y camarote, baño, terraza comedor, cocina, nevera y televisor.', 'Bloque Nuevo', 4, 1, 0, 1),
    (@Manguruma, 'Bloque Nuevo 10', 'Habitacion con dos camas gemelas y camarote, baño, terraza comedor, cocina, nevera y televisor.', 'Bloque Nuevo', 4, 1, 0, 1),
    (@Manguruma, 'Bloque Nuevo 11', 'Habitacion con dos camas gemelas y camarote, baño, terraza comedor, cocina, nevera y televisor.', 'Bloque Nuevo', 4, 1, 0, 1),

    (@Federman, 'Habitacion 1', 'Habitacion para alojamiento de asociados.', 'Habitacion', 2, 1, 0, 1),
    (@Federman, 'Habitacion 2', 'Habitacion para alojamiento de asociados.', 'Habitacion', 2, 1, 0, 1),
    (@Federman, 'Habitacion 3', 'Habitacion para alojamiento de asociados.', 'Habitacion', 2, 1, 0, 1),
    (@Federman, 'Habitacion 4', 'Habitacion para alojamiento de asociados.', 'Habitacion', 2, 1, 0, 1);
END;
GO

UPDATE a
SET
    Descripcion = CASE a.Nombre
        WHEN 'Alojamiento 1' THEN 'Cocineta, bano, televisor y dos habitaciones. La primera con dos camas sencillas y dos adicionales. La segunda con cama doble y una sencilla.'
        WHEN 'Alojamiento 2' THEN 'Cocineta, bano, televisor y dos habitaciones. La primera con cama doble y auxiliar doble. La segunda con dos camas sencillas y dos auxiliares.'
        WHEN 'Alojamiento 3 Tipo A' THEN 'Cocineta, dos banos, sala comedor, televisor y dos habitaciones. Una con cama doble y otra con dos camas sencillas mas dos auxiliares.'
        WHEN 'Alojamiento 4' THEN 'Cocineta, bano, televisor y una habitacion con cama doble y una cama sencilla.'
        WHEN 'Alojamiento 5 Tipo B' THEN 'Cocineta, bano, sala con sofa, televisor y una habitacion con cama doble y una cama sencilla.'
        WHEN 'Alojamiento 6 Tipo B' THEN 'Cocineta, bano, sala con sofa, televisor y una habitacion con cama doble y una cama sencilla.'
        ELSE a.Descripcion
    END,
    Capacidad = CASE a.Nombre
        WHEN 'Alojamiento 2' THEN 8
        WHEN 'Alojamiento 4' THEN 3
        ELSE a.Capacidad
    END
FROM Alojamientos a
INNER JOIN Sitios s ON s.Id = a.SitioId
WHERE s.Nombre = 'Sede Recreativa Gonzalo Morante'
  AND a.Nombre IN (
      'Alojamiento 1',
      'Alojamiento 2',
      'Alojamiento 3 Tipo A',
      'Alojamiento 4',
      'Alojamiento 5 Tipo B',
      'Alojamiento 6 Tipo B'
  );
GO

IF NOT EXISTS (SELECT 1 FROM Tarifas)
BEGIN
    INSERT INTO Tarifas (SitioId, AlojamientoId, TemporadaId, NumeroPersonasDesde, NumeroPersonasHasta, ValorNoche, ValorPersonaAdicional, Moneda, Activo)
    SELECT s.Id, a.Id, t.Id, 1, 1, 63000, 0, 'COP', 1
    FROM Alojamientos a
    INNER JOIN Sitios s ON s.Id = a.SitioId
    INNER JOIN Temporadas t ON t.Activo = 1
    WHERE s.Nombre = 'Edificio Suramericana'
      AND a.Capacidad >= 1;

    INSERT INTO Tarifas (SitioId, AlojamientoId, TemporadaId, NumeroPersonasDesde, NumeroPersonasHasta, ValorNoche, ValorPersonaAdicional, Moneda, Activo)
    SELECT s.Id, a.Id, t.Id, 2, 2, 75000, 0, 'COP', 1
    FROM Alojamientos a
    INNER JOIN Sitios s ON s.Id = a.SitioId
    INNER JOIN Temporadas t ON t.Activo = 1
    WHERE s.Nombre = 'Edificio Suramericana'
      AND a.Capacidad >= 2;

    INSERT INTO Tarifas (SitioId, AlojamientoId, TemporadaId, NumeroPersonasDesde, NumeroPersonasHasta, ValorNoche, ValorPersonaAdicional, Moneda, Activo)
    SELECT s.Id, a.Id, t.Id, 1,
        CASE
            WHEN a.Nombre = 'Apartamento 202' THEN 8
            ELSE 6
        END,
        CASE
            WHEN s.Nombre = 'Edificio Reina 1' AND a.Nombre IN ('Apartamento 301', 'Apartamento 401') THEN 89000
            WHEN s.Nombre = 'Edificio Reina 1' AND a.Nombre = 'Apartamento 202' THEN 103000
            ELSE 0
        END,
        0,
        'COP',
        1
    FROM Alojamientos a
    INNER JOIN Sitios s ON s.Id = a.SitioId
    INNER JOIN Temporadas t ON t.EsAlta = 0 AND t.Activo = 1
    WHERE s.Nombre = 'Edificio Reina 1';

    INSERT INTO Tarifas (SitioId, AlojamientoId, TemporadaId, NumeroPersonasDesde, NumeroPersonasHasta, ValorNoche, ValorPersonaAdicional, Moneda, Activo)
    SELECT s.Id, a.Id, t.Id, 1,
        CASE
            WHEN a.Nombre = 'Apartamento 202' THEN 8
            ELSE 6
        END,
        CASE
            WHEN s.Nombre = 'Edificio Reina 1' AND a.Nombre IN ('Apartamento 301', 'Apartamento 401') THEN 124000
            WHEN s.Nombre = 'Edificio Reina 1' AND a.Nombre = 'Apartamento 202' THEN 143000
            ELSE 0
        END,
        0,
        'COP',
        1
    FROM Alojamientos a
    INNER JOIN Sitios s ON s.Id = a.SitioId
    INNER JOIN Temporadas t ON t.EsAlta = 1 AND t.Activo = 1
    WHERE s.Nombre = 'Edificio Reina 1';

    INSERT INTO Tarifas (SitioId, AlojamientoId, TemporadaId, NumeroPersonasDesde, NumeroPersonasHasta, ValorNoche, ValorPersonaAdicional, Moneda, Activo)
    SELECT s.Id, a.Id, t.Id, 1, 4,
        CASE
            WHEN a.CantidadHabitaciones >= 2 THEN 37000
            ELSE 27000
        END,
        11000,
        'COP',
        1
    FROM Alojamientos a
    INNER JOIN Sitios s ON s.Id = a.SitioId
    INNER JOIN Temporadas t ON t.EsAlta = 0 AND t.Activo = 1
    WHERE s.Nombre IN (
        'Sede Recreativa Villeta',
        'Sede Recreativa El Placer',
        'Sede Recreativa Gonzalo Morante',
        'Sede Recreativa Tablones',
        'Sede Recreativa Manguruma'
    );

    INSERT INTO Tarifas (SitioId, AlojamientoId, TemporadaId, NumeroPersonasDesde, NumeroPersonasHasta, ValorNoche, ValorPersonaAdicional, Moneda, Activo)
    SELECT s.Id, a.Id, t.Id, 1, 4,
        CASE
            WHEN a.CantidadHabitaciones >= 2 THEN 90000
            ELSE 70000
        END,
        16000,
        'COP',
        1
    FROM Alojamientos a
    INNER JOIN Sitios s ON s.Id = a.SitioId
    INNER JOIN Temporadas t ON t.EsAlta = 1 AND t.Activo = 1
    WHERE s.Nombre IN (
        'Sede Recreativa Villeta',
        'Sede Recreativa El Placer',
        'Sede Recreativa Gonzalo Morante',
        'Sede Recreativa Tablones',
        'Sede Recreativa Manguruma'
    );
END;
GO
