using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Table("operacion", Schema = "schinv")]

public class Operacion
{
    [Key]
    public int id { get; set; }
    public string nombre { get; set; } = null!;
    public int moduloId { get; set; }

    // Propiedad de navegacion
        public Modulo ? Modulo { get; set; }
    public List<Rol_operacion> RolesOperaciones { get; set; }
}


