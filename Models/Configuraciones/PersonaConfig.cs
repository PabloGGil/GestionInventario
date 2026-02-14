using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionInventario.Models.Configuraciones
{
    public class PersonaConfig : IEntityTypeConfiguration<Persona>
    {

        public void Configure(EntityTypeBuilder<Persona> builder)
        {

            builder.HasKey(e => e.Id).HasName("persona_pkey");

            builder.HasMany(m => m.Roles)
                .WithOne(m => m.Persona)
                .HasForeignKey(l => l.personaId)
                .OnDelete(DeleteBehavior.ClientSetNull);



        }
    }


}
