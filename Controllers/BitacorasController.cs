using GestionInventario.Datos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionInventario.Controllers
{
    public class BitacorasController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        public BitacorasController(ApplicationDbContext contexto)
        {
            _contexto = contexto;
        }
        public async Task<IActionResult> Index()
        {
            var bitacora = await _contexto.bitacoras.ToListAsync();
            return View(bitacora);
        }
    }
}
