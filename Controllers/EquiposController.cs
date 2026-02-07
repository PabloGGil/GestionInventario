using GestionInventario.Datos;
using Microsoft.AspNetCore.Mvc;

namespace GestionInventario.Controllers
{
    public class EquiposController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        public EquiposController(ApplicationDbContext contexto)
        {
            _contexto = contexto;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
