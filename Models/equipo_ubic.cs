using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Keyless]
[Table("equipo_ubic", Schema = "schinv")]
public partial class equipo_ubic
{
    public int? id_equipo { get; set; }

    public int? Id { get; set; }
}
