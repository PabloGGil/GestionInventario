using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Keyless]
[Table("rol_operacion", Schema = "schinv")]
public partial class Rol_operacion
{
    [Key]
    public int id { get; set; }
    public int rolId { get; set; }

    public int operacionId { get; set; }
}
