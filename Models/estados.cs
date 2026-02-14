using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionInventario.Models
{
    [Table("estados", Schema = "schinv")]

    public class Estados
    {
        [Key]
        public int Id { get; set; }
        public string nombre { get; set; } = null!;
        public string ? descripcion { get; set; }

        public List<Equipo> equipos { get; set; } = new List<Equipo>();
    }
}
