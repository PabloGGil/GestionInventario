using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Table("tipo_equipo", Schema = "schinv")]
public partial class tipo_equipo
{
    [Key]
    public int id_tipo { get; set; }

    public string? nombre { get; set; }

    public string? descripcion { get; set; }


    public int? estado { get; set; }

    [InverseProperty("tipo")]
    public virtual ICollection<equipo> equipos { get; set; } = new List<equipo>();
}
