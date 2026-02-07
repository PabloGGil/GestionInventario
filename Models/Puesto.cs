using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Table("puesto", Schema = "schinv")]
public partial class Puesto
{
 

    public int id { get; set; }
    public string nombre { get; set; } = null!; 
    public string? descripcion { get; set; }

   
    public int? DuenioId { get; set; } = 0;
    public Persona? Duenio { get; set; }      
    
    public int? ResponsableId { get; set; } = 0;
    public Persona? Responsable { get; set; }

  
    public virtual IEnumerable<equipo> equipos { get; set; } = new List<equipo>();
}
