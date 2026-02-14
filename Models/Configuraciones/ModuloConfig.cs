using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionInventario.Models.Configuraciones
{
    public class ModuloConfig : IEntityTypeConfiguration<Modulo>
    {

        public void Configure(EntityTypeBuilder<Modulo> builder)
        {

            builder.HasKey(e => e.id).HasName("modulo_pkey");

            builder.HasMany(m => m.operaciones)
                .WithOne(m => m.Modulo)
                .HasForeignKey(l => l.moduloId)
                .OnDelete(DeleteBehavior.ClientSetNull); 

            

        }
    }


}
