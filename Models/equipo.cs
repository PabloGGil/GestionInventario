using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Table("equipos", Schema = "schinv")]
public partial class Equipo
{
    [Key]
    public int id_equipo { get; set; }

    public string codigo { get; set; } = null!;

    public string marca { get; set; } = null!;

    public string modelo { get; set; } = null!;

    public string serie { get; set; } = null!;



    [Column(TypeName = "timestamp without time zone")]
    public DateTime fecha_ingreso { get; set; }

    public int tipo_id { get; set; }

    public int puesto_id { get; set; }
    
    
    public int estado_id { get; set; }
    [ForeignKey("estado_id" )]
    public Estados ? estado { get; set; }
    public int? proveedor_id { get; set; }

    [ForeignKey("proveedor_id")]
    [InverseProperty("equipos")]
    public virtual Proveedor? proveedor { get; set; }

    [ForeignKey("puesto_id")]
    [InverseProperty("equipos")]
    public virtual Puesto ? puesto { get; set; } = null!;

    [ForeignKey("tipo_id")]
    [InverseProperty("equipos")]
    public virtual TipoEquipo? tipo { get; set; } = null!;
}
