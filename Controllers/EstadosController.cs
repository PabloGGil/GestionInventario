using GestionInventario.Datos;
using GestionInventario.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace GestionInventario.Controllers
{
    public class EstadosController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        public Bitacora datoBitacora;
        public EstadosController(ApplicationDbContext contexto)
        {
            _contexto = contexto;
            datoBitacora = new Bitacora();
            datoBitacora.fecha = DateTime.Now;
            datoBitacora.objetoAfectado = "Tabla Estados";
            datoBitacora.usuario = "aca va el usuario logiado";
            datoBitacora.ipAddr = "localAddr";
            datoBitacora.accion = "";
            datoBitacora.DetallesCambio = "";
        }

        // GET: Tipos de equipo
        public async Task<IActionResult> Index()
        {
            var estados = await _contexto.estados.ToArrayAsync();
            return View(estados);
        }

        // GET: Tipos de equipo/detalle/id
        public async Task<IActionResult> Detalle(int? id)
        {
            if (id == null) return NotFound();

            var estados = await _contexto.estados
                //.Include(c => c.equipos)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (estados == null) return NotFound();

            return View(estados);
        }

        // GET: Tipo Equipos
        public IActionResult Crear()
        {
            return View();
        }

        //POST: Estados /Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear([Bind("nombre", "descripcion")] Estados estado)
        {
            if (_contexto.tipo_equipos.Any(a => a.nombre == estado.nombre))
            {
                ModelState.AddModelError("nombre", "Ya existe un estado con este nombre");
            }
            if (ModelState.IsValid)
            {
               
                datoBitacora.accion = "Crear";
                datoBitacora.DetallesCambio = "anterior: Nada, Nuevo:" + JsonConvert.SerializeObject(estado);
                _contexto.Add(estado);
                _contexto.Add(datoBitacora);
                await _contexto.SaveChangesAsync();

                //await datoBitacora
                return RedirectToAction("Index");
            }
            return View();
        }

        // GET: Estados / editar
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null) return NotFound();
            var estadoX = await _contexto.estados.FindAsync(id);
            if (estadoX == null) return NotFound();

            return View(estadoX);
        }

        //POST: Estados /Editar/id
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("nombre", "descripcion")] Estados estadoX)
        {

            if (id != estadoX.Id) return NotFound();

            if (_contexto.tipo_equipos.Any(a => a.nombre == estadoX.nombre))
            {
                ModelState.AddModelError("nombre", "Ya existe un Estado con este nombre");
            }
            if (ModelState.IsValid)
            {
                
                _contexto.Update(estadoX);
                datoBitacora.accion = "Editar";
                datoBitacora.DetallesCambio = "anterior: Nada, Nuevo:" + JsonConvert.SerializeObject(estadoX);
                _contexto.Update(datoBitacora);
                await _contexto.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        [HttpGet]
        // Estados/Borrar
        public IActionResult Borrar(int? id)
        {

            if (id == null)
            {
                return View();
            }
            
            var estadoX = _contexto.estados.FirstOrDefault(t => t.Id == id);
            if (estadoX ==null) return NotFound();
            _contexto.estados.Update(estadoX);
            datoBitacora.accion = "Borrar";
            datoBitacora.DetallesCambio = "anterior: " + JsonConvert.SerializeObject(estadoX);
            _contexto.Update(datoBitacora);
            _contexto.SaveChanges();
            return RedirectToAction(nameof(Index));

            //return View();
        }
    }
}
