using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Table("grupos", Schema = "schinv")]
public partial class grupo
{
    [Key]
    public int id_grupo { get; set; }

    public string? nombre { get; set; }

    public string? descripcion { get; set; }
}
