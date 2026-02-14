using Microsoft.AspNetCore.Mvc;

namespace GestionInventario.Controllers
{
    public class AccesosController : Controller
    {
        public IActionResult Login(string username, string password)
        {
            return View();
        }
    }
}
