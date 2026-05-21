IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [TipoDocumento] nvarchar(max) NOT NULL,
    [NumeroDocumento] nvarchar(max) NOT NULL,
    [Nombres] nvarchar(max) NOT NULL,
    [Apellidos] nvarchar(max) NOT NULL,
    [Ciudad] nvarchar(max) NULL,
    [Direccion] nvarchar(max) NULL,
    [NumeroAsociado] nvarchar(max) NULL,
    [Activo] bit NOT NULL,
    [FechaRegistro] datetime2 NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
GO

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
GO

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
GO

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260520002539_InicialIdentity', N'8.0.27');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [AspNetUsers] ADD [AutorizaEnvioCelular] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [AspNetUsers] ADD [AutorizaEnvioCorreo] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [AspNetUsers] ADD [Barrio] nvarchar(max) NULL;
GO

ALTER TABLE [AspNetUsers] ADD [Departamento] nvarchar(max) NULL;
GO

ALTER TABLE [AspNetUsers] ADD [FechaNacimiento] datetime2 NULL;
GO

ALTER TABLE [AspNetUsers] ADD [Municipio] nvarchar(max) NULL;
GO

ALTER TABLE [AspNetUsers] ADD [PreguntaSecreta] nvarchar(max) NULL;
GO

ALTER TABLE [AspNetUsers] ADD [RespuestaSecreta] nvarchar(max) NULL;
GO

ALTER TABLE [AspNetUsers] ADD [TelefonoResidencia] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260520005000_ActualizarCamposUsuario', N'8.0.27');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'Ciudad');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [AspNetUsers] DROP COLUMN [Ciudad];
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'Departamento');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [AspNetUsers] DROP COLUMN [Departamento];
GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'Municipio');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [AspNetUsers] DROP COLUMN [Municipio];
GO

ALTER TABLE [AspNetUsers] ADD [DepartamentoId] int NULL;
GO

ALTER TABLE [AspNetUsers] ADD [MunicipioId] int NULL;
GO

CREATE TABLE [Departamentos] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(100) NOT NULL,
    [CodigoDane] nvarchar(10) NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Departamentos] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Municipios] (
    [Id] int NOT NULL IDENTITY,
    [DepartamentoId] int NOT NULL,
    [Nombre] nvarchar(120) NOT NULL,
    [CodigoDane] nvarchar(10) NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Municipios] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Municipios_Departamentos_DepartamentoId] FOREIGN KEY ([DepartamentoId]) REFERENCES [Departamentos] ([Id]) ON DELETE NO ACTION
);
GO

CREATE INDEX [IX_AspNetUsers_DepartamentoId] ON [AspNetUsers] ([DepartamentoId]);
GO

CREATE INDEX [IX_AspNetUsers_MunicipioId] ON [AspNetUsers] ([MunicipioId]);
GO

CREATE INDEX [IX_Municipios_DepartamentoId] ON [Municipios] ([DepartamentoId]);
GO

ALTER TABLE [AspNetUsers] ADD CONSTRAINT [FK_AspNetUsers_Departamentos_DepartamentoId] FOREIGN KEY ([DepartamentoId]) REFERENCES [Departamentos] ([Id]) ON DELETE NO ACTION;
GO

