using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionInventario.Models.Configuraciones
{
    public class EquipoConfig : IEntityTypeConfiguration<Equipo>
    {

        public void Configure(EntityTypeBuilder<Equipo> builder)
        {

            builder.HasKey(e => e.id_equipo).HasName("equipo_pkey");

            builder.Property(e => e.id_equipo).HasDefaultValueSql("nextval('schinv.equipo_id_equipo_seq'::regclass)");

            builder.HasOne(d => d.proveedor)
                .WithMany(p => p.equipos)
                .HasConstraintName("fk_proveedor");

            builder.HasOne(d => d.puesto).WithMany(p => p.equipos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_puesto");

            builder.HasOne(d => d.tipo).WithMany(p => p.equipos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tipo_equipo");

          



        }
    }


}
