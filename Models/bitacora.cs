using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Table("bitacora", Schema = "schinv")]
public partial class bitacora
{
    [Key]
    public int id { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime fecha { get; set; }

    public string accion { get; set; } = null!;

    public string DetallesCambio { get; set; } = null!;

    public string objetoAfectado { get; set; } = null!;

    public string usuario { get; set; } = null!;

    public string? ipAddr { get; set; }
}