ALTER TABLE [AspNetUsers] ADD CONSTRAINT [FK_AspNetUsers_Municipios_MunicipioId] FOREIGN KEY ([MunicipioId]) REFERENCES [Municipios] ([Id]) ON DELETE NO ACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260520010524_CrearDepartamentosMunicipios', N'8.0.27');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Sitios] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(150) NOT NULL,
    [Descripcion] nvarchar(1500) NOT NULL,
    [TipoSitio] nvarchar(50) NOT NULL,
    [Ubicacion] nvarchar(150) NOT NULL,
    [ImagenUrl] nvarchar(500) NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Sitios] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Temporadas] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(100) NOT NULL,
    [FechaInicio] datetime2 NOT NULL,
    [FechaFin] datetime2 NOT NULL,
    [EsAlta] bit NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Temporadas] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Alojamientos] (
    [Id] int NOT NULL IDENTITY,
    [SitioId] int NOT NULL,
    [Nombre] nvarchar(120) NOT NULL,
    [Descripcion] nvarchar(1200) NOT NULL,
    [TipoAlojamiento] nvarchar(60) NOT NULL,
    [Capacidad] int NOT NULL,
    [CantidadHabitaciones] int NOT NULL,
    [PermiteLavanderia] bit NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Alojamientos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Alojamientos_Sitios_SitioId] FOREIGN KEY ([SitioId]) REFERENCES [Sitios] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Reservas] (
    [Id] int NOT NULL IDENTITY,
    [UsuarioId] nvarchar(450) NOT NULL,
    [SitioId] int NOT NULL,
    [FechaReserva] datetime2 NOT NULL,
    [FechaLlegada] datetime2 NOT NULL,
    [FechaSalida] datetime2 NOT NULL,
    [NumeroPersonas] int NOT NULL,
    [NumeroHabitaciones] int NOT NULL,
    [ServicioLavanderia] bit NOT NULL,
    [ValorLavanderia] decimal(18,2) NOT NULL,
    [ValorTotal] decimal(18,2) NOT NULL,
    [Moneda] nvarchar(3) NOT NULL,
    [Estado] nvarchar(30) NOT NULL,
    [FechaCreacion] datetime2 NOT NULL,
    CONSTRAINT [PK_Reservas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Reservas_Sitios_SitioId] FOREIGN KEY ([SitioId]) REFERENCES [Sitios] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [Tarifas] (
    [Id] int NOT NULL IDENTITY,
    [SitioId] int NOT NULL,
    [AlojamientoId] int NOT NULL,
    [TemporadaId] int NOT NULL,
    [NumeroPersonasDesde] int NOT NULL,
    [NumeroPersonasHasta] int NOT NULL,
    [ValorNoche] decimal(18,2) NOT NULL,
    [ValorPersonaAdicional] decimal(18,2) NOT NULL,
    [Moneda] nvarchar(3) NOT NULL,
    [Activo] bit NOT NULL,
    CONSTRAINT [PK_Tarifas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Tarifas_Alojamientos_AlojamientoId] FOREIGN KEY ([AlojamientoId]) REFERENCES [Alojamientos] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Tarifas_Sitios_SitioId] FOREIGN KEY ([SitioId]) REFERENCES [Sitios] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Tarifas_Temporadas_TemporadaId] FOREIGN KEY ([TemporadaId]) REFERENCES [Temporadas] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [ReservaDetalles] (
    [Id] int NOT NULL IDENTITY,
    [ReservaId] int NOT NULL,
    [AlojamientoId] int NOT NULL,
    [ValorNoche] decimal(18,2) NOT NULL,
    [NumeroNoches] int NOT NULL,
    [Subtotal] decimal(18,2) NOT NULL,
    [Moneda] nvarchar(3) NOT NULL,
    CONSTRAINT [PK_ReservaDetalles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ReservaDetalles_Alojamientos_AlojamientoId] FOREIGN KEY ([AlojamientoId]) REFERENCES [Alojamientos] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ReservaDetalles_Reservas_ReservaId] FOREIGN KEY ([ReservaId]) REFERENCES [Reservas] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Alojamientos_SitioId] ON [Alojamientos] ([SitioId]);
GO

CREATE INDEX [IX_ReservaDetalles_AlojamientoId] ON [ReservaDetalles] ([AlojamientoId]);
GO

CREATE INDEX [IX_ReservaDetalles_ReservaId] ON [ReservaDetalles] ([ReservaId]);
GO

CREATE INDEX [IX_Reservas_SitioId] ON [Reservas] ([SitioId]);
GO

CREATE INDEX [IX_Tarifas_AlojamientoId] ON [Tarifas] ([AlojamientoId]);
GO

CREATE INDEX [IX_Tarifas_SitioId] ON [Tarifas] ([SitioId]);
GO

CREATE INDEX [IX_Tarifas_TemporadaId] ON [Tarifas] ([TemporadaId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260520020233_CrearModeloReservas', N'8.0.27');
GO

COMMIT;
GO

