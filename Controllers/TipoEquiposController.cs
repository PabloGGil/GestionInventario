using GestionInventario.Datos;
using GestionInventario.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace GestionInventario.Controllers
{
    public class TipoEquiposController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        public bitacora datoBitacora;
        public TipoEquiposController(ApplicationDbContext contexto)
        {
            _contexto = contexto;
            datoBitacora=new bitacora();
            datoBitacora.fecha = DateTime.Now;
            datoBitacora.objetoAfectado = "Tabla Tipo-Equipo";
            datoBitacora.usuario = "aca va el usuario logiado";
            datoBitacora.ipAddr = "localAddr";
            datoBitacora.accion = "";
            datoBitacora.DetallesCambio = "";
        }

        // GET: Tipos de equipo
        public async Task<IActionResult> Index()
        {
            var tipoEquipos = await _contexto.tipo_equipos.ToArrayAsync();
            return View(tipoEquipos);
        }

        // GET: Tipos de equipo/detalle/id
        public async Task<IActionResult> Detalle(int ? id)
        {
            if (id == null) return NotFound();

            var tipoEquipos= await _contexto.tipo_equipos
                .Include(c=>c.equipos)
                .FirstOrDefaultAsync(m=> m.id_tipo==id);

            if (tipoEquipos == null) return NotFound();

            return View(tipoEquipos);
        }

        // GET: Tipo Equipos
        public IActionResult Crear()
        {
            return View();
        }

        //POST: Tipo Equipos /Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear([Bind("nombre","descripcion" )]tipo_equipo tequipo)
        {
            if (_contexto.tipo_equipos.Any(a => a.nombre == tequipo.nombre))
            {
                ModelState.AddModelError("nombre", "Ya existe un artículo con este nombre");
            }
            if (ModelState.IsValid)
            {
                tequipo.estado = 1;
                datoBitacora.accion = "Crear";
                datoBitacora.DetallesCambio = "anterior: Nada, Nuevo:" + JsonConvert.SerializeObject(tequipo);
                _contexto.Add(tequipo);
                _contexto.Add(datoBitacora);
                await _contexto.SaveChangesAsync();
                
                //await datoBitacora
                return RedirectToAction("Index");
            }
            return View();
        }

        // GET: Tipo Equipos
        public async Task<IActionResult> Editar(int? id)
        {
            if(id==null) return NotFound();
            var tipoEquipo = await _contexto.tipo_equipos.FindAsync(id);
            if(tipoEquipo == null) return NotFound();

            return View(tipoEquipo);
        }

        //POST: Tipo Equipos /Editar/id
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id,[Bind("nombre", "descripcion","estado")] tipo_equipo tequipo)
        {   
            
            if(id!=tequipo.id_tipo) return NotFound();

            if (_contexto.tipo_equipos.Any(a => a.nombre == tequipo.nombre))
            {
                ModelState.AddModelError("nombre", "Ya existe un artículo con este nombre");
            }
            if (ModelState.IsValid)
            {
                tequipo.estado = 1;
                _contexto.Update(tequipo);
                datoBitacora.accion = "Editar";
                datoBitacora.DetallesCambio = "anterior: Nada, Nuevo:" + JsonConvert.SerializeObject(tequipo);
                _contexto.Update(datoBitacora);
                 await _contexto.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        [HttpGet]
        public IActionResult Borrar(int? id)
        {

            if (id == null)
            {
                return View();
            }
            //var tipo = _contexto.
            var teq = _contexto.tipo_equipos.FirstOrDefault(t => t.id_tipo == id);
            teq.estado = 0;
            _contexto.tipo_equipos.Update(teq);
            datoBitacora.accion = "Borrar";
            datoBitacora.DetallesCambio = "anterior: " + JsonConvert.SerializeObject(teq);
            _contexto.Update(datoBitacora);
            _contexto.SaveChanges();
            return RedirectToAction(nameof(Index));

            //return View();
        }
    }
}
