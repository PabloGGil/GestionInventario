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
    public int rolId { get; set; } // FK a rol

    public int operacionId { get; set; }  // FK a operacion

    //propiedades de navegacion

    public Rol Rol { get; set; }
    public Operacion Operacion {  get; set; }
}
