using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SGParquesNacionalesApp.Models;

public partial class DatabaseContext : DbContext
{
    public DatabaseContext()
    {
    }

    public DatabaseContext(DbContextOptions<DatabaseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Actividad> Actividads { get; set; }

    public virtual DbSet<Canon> Canons { get; set; }

    public virtual DbSet<Concesion> Concesions { get; set; }

    public virtual DbSet<ContratacionActividad> ContratacionActividads { get; set; }

    public virtual DbSet<DescuentoParque> DescuentoParques { get; set; }

    public virtual DbSet<DetalleVentaEntrada> DetalleVentaEntrada { get; set; }

    public virtual DbSet<EmpresaConcesionaria> EmpresaConcesionaria { get; set; }

    public virtual DbSet<Entrada> Entrada { get; set; }

    public virtual DbSet<Especialidad> Especialidads { get; set; }

    public virtual DbSet<EstadoCanon> EstadoCanons { get; set; }

    public virtual DbSet<FeriadoNacional> FeriadoNacionals { get; set; }

    public virtual DbSet<FormaDePago> FormaDePagos { get; set; }

    public virtual DbSet<Guardaparque> Guardaparques { get; set; }

    public virtual DbSet<Guia> Guia { get; set; }

    public virtual DbSet<Habilitacion> Habilitacions { get; set; }

    public virtual DbSet<HabilitacionGuia> HabilitacionGuia { get; set; }

    public virtual DbSet<HistorialTrabajoGuardaparque> HistorialTrabajoGuardaparques { get; set; }

    public virtual DbSet<PagoCanon> PagoCanons { get; set; }

    public virtual DbSet<Parque> Parques { get; set; }

    public virtual DbSet<PrecioParqueTipoVisitante> PrecioParqueTipoVisitantes { get; set; }

    public virtual DbSet<Provincia> Provincia { get; set; }

    public virtual DbSet<PuntoDeVenta> PuntoDeVenta { get; set; }

    public virtual DbSet<Region> Regions { get; set; }

    public virtual DbSet<TipoActividad> TipoActividads { get; set; }

    public virtual DbSet<TipoActividadConcesion> TipoActividadConcesions { get; set; }

    public virtual DbSet<TipoParque> TipoParques { get; set; }

    public virtual DbSet<TipoVisitante> TipoVisitantes { get; set; }

    public virtual DbSet<Venta> Venta { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder.UseSqlServer("Server=localhost;Database=SGParquesNacionales;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Latin1_General_CI_AS");

        modelBuilder.Entity<Actividad>(entity =>
        {
            entity.HasKey(e => e.IdActividad).HasName("PK__Activida__5EAF86A47BF2C347");

            entity.ToTable("Actividad", "Area_Excursiones");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Costo).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CupoMaximo).HasColumnName("Cupo_maximo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.IdParqueNavigation).WithMany(p => p.Actividades)
                .HasForeignKey(d => d.IdParque)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Actividad_Parque");

            entity.HasOne(d => d.IdTipoActividadNavigation).WithMany(p => p.Actividads)
                .HasForeignKey(d => d.IdTipoActividad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Actividad_Tipo");

            entity.HasMany(d => d.IdHabilitacions).WithMany(p => p.IdActividads)
                .UsingEntity<Dictionary<string, object>>(
                    "HabilitacionesPorActividad",
                    r => r.HasOne<Habilitacion>().WithMany()
                        .HasForeignKey("IdHabilitacion")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Habilitacion_por_Actividad_Habilitacion"),
                    l => l.HasOne<Actividad>().WithMany()
                        .HasForeignKey("IdActividad")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Habilitacion_por_Actividad_Actividad"),
                    j =>
                    {
                        j.HasKey("IdActividad", "IdHabilitacion").HasName("PK_Habilitacion_por_Actividad");
                        j.ToTable("Habilitaciones_por_Actividad", "Area_Excursiones");
                    });
        });

        modelBuilder.Entity<Canon>(entity =>
        {
            entity.HasKey(e => e.IdCanon).HasName("PK__Canon__6DA7A81A246A0BC6");

            entity.ToTable("Canon", "Area_Negocios");

            entity.Property(e => e.FechaVencimiento).HasColumnName("Fecha_Vencimiento");
            entity.Property(e => e.MontoMensual)
                .HasColumnType("decimal(13, 3)")
                .HasColumnName("Monto_Mensual");

            entity.HasOne(d => d.IdConcesionNavigation).WithMany(p => p.Canons)
                .HasForeignKey(d => d.IdConcesion)
                .HasConstraintName("Fk_Canon_Concesion");

            entity.HasOne(d => d.IdEstadoNavigation).WithMany(p => p.Canons)
                .HasForeignKey(d => d.IdEstado)
                .HasConstraintName("Fk_Canon_Estado_Canon");
        });

        modelBuilder.Entity<Concesion>(entity =>
        {
            entity.HasKey(e => e.IdConcesion).HasName("PK__Concesio__C597420DBFAAA419");

            entity.ToTable("Concesion", "Area_Negocios");

            entity.Property(e => e.FechaFin).HasColumnName("Fecha_Fin");
            entity.Property(e => e.FechaInicio).HasColumnName("Fecha_Inicio");

            entity.HasOne(d => d.IdEmpresaNavigation).WithMany(p => p.Concesions)
                .HasForeignKey(d => d.IdEmpresa)
                .HasConstraintName("Fk_Concesion_Empresa");

            entity.HasOne(d => d.IdParqueNavigation).WithMany(p => p.Concesiones)
                .HasForeignKey(d => d.IdParque)
                .HasConstraintName("Fk_Concesion_Parque");

            entity.HasOne(d => d.IdTipoActividadConcesionNavigation).WithMany(p => p.Concesions)
                .HasForeignKey(d => d.IdTipoActividadConcesion)
                .HasConstraintName("Fk_Concesion_Tipo_Actividad");
        });

        modelBuilder.Entity<ContratacionActividad>(entity =>
        {
            entity.HasKey(e => e.IdContratacion).HasName("PK__Contrata__A7C99665F6747652");

            entity.ToTable("Contratacion_Actividad", "Area_Excursiones");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaContratacion).HasColumnName("Fecha_Contratacion");
            entity.Property(e => e.Monto).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdActividadNavigation).WithMany(p => p.ContratacionActividades)
                .HasForeignKey(d => d.IdActividad)
                .HasConstraintName("FK_Contratacion_Actividad_Actividad");

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.ContratacionActividads)
                .HasForeignKey(d => d.IdVenta)
                .HasConstraintName("FK_Contratacion_Actividad_Venta");
        });

        modelBuilder.Entity<DescuentoParque>(entity =>
        {
            entity.HasKey(e => e.IdDescuento).HasName("PK__Descuent__1BD9CB1BE1745FF1");

            entity.ToTable("Descuento_Parque", "Area_Comercial");

            entity.Property(e => e.IdDescuento).ValueGeneratedOnAdd();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Porcentaje).HasColumnType("decimal(2, 2)");

            entity.HasOne(d => d.IdParqueNavigation).WithMany(p => p.DescuentoParques)
                .HasForeignKey(d => d.IdParque)
                .HasConstraintName("FK__Descuento__IdPar__60A75C0F");
        });

        modelBuilder.Entity<DetalleVentaEntrada>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("PK__Detalle___E43646A564CA6240");

            entity.ToTable("Detalle_Venta_Entrada", "Area_Comercial");

            entity.Property(e => e.Subtotal).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdEntradaNavigation).WithMany(p => p.DetalleVentaEntrada)
                .HasForeignKey(d => d.IdEntrada)
                .HasConstraintName("FK__Detalle_V__IdEnt__59FA5E80");

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.DetalleVentaEntrada)
                .HasForeignKey(d => d.IdVenta)
                .HasConstraintName("FK__Detalle_V__IdVen__59063A47");
        });

        modelBuilder.Entity<EmpresaConcesionaria>(entity =>
        {
            entity.HasKey(e => e.IdEmpresa).HasName("PK__Empresa___5EF4033E7CBDD3FC");

            entity.ToTable("Empresa_Concesionaria", "Area_Negocios");

            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(120)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Entrada>(entity =>
        {
            entity.HasKey(e => e.IdEntrada).HasName("PK__Entrada__BB164DEA3A20FE3E");

            entity.ToTable("Entrada", "Area_Comercial");

            entity.Property(e => e.FechaAcceso).HasColumnName("Fecha_Acceso");
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdParqueNavigation).WithMany(p => p.Entrada)
                .HasForeignKey(d => d.IdParque)
                .HasConstraintName("FK__Entrada__IdParqu__5535A963");

            entity.HasOne(d => d.IdTipoVisitanteNavigation).WithMany(p => p.Entrada)
                .HasForeignKey(d => d.IdTipoVisitante)
                .HasConstraintName("FK__Entrada__IdTipoV__5629CD9C");
        });

        modelBuilder.Entity<Especialidad>(entity =>
        {
            entity.HasKey(e => e.IdEspecialidad).HasName("PK__Especial__693FA0AF9D02FDE3");

            entity.ToTable("Especialidad", "Area_Excursiones");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<EstadoCanon>(entity =>
        {
            entity.HasKey(e => e.IdEstadoCanon).HasName("PK__Estado_C__7B6D5BFC9333EB8E");

            entity.ToTable("Estado_Canon", "Area_Negocios");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<FeriadoNacional>(entity =>
        {
            entity.HasKey(e => e.IdFeriado).HasName("PK__Feriado___8A3082C4128B21C7");

            entity.ToTable("Feriado_Nacional", "Area_Comercial");

            entity.Property(e => e.IdFeriado).ValueGeneratedOnAdd();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<FormaDePago>(entity =>
        {
            entity.HasKey(e => e.IdFormaDePago).HasName("PK__Forma_De__D6593F9E79FDD5BD");

            entity.ToTable("Forma_De_Pago", "Area_Comercial");

            entity.Property(e => e.IdFormaDePago).ValueGeneratedOnAdd();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Guardaparque>(entity =>
        {
            entity.HasKey(e => e.IdGuardaparque).HasName("PK__Guardapa__153C40BFBD988F79");

            entity.ToTable("Guardaparque", "Area_Infraestructura");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Apellido)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Dni)
                .HasColumnType("varbinary(256)")
                .HasColumnName("DNI");
            entity.Property(e => e.FechaEgreso).HasColumnName("Fecha_Egreso");
            entity.Property(e => e.FechaIngreso).HasColumnName("Fecha_Ingreso");
            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.IdParqueNavigation).WithMany(p => p.Guardaparques)
                .HasForeignKey(d => d.IdParque)
                .HasConstraintName("Fk_Guardaparque_Parque");
        });

        modelBuilder.Entity<Guia>(entity =>
        {
            entity.HasKey(e => e.IdGuia);

            entity.ToTable("Guia", "Area_Excursiones");

            entity.Property(e => e.Apellido)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Dni)
                .HasColumnType("varbinary(256)")
                .HasColumnName("DNI");
            entity.Property(e => e.Nombre)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Titulo)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.IdEspecialidadNavigation).WithMany(p => p.Guia)
                .HasForeignKey(d => d.IdEspecialidad)
                .HasConstraintName("FK_Guia_Especialidad");

            entity.HasOne(d => d.IdParqueNavigation).WithMany(p => p.Guia)
                .HasForeignKey(d => d.IdParque)
                .HasConstraintName("FK_Guia_Parque");

            entity.HasMany(d => d.IdActividads).WithMany(p => p.IdGuia)
                .UsingEntity<Dictionary<string, object>>(
                    "GuiasPorActividad",
                    r => r.HasOne<Actividad>().WithMany()
                        .HasForeignKey("IdActividad")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Guia_por_Actividad_Actividad"),
                    l => l.HasOne<Guia>().WithMany()
                        .HasForeignKey("IdGuia")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Guia_por_Actividad_Guia"),
                    j =>
                    {
                        j.HasKey("IdGuia", "IdActividad").HasName("PK_Guia_por_Actividad");
                        j.ToTable("Guias_por_Actividad", "Area_Excursiones");
                    });
        });

        modelBuilder.Entity<Habilitacion>(entity =>
        {
            entity.HasKey(e => e.IdHabilitaciones).HasName("PK__Habilita__70C1ECBB4B6E1650");

            entity.ToTable("Habilitacion", "Area_Excursiones");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<HabilitacionGuia>(entity =>
        {
            entity.HasKey(e => new { e.IdGuia, e.IdHabilitacion });

            entity.ToTable("Habilitacion_Guia", "Area_Excursiones");

            entity.Property(e => e.FechaFinValidez).HasColumnName("Fecha_Fin_Validez");
            entity.Property(e => e.FechaInicioValidez).HasColumnName("Fecha_Inicio_Validez");

            entity.HasOne(d => d.IdGuiaNavigation).WithMany(p => p.HabilitacionGuia)
                .HasForeignKey(d => d.IdGuia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Habilitacion_Guia_Guia");

            entity.HasOne(d => d.IdHabilitacionNavigation).WithMany(p => p.HabilitacionGuia)
                .HasForeignKey(d => d.IdHabilitacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Habilitacion_Guia_Habilitacion");
        });

        modelBuilder.Entity<HistorialTrabajoGuardaparque>(entity =>
        {
            entity.HasKey(e => new { e.IdHistorial, e.IdGuardaparque }).HasName("Pk_Guardaparque_Historial");

            entity.ToTable("Historial_Trabajo_Guardaparque", "Area_Infraestructura");

            entity.Property(e => e.IdHistorial).ValueGeneratedOnAdd();
            entity.Property(e => e.FechaFin).HasColumnName("Fecha_Fin");
            entity.Property(e => e.FechaInicio).HasColumnName("Fecha_Inicio");
            entity.Property(e => e.MotivoEgreso)
                .HasMaxLength(80)
                .IsUnicode(false)
                .HasColumnName("Motivo_Egreso");

            entity.HasOne(d => d.IdGuardaparqueNavigation).WithMany(p => p.HistorialTrabajoGuardaparques)
                .HasForeignKey(d => d.IdGuardaparque)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_Historial_Trabajo_Guardaparque_Guardaparque");

            entity.HasOne(d => d.IdParqueNavigation).WithMany(p => p.HistorialTrabajoGuardaparques)
                .HasForeignKey(d => d.IdParque)
                .HasConstraintName("Fk_Historial_Trabajo_Guardaparque_Parque");
        });

        modelBuilder.Entity<PagoCanon>(entity =>
        {
            entity.HasKey(e => e.IdPagoCanon).HasName("PK__Pago_Can__E90DB98D10010FB8");

            entity.ToTable("Pago_Canon", "Area_Negocios");

            entity.Property(e => e.FechaPago).HasColumnName("Fecha_Pago");
            entity.Property(e => e.MontoAbonado)
                .HasColumnType("decimal(13, 3)")
                .HasColumnName("Monto_Abonado");

            entity.HasOne(d => d.IdCanonNavigation).WithMany(p => p.PagoCanons)
                .HasForeignKey(d => d.IdCanon)
                .HasConstraintName("FK__Pago_Cano__IdCan__1332DBDC");
        });

        modelBuilder.Entity<Parque>(entity =>
        {
            entity.HasKey(e => e.IdParque).HasName("PK__Parque__C6AC8A591F3047E6");

            entity.ToTable("Parque", "Area_Infraestructura");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.Superficie).HasColumnType("decimal(14, 4)");

            entity.HasOne(d => d.IdProvinciaNavigation).WithMany(p => p.Parques)
                .HasForeignKey(d => d.IdProvincia)
                .HasConstraintName("Fk_Parque_Provincia");

            entity.HasOne(d => d.IdTipoParqueNavigation).WithMany(p => p.Parques)
                .HasForeignKey(d => d.IdTipoParque)
                .HasConstraintName("Fk_Parque_TipoParque");
        });

        modelBuilder.Entity<PrecioParqueTipoVisitante>(entity =>
        {
            entity.HasKey(e => e.IdPrecioParqueTipoVis).HasName("PK__Precio_P__EB7878A545204E38");

            entity.ToTable("Precio_Parque_Tipo_Visitante", "Area_Comercial");

            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdParqueNavigation).WithMany(p => p.PrecioParqueTipoVisitantes)
                .HasForeignKey(d => d.IdParque)
                .HasConstraintName("FK__Precio_Pa__IdPar__5CD6CB2B");

            entity.HasOne(d => d.IdTipoVisitanteNavigation).WithMany(p => p.PrecioParqueTipoVisitantes)
                .HasForeignKey(d => d.IdTipoVisitante)
                .HasConstraintName("FK__Precio_Pa__IdTip__5DCAEF64");
        });

        modelBuilder.Entity<Provincia>(entity =>
        {
            entity.HasKey(e => e.IdProvincia).HasName("PK__Provinci__EED74455C928B751");

            entity.ToTable("Provincia", "Area_Infraestructura");

            entity.Property(e => e.Nombre)
                .HasMaxLength(80)
                .IsUnicode(false);

            entity.HasOne(d => d.IdRegionNavigation).WithMany(p => p.Provincia)
                .HasForeignKey(d => d.IdRegion)
                .HasConstraintName("Fk_Provincia_De_Region");
        });

        modelBuilder.Entity<PuntoDeVenta>(entity =>
        {
            entity.HasKey(e => e.IdPuntoDeVenta).HasName("PK__Punto_De__8BFD5076A2B9BC39");

            entity.ToTable("Punto_De_Venta", "Area_Comercial");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Region>(entity =>
        {
            entity.HasKey(e => e.IdRegion).HasName("PK__Region__8CBC09EBBDA1F9A6");

            entity.ToTable("Region", "Area_Infraestructura");

            entity.Property(e => e.Nombre)
                .HasMaxLength(80)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TipoActividad>(entity =>
        {
            entity.HasKey(e => e.IdTipoActividad).HasName("PK__Tipo_Act__A3477EC5C29D3741");

            entity.ToTable("Tipo_Actividad", "Area_Excursiones");

            entity.Property(e => e.IdTipoActividad).HasColumnName("idTipoActividad");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TipoActividadConcesion>(entity =>
        {
            entity.HasKey(e => e.IdTipoActividadConcesion).HasName("PK__Tipo_Act__3624E41ADC3B44BD");

            entity.ToTable("Tipo_Actividad_Concesion", "Area_Negocios");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TipoParque>(entity =>
        {
            entity.HasKey(e => e.IdTipoParque).HasName("PK__Tipo_Par__65BC96E3FE6D120D");

            entity.ToTable("Tipo_Parque", "Area_Infraestructura");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TipoVisitante>(entity =>
        {
            entity.HasKey(e => e.IdTipoVisitante).HasName("PK__Tipo_Vis__DC79A4D3BAABA84E");

            entity.ToTable("Tipo_Visitante", "Area_Comercial");

            entity.Property(e => e.IdTipoVisitante).ValueGeneratedOnAdd();
            entity.Property(e => e.Descripcion)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.IdVenta).HasName("PK__Venta__BC1240BD802B3AEA");

            entity.ToTable("Venta", "Area_Comercial");

            entity.Property(e => e.Total).HasColumnType("decimal(38, 3)");

            entity.HasOne(d => d.IdFormaDePagoNavigation).WithMany(p => p.Venta)
                .HasForeignKey(d => d.IdFormaDePago)
                .HasConstraintName("FK__Venta__IdFormaDe__5070F446");

            entity.HasOne(d => d.IdParqueNavigation).WithMany(p => p.Venta)
                .HasForeignKey(d => d.IdParque)
                .HasConstraintName("FK__Venta__IdParque__4F7CD00D");

            entity.HasOne(d => d.IdPuntoDeVentaNavigation).WithMany(p => p.Venta)
                .HasForeignKey(d => d.IdPuntoDeVenta)
                .HasConstraintName("FK__Venta__IdPuntoDe__4E88ABD4");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
