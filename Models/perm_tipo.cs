using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Keyless]
[Table("perm_tipo", Schema = "schinv")]
public partial class perm_tipo
{
    public int? id_grupo { get; set; }

    public int? id_tipo { get; set; }
}
