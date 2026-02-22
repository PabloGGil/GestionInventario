using GestionInventario.Models;
using System.ComponentModel.DataAnnotations;

namespace GestionInventario.ViewModels
{
    public class UsuarioVM
    {
       

            public string nombre { get; set; } = null!;

            public string username { get; set; }

            public string password { get; set; } = null!;
          
        
    }
}
