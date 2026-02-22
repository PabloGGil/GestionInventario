using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionInventario.Models.Configuraciones
{

    public class RolOperacionConfig : IEntityTypeConfiguration<Rol_operacion>
    {

        public void Configure(EntityTypeBuilder<Rol_operacion> builder)
        {
            builder.ToTable("Rol_operacion", "schinv");
            builder.HasKey(ro => new { ro.rolId, ro.operacionId }).HasName("rol_operacion_pkey");


            builder.HasOne(r=>r.Operacion)
                .WithMany(o=>o.RolesOperaciones)
                .HasForeignKey(ro=>ro.rolId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_rol_operaciones_rol"); 

            builder.HasOne(o => o.Rol)
                .WithMany(r => r.RolesOperaciones)
                .HasForeignKey(ro => ro.operacionId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_rol_operaciones_operacion"); 
        }
    }
}

