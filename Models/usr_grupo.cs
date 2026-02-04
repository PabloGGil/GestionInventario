using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Keyless]
[Table("usr_grupo", Schema = "schinv")]
public partial class usr_grupo
{
    public int? id_grupo { get; set; }

    public int? id_usuario { get; set; }
}
