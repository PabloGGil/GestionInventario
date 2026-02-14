using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Table("modulo", Schema = "schinv")]
public partial class Modulo
{
    [Key]
    public int id { get; set; }
    public string nombre { get; set; } = null!;
    

    // propiedad de navegacion
    public List< Operacion> ? operaciones;
}