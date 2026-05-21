:setvar DatabaseName "ReservasFodunDb"

/*
    Script maestro de base de datos.

    Ejecutar en SQL Server Management Studio con SQLCMD Mode activado.
    Menu: Query > SQLCMD Mode.

    Este archivo crea la base de datos, aplica el esquema generado por Entity Framework,
    carga datos iniciales, corrige tarifas del anexo y crea los procedimientos almacenados.
*/

IF DB_ID(N'$(DatabaseName)') IS NULL
BEGIN
    EXEC('CREATE DATABASE [$(DatabaseName)]');
END;
GO

USE [$(DatabaseName)];
GO

:r .\00_Esquema_BaseDeDatos.sql
:r .\Sitios_Alojamientos_Tarifas.sql
:r .\Actualizar_Tarifas_Segun_Anexo.sql
:r .\SP_HabitacionesDisponiblesPorFechas.sql
:r .\SP_HabitacionesDisponiblesPorFechasYPersonas.sql
:r .\SP_ConsultarTarifa.sql
:r .\SP_CalcularValorReserva.sql

SELECT 'Base de datos creada y configurada correctamente.' AS Resultado;
GO
