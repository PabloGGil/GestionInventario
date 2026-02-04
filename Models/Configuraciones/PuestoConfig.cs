using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionInventario.Models.Configuraciones
{
    public class PuestoConfig : IEntityTypeConfiguration<Puesto>
    {
        
        public void Configure(EntityTypeBuilder<Puesto> builder) 
        {

            builder.HasKey(e => e.id).HasName("puesto_pkey");

            builder.HasOne(x => x.Duenio)
            .WithMany(x => x.PuestosDuenio)
            .HasForeignKey(x => x.DuenioId)
            .OnDelete(DeleteBehavior.ClientSetNull);

            builder.HasOne(x => x.Responsable)
            .WithMany(x => x.PuestosResponsable)
            .HasForeignKey(x => x.ResponsableId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        }
    }

  
}
