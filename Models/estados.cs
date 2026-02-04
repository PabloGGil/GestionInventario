using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionInventario.Models
{
    [Table("estados", Schema = "schinv")]

    public class estados
    {
        [Key]
        public int Id { get; set; }
        public string nombre { get; set; }
        public string ? descripcion { get; set; }

        public List<equipo> equipos { get; set; } = new List<equipo>();
    }
}
