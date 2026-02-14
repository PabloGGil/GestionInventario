using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Models;

[Table("persona", Schema = "schinv")]
public partial class Persona
{
    [Key]
    public int Id { get; set; }

    public string nombre { get; set; } = null!;

    public string? username { get; set; }

    public string password { get; set; } = null!;
    public int rolId { get; set; }
    public int? tipo { get; set; }
    //propiedades de navegacion
    public List<Puesto> PuestosDuenio { get; set; }=new List<Puesto>();
    public List<Puesto> PuestosResponsable { get; set; } = new List<Puesto>();
    public List<Rol> Roles { get; set; }= new List<Rol>();
}
