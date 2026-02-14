using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Table("proveedor", Schema = "schinv")]
public partial class Proveedor
{
    [Key]
    public int id_proveedor { get; set; }

    public string? nombre { get; set; }

    public string? referente { get; set; }

    public string? telefono { get; set; }

    public string? direccion { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? timestamp { get; set; }

    [InverseProperty("proveedor")]
    public virtual ICollection<Equipo> equipos { get; set; } = new List<Equipo>();
}
