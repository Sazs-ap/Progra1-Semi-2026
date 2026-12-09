using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ProyectoFinalSistemaDeRegistroMaferrerWeb.Models;

public partial class MaferrerDbContext : DbContext
{
    public MaferrerDbContext()
    {
    }

    public MaferrerDbContext(DbContextOptions<MaferrerDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aportacione> Aportaciones { get; set; }

    public virtual DbSet<Aviso> Avisos { get; set; }

    public virtual DbSet<Habitante> Habitantes { get; set; }

    public virtual DbSet<Incidente> Incidentes { get; set; }

    public virtual DbSet<Reservacione> Reservaciones { get; set; }

    public virtual DbSet<Vehiculo> Vehiculos { get; set; }

    public virtual DbSet<Visitante> Visitantes { get; set; }

    public virtual DbSet<Vivienda> Viviendas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=MaferrerDB;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aportacione>(entity =>
        {
            entity.HasKey(e => e.IdAportacion);

            entity.ToTable("aportaciones");

            entity.Property(e => e.IdAportacion).HasColumnName("idAportacion");
            entity.Property(e => e.Concepto)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("concepto");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.IdHabitantes).HasColumnName("idHabitantes");
            entity.Property(e => e.Monto)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("monto");
            entity.Property(e => e.NumComprobante)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("numComprobante");

            entity.HasOne(d => d.IdHabitantesNavigation).WithMany(p => p.Aportaciones)
                .HasForeignKey(d => d.IdHabitantes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_aportaciones_habitantes");
        });

        modelBuilder.Entity<Aviso>(entity =>
        {
            entity.HasKey(e => e.IdAviso).HasName("PK__avisos__D2A09AEF476CC3C6");

            entity.ToTable("avisos");

            entity.Property(e => e.IdAviso).HasColumnName("idAviso");
            entity.Property(e => e.Contenido)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("contenido");
            entity.Property(e => e.FechaPublicacion)
                .HasColumnType("datetime")
                .HasColumnName("fechaPublicacion");
            entity.Property(e => e.Prioridad)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("prioridad");
            entity.Property(e => e.Titulo)
                .HasMaxLength(120)
                .IsUnicode(false)
                .HasColumnName("titulo");
        });

        modelBuilder.Entity<Habitante>(entity =>
        {
            entity.HasKey(e => e.IdHabitantes);

            entity.ToTable("habitantes");

            entity.Property(e => e.IdHabitantes).HasColumnName("idHabitantes");
            entity.Property(e => e.Codigo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("código");
            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("direccion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<Incidente>(entity =>
        {
            entity.Property(e => e.Descripcion)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IdHabitantes).HasColumnName("idHabitantes");
            entity.Property(e => e.Lugar)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdHabitantesNavigation).WithMany(p => p.Incidentes)
                .HasForeignKey(d => d.IdHabitantes)
                .HasConstraintName("FK_Incidentes_habitantes");
        });

        modelBuilder.Entity<Reservacione>(entity =>
        {
            entity.HasKey(e => e.IdReservacion).HasName("PK__reservac__C813D8AD984A9966");

            entity.ToTable("reservaciones");

            entity.Property(e => e.IdReservacion).HasColumnName("idReservacion");
            entity.Property(e => e.AreaComun)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("areaComun");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.FechaEvento).HasColumnName("fechaEvento");
            entity.Property(e => e.HoraFin)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("horaFin");
            entity.Property(e => e.HoraInicio)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("horaInicio");
            entity.Property(e => e.IdHabitantes).HasColumnName("idHabitantes");

            entity.HasOne(d => d.IdHabitantesNavigation).WithMany(p => p.Reservaciones)
                .HasForeignKey(d => d.IdHabitantes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__reservaci__idHab__628FA481");
        });

        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.HasKey(e => e.IdVehiculo).HasName("PK__vehiculo__48682970C5C4E20C");

            entity.ToTable("vehiculos");

            entity.Property(e => e.IdVehiculo).HasColumnName("idVehiculo");
            entity.Property(e => e.Color)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("color");
            entity.Property(e => e.IdHabitantes).HasColumnName("idHabitantes");
            entity.Property(e => e.Marbete)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("marbete");
            entity.Property(e => e.Marca)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("marca");
            entity.Property(e => e.Modelo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("modelo");
            entity.Property(e => e.Placa)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("placa");

            entity.HasOne(d => d.IdHabitantesNavigation).WithMany(p => p.Vehiculos)
                .HasForeignKey(d => d.IdHabitantes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__vehiculos__idHab__5FB337D6");
        });

        modelBuilder.Entity<Visitante>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.HoraEntrada)
                .HasColumnType("datetime")
                .HasColumnName("hora_entrada");
            entity.Property(e => e.HoraSalida)
                .HasColumnType("datetime")
                .HasColumnName("hora_salida");
            entity.Property(e => e.IdHabitantes).HasColumnName("idHabitantes");
            entity.Property(e => e.Motivo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("motivo");
            entity.Property(e => e.NombreVisitante)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre_visitante");
            entity.Property(e => e.NumeroCasa)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("numero_casa");

            entity.HasOne(d => d.IdHabitantesNavigation).WithMany(p => p.Visitantes)
                .HasForeignKey(d => d.IdHabitantes)
                .HasConstraintName("FK_Visitantes_habitantes");
        });

        modelBuilder.Entity<Vivienda>(entity =>
        {
            entity.HasKey(e => e.IdVivienda).HasName("PK__vivienda__42C575FC2F2525CD");

            entity.ToTable("viviendas");

            entity.Property(e => e.IdVivienda).HasColumnName("idVivienda");
            entity.Property(e => e.CuotaMensual)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("cuotaMensual");
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("estado");
            entity.Property(e => e.IdHabitantes).HasColumnName("idHabitantes");
            entity.Property(e => e.NumeroCasa)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("numeroCasa");
            entity.Property(e => e.Pasaje)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("pasaje");

            entity.HasOne(d => d.IdHabitantesNavigation).WithMany(p => p.Vivienda)
                .HasForeignKey(d => d.IdHabitantes)
                .HasConstraintName("FK__viviendas__idHab__5CD6CB2B");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
