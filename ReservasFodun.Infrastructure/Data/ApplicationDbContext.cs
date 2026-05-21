using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ReservasFodun.Domain.Entities;
using ReservasFodun.Infrastructure.Identity;

namespace ReservasFodun.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<UsuarioAplicacion>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Departamento> Departamentos => Set<Departamento>();

    public DbSet<Municipio> Municipios => Set<Municipio>();

    public DbSet<Remitente> Remitentes => Set<Remitente>();

    public DbSet<Sitio> Sitios => Set<Sitio>();

    public DbSet<Alojamiento> Alojamientos => Set<Alojamiento>();

    public DbSet<Temporada> Temporadas => Set<Temporada>();

    public DbSet<Tarifa> Tarifas => Set<Tarifa>();

    public DbSet<Reserva> Reservas => Set<Reserva>();

    public DbSet<ReservaDetalle> ReservaDetalles => Set<ReservaDetalle>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Departamento>(entity =>
        {
            entity.ToTable("Departamentos");
            entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(e => e.CodigoDane).HasMaxLength(10);
        });

        builder.Entity<Municipio>(entity =>
        {
            entity.ToTable("Municipios");
            entity.Property(e => e.Nombre).HasMaxLength(120).IsRequired();
            entity.Property(e => e.CodigoDane).HasMaxLength(10);

            entity.HasOne(e => e.Departamento)
                .WithMany(e => e.Municipios)
                .HasForeignKey(e => e.DepartamentoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Remitente>(entity =>
        {
            entity.ToTable("Remitentes");
            entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
            entity.Property(e => e.ServidorSmtp).HasMaxLength(150).IsRequired();
            entity.Property(e => e.UsuarioSmtp).HasMaxLength(150).IsRequired();
            entity.Property(e => e.ClaveSmtp).HasMaxLength(300).IsRequired();
        });

        builder.Entity<Sitio>(entity =>
        {
            entity.ToTable("Sitios");
            entity.Property(e => e.Nombre).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Descripcion).HasMaxLength(1500).IsRequired();
            entity.Property(e => e.TipoSitio).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Ubicacion).HasMaxLength(150).IsRequired();
            entity.Property(e => e.ImagenUrl).HasMaxLength(500);
        });

        builder.Entity<Alojamiento>(entity =>
        {
            entity.ToTable("Alojamientos");
            entity.Property(e => e.Nombre).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Descripcion).HasMaxLength(1200).IsRequired();
            entity.Property(e => e.TipoAlojamiento).HasMaxLength(60).IsRequired();

            entity.HasOne(e => e.Sitio)
                .WithMany(e => e.Alojamientos)
                .HasForeignKey(e => e.SitioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Temporada>(entity =>
        {
            entity.ToTable("Temporadas");
            entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
        });

        builder.Entity<Tarifa>(entity =>
        {
            entity.ToTable("Tarifas");
            entity.Property(e => e.ValorNoche).HasColumnType("decimal(18,2)");
            entity.Property(e => e.ValorPersonaAdicional).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Moneda).HasMaxLength(3).IsRequired();

            entity.HasOne(e => e.Sitio)
                .WithMany(e => e.Tarifas)
                .HasForeignKey(e => e.SitioId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Alojamiento)
                .WithMany(e => e.Tarifas)
                .HasForeignKey(e => e.AlojamientoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Temporada)
                .WithMany(e => e.Tarifas)
                .HasForeignKey(e => e.TemporadaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Reserva>(entity =>
        {
            entity.ToTable("Reservas");
            entity.Property(e => e.UsuarioId).HasMaxLength(450).IsRequired();
            entity.Property(e => e.ValorLavanderia).HasColumnType("decimal(18,2)");
            entity.Property(e => e.ValorTotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Moneda).HasMaxLength(3).IsRequired();
            entity.Property(e => e.Estado).HasMaxLength(30).IsRequired();

            entity.HasOne(e => e.Sitio)
                .WithMany(e => e.Reservas)
                .HasForeignKey(e => e.SitioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ReservaDetalle>(entity =>
        {
            entity.ToTable("ReservaDetalles");
            entity.Property(e => e.ValorNoche).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Moneda).HasMaxLength(3).IsRequired();

            entity.HasOne(e => e.Reserva)
                .WithMany(e => e.Detalles)
                .HasForeignKey(e => e.ReservaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Alojamiento)
                .WithMany(e => e.ReservaDetalles)
                .HasForeignKey(e => e.AlojamientoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<UsuarioAplicacion>(entity =>
        {
            entity.HasOne(e => e.Departamento)
                .WithMany()
                .HasForeignKey(e => e.DepartamentoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Municipio)
                .WithMany()
                .HasForeignKey(e => e.MunicipioId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
