using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Table("puesto", Schema = "schinv")]
public partial class Puesto
{
    //[Key]
    //public int Id { get; set; }

    //public string nombre { get; set; } = null!;

    //public string? descripcion { get; set; }


    //[ForeignKey("duenio")]
    //[InverseProperty("persona")]

    //public int? duenio { get; set; }
    //public persona persona { get; set; } 

    //[ForeignKey("responsable")]
    //[InverseProperty("persona")]
    //public int? responsable { get; set; }

    //[InverseProperty("puesto")]
    //public virtual ICollection<equipo> equipos { get; set; } = new List<equipo>();

    public int id { get; set; }
    public string nombre { get; set; } = null!; 
    public string? descripcion { get; set; }

   
    public int? DuenioId { get; set; } = 0;
    public Persona? Duenio { get; set; }      
    
    public int? ResponsableId { get; set; } = 0;
    public Persona? Responsable { get; set; }

  
    public virtual IEnumerable<equipo> equipos { get; set; } = new List<equipo>();
}
