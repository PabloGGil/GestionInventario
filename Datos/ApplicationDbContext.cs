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

   

    public virtual DbSet<bitacora> bitacoras { get; set; }

    public virtual DbSet<equipo> equipos { get; set; }

    public virtual DbSet<equipo_ubic> equipo_ubics { get; set; }
    public virtual DbSet<estados> estados { get; set; }
    public virtual DbSet<grupo> grupos { get; set; }

    public virtual DbSet<perm_tipo> perm_tipos { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<proveedor> proveedors { get; set; }

    public virtual DbSet<Puesto> puestos { get; set; }

    public virtual DbSet<tipo_equipo> tipo_equipos { get; set; }

    public virtual DbSet<tipo_persona> tipo_personas { get; set; }

    public virtual DbSet<usr_grupo> usr_grupos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Server=172.28.182.102;Database=inv;Port=5433;User Id=inventario;Password=inventario");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        modelBuilder.Entity<bitacora>(entity =>
        {
            entity.HasKey(e => e.id).HasName("bitacora_pkey");
        });

        modelBuilder.Entity<equipo>(entity =>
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

        modelBuilder.Entity<grupo>(entity =>
        {
            entity.HasKey(e => e.id_grupo).HasName("grupos_pkey");
            //entity.HasOne(d => d.proveedor).WithMany(p => p.equipos).HasConstraintName("fk_proveedor");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("persona_pkey");
        });

        modelBuilder.Entity<proveedor>(entity =>
        {
            entity.HasKey(e => e.id_proveedor).HasName("proveedor_pkey");
        });

        

        modelBuilder.Entity<tipo_equipo>(entity =>
        {
            entity.HasKey(e => e.id_tipo).HasName("tipo_equipo_pkey");
        });

        modelBuilder.Entity<tipo_persona>(entity =>
        {
            entity.HasKey(e => e.id_tipopersona).HasName("tipo_persona_pkey");
        });

       

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
