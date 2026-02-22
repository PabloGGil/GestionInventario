using GestionInventario.Datos;
using GestionInventario.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace GestionInventario.Controllers
{
    public class PuestosController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        public Bitacora datoBitacora;
        public PuestosController(ApplicationDbContext contexto)
        {
            _contexto = contexto;
            datoBitacora = new Bitacora();
            datoBitacora.fecha = DateTime.Now;
            datoBitacora.objetoAfectado = "Tabla Puesto";
            datoBitacora.usuario = "aca va el usuario logiado";
            datoBitacora.ipAddr = "localAddr";
            datoBitacora.accion = "";
            datoBitacora.DetallesCambio = "";
        }

        // GET: Tipos de equipo
        public async Task<IActionResult> Index()
        {
            ViewBag.Duenio = _contexto.Personas.ToList();

            var puestos= await _contexto.puestos.
                Include(p =>p.Duenio).
                Include(p => p.Responsable).
                Include(p=>p.equipos).
                ToListAsync();
          
            return View(puestos);
        }

        // GET: Tipos de equipo/detalle/id
        public async Task<IActionResult> Detalle(int? id)
        {
            if (id == null) return NotFound();

            var puestos = await _contexto.puestos
                .Include(c => c.equipos)
                .FirstOrDefaultAsync(m => m.id == id);

            if (puestos == null) return NotFound();

            return View(puestos);
        }

        // GET: Crear /
        public IActionResult Crear()
        {
            //ViewBag.Duenio = new SelectList(_contexto.Personas,"id","nombre");
            var personasList = _contexto.Personas?.ToList() ?? new List<Persona>();

            //ViewBag.persona = new SelectList(personasList, "id", "nombre");
            //Console.WriteLine($"Cantidad de personas: {personasList.Count}");
            //var selectListItems = personasList.Select(p => new SelectListItem
            //{
            //    Value = p.Id.ToString(),
            //    Text = p.nombre
            //}).ToList();
            ViewBag.persona = new SelectList(personasList, "Id", "nombre");

            //Console.WriteLine($"ViewBag.persona es null: {ViewBag.persona == null}");
            //Console.WriteLine($"Cantidad en SelectList: {(ViewBag.persona as SelectList)?.Count() ?? 0}");
            return View();
        }

        //POST: Puestos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear([Bind("nombre", "descripcion","DuenioId","ResponsableId")] Puesto puestoX)
        {
            if (_contexto.puestos.Any(a => a.nombre == puestoX.nombre))
            {
                ModelState.AddModelError("nombre", "Ya existe un puesto con este nombre");
                
            }
            if (ModelState.IsValid)
            {
                
                datoBitacora.accion = "Crear";
                datoBitacora.DetallesCambio = "anterior: Nada, Nuevo:" + JsonConvert.SerializeObject(puestoX);
                _contexto.Add(puestoX);
                _contexto.Add(datoBitacora);
                await _contexto.SaveChangesAsync();

                //await datoBitacora
                return RedirectToAction("Index");
            }
            return View();
        }

        // GET: Puestos/Editar
        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null) return NotFound();
            var puestoX = await _contexto.puestos.FindAsync(id);
            if (puestoX == null) return NotFound();
            var personasList = _contexto.Personas?.ToList() ?? new List<Persona>();
            ViewBag.persona = new SelectList(personasList, "Id", "nombre");
            return View(puestoX);
        }

        //POST: Tipo Equipos /Editar/id
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("id","nombre", "descripcion", "DuenioId","ResponsableId")] Puesto puestoX)
        {

            if (id != puestoX.id) return NotFound();

            if (_contexto.tipo_equipos.Any(a => a.nombre == puestoX.nombre))
            {
                ModelState.AddModelError("nombre", "Ya existe un puesto con este nombre");
            }
            if (ModelState.IsValid)
            {
                
                _contexto.Update(puestoX);
                datoBitacora.accion = "Editar";
                datoBitacora.DetallesCambio = "anterior: Nada, Nuevo:" + JsonConvert.SerializeObject(puestoX);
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
                return NotFound();
            }
            //var tipo = _contexto.
            var puestoX = _contexto.puestos.FirstOrDefault(t => t.id == id);
            if (puestoX == null) return View();
            

            return View(puestoX);
        }
        // Post Puesto/Borrar/3
        
        [ValidateAntiForgeryToken]
        [HttpPost , ActionName (nameof(Borrar))]
        public async Task<IActionResult> BorradoConfirmado(int id)
        {

            var puestoABorrar = await _contexto.puestos.Include(p=>p.equipos).FirstOrDefaultAsync(p => p.id==id);
            if(puestoABorrar==null) return NotFound();
            
            if (puestoABorrar.equipos.Count() != 0)
            {
                TempData["Mensaje"] = "Para poder Borrar, el puesto DEBE estar vacio";
                return RedirectToAction("Detalle", new { id = id });
            }
            if(ModelState.IsValid)
            { 
                _contexto.puestos.Remove(puestoABorrar);
                datoBitacora.accion = "Borrar";
                datoBitacora.DetallesCambio = "anterior: " + JsonConvert.SerializeObject(puestoABorrar);
                _contexto.Add(datoBitacora);
                await _contexto.SaveChangesAsync();
               
            }
            return RedirectToAction(nameof(Index));

           
        }
    }

}


