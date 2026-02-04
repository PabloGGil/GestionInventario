using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Table("tipo_persona", Schema = "schinv")]
public partial class tipo_persona
{
    [Key]
    public int id_tipopersona { get; set; }

    public string? nombre { get; set; }

    public string? descripcion { get; set; }

    public int? tipo { get; set; }
}
