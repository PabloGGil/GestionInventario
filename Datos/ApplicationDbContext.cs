using System;
using System.Collections.Generic;
using System.Reflection;
using GestionInventario.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Datos;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

   

    public virtual DbSet<Bitacora> bitacoras { get; set; }

    public virtual DbSet<Equipo> equipos { get; set; }

    public virtual DbSet<equipo_ubic> equipo_ubics { get; set; }
    public virtual DbSet<Estados> estados { get; set; }
    public virtual DbSet<Modulo> Modulos { get; set; }
    public virtual DbSet<Rol> roles { get; set; }

    public virtual DbSet<Rol_operacion> Roles_operacion { get; set; }
    public virtual DbSet<Operacion> Operaciones { get; set; }
    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<Proveedor> proveedors { get; set; }

    public virtual DbSet<Puesto> puestos { get; set; }

    public virtual DbSet<TipoEquipo> tipo_equipos { get; set; }

    public virtual DbSet<TipoPersona> tipo_personas { get; set; }

    public virtual DbSet<usr_grupo> usr_grupos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Server=172.28.182.102;Database=inv;Port=5433;User Id=inventario;Password=inventario");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        modelBuilder.Entity<Bitacora>(entity =>
        {
            entity.HasKey(e => e.id).HasName("bitacora_pkey");
        });

        modelBuilder.Entity<Equipo>(entity =>
        {
            entity.HasKey(e => e.id_equipo).HasName("equipo_pkey");

            entity.Property(e => e.id_equipo).HasDefaultValueSql("nextval('schinv.equipo_id_equipo_seq'::regclass)");

            entity.HasOne(d => d.proveedor).WithMany(p => p.equipos).HasConstraintName("fk_proveedor");

            entity.HasOne(d => d.puesto).WithMany(p => p.equipos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_puesto");

            entity.HasOne(d => d.tipo).WithMany(p => p.equipos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tipo_equipo");
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.id).HasName("rol_pkey");
        });


        modelBuilder.Entity<Rol_operacion>(entity =>
        {
            entity.HasKey(e => e.id).HasName("rol_operacion_pkey");
            //entity.HasOne(d => d.proveedor).WithMany(p => p.equipos).HasConstraintName("fk_proveedor");
        });

        modelBuilder.Entity<Operacion>(entity =>
        {
            entity.HasKey(e => e.id).HasName("operacion_pkey");
            //entity.HasOne(d => d.proveedor).WithMany(p => p.equipos).HasConstraintName("fk_proveedor");
        });

        //modelBuilder.Entity<Modulo>(entity =>
        //{
        //    entity.HasKey(e => e.id).HasName("modulo_pkey");
        //    //entity.HasOne(d => d.proveedor).WithMany(p => p.equipos).HasConstraintName("fk_proveedor");
        //});

        modelBuilder.Entity<Rol_operacion>(entity =>
        {
            entity.HasKey(e => e.id).HasName("rol_operacion_pkey");
            //entity.HasOne(d => d.proveedor).WithMany(p => p.equipos).HasConstraintName("fk_proveedor");
        });
        //modelBuilder.Entity<Persona>(entity =>
        //{
        //    entity.HasKey(e => e.Id).HasName("persona_pkey");
        //});

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasKey(e => e.id_proveedor).HasName("proveedor_pkey");
        });

        

        modelBuilder.Entity<TipoEquipo>(entity =>
        {
            entity.HasKey(e => e.id_tipo).HasName("tipo_equipo_pkey");
        });

        modelBuilder.Entity<TipoPersona>(entity =>
        {
            entity.HasKey(e => e.id_tipopersona).HasName("tipo_persona_pkey");
        });

       

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
