using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Table("rol", Schema = "schinv")]
public partial class Rol
{
    [Key]
    public int id { get; set; }

    public string nombre { get; set; } = null!;

    public string? descripcion { get; set; }
    public int ? personaId { get; set; }
    public Persona ? Persona { get; set; }

    public List<Rol_operacion> RolesOperaciones { get; set; }
}
