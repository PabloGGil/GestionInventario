using GestionInventario.Datos;
using GestionInventario.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace GestionInventario.Controllers
{
    public class EquiposController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        public Bitacora datoBitacora;
        public EquiposController(ApplicationDbContext contexto)
        {
            _contexto = contexto;
            datoBitacora = new Bitacora();
            datoBitacora.fecha = DateTime.Now;
            datoBitacora.objetoAfectado = "Tabla Equipo";
            datoBitacora.usuario = "aca va el usuario logiado";
            datoBitacora.ipAddr = "localAddr";
            datoBitacora.accion = "";
            datoBitacora.DetallesCambio = "";
        }

        // GET: Tipos de equipo
        public async Task<IActionResult> Index()
        {
            ViewBag.Duenio = _contexto.Personas.ToList();

            var puestos = await _contexto.equipos.
                Include(p => p.puesto).
                Include(pr => pr.proveedor).
                Include(t => t.tipo).
                Include(e => e.estado).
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
            var marcasx = _contexto.equipos.Select(em => em.marca).Distinct().ToList();
            ViewBag.marcas = new SelectList( marcasx);

            var modelox = _contexto.equipos.Select(em => em.modelo).Distinct().ToList();
            ViewBag.modelos = modelox;

            var tipoEq = _contexto.tipo_equipos.ToList() ?? new List<TipoEquipo>();
            ViewBag.tipos = new SelectList(tipoEq, "id_tipo", "nombre");

            var proveedores = _contexto.proveedores.ToList() ?? new List<Proveedor>();
            ViewBag.proveedores = new SelectList(proveedores, "id_proveedor", "nombre");
            return View();
        }

        //POST: Equipos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        //public async Task<IActionResult> Crear([Bind("codigo", "marca", "modelo", "serie","tipo_id")] equipo nuevoEquipo)
        public async Task<IActionResult> Crear( Equipo nuevoEquipo, string nuevaMarca, string nuevoModelo)
        {
            // Verificar que exista el puesto depósito

            var almacen = await _contexto.estados.FirstOrDefaultAsync(e => e.nombre == "Deposito");
            if(almacen == null)
            {
                ModelState.AddModelError("estado", "No existe el estado Deposito");
            }
            //verificar que el codigo no exista
            if (_contexto.equipos.Any(a => a.codigo == nuevoEquipo.codigo))
            {
                ModelState.AddModelError("codigo", "Ya existe un equipo con este codigo");

            }
            nuevoEquipo.estado_id = almacen.Id;
            nuevoEquipo.fecha_ingreso = DateTime.Now;
            nuevoEquipo.puesto_id = 4;
            if (ModelState.IsValid)
            {
                
                datoBitacora.accion = "Crear";
                datoBitacora.DetallesCambio = "anterior: Nada, Nuevo:" + JsonConvert.SerializeObject(nuevoEquipo);
                _contexto.Add(nuevoEquipo);
                _contexto.Add(datoBitacora);
                await _contexto.SaveChangesAsync();          
                return RedirectToAction("Index");
            }
            var marcasx = _contexto.equipos.Select(em => em.marca).Distinct().ToList();
            ViewBag.marcas = new SelectList(marcasx);

            var modelox = _contexto.equipos.Select(em => em.modelo).Distinct().ToList();
            ViewBag.modelos = modelox;

            var tipoEq = _contexto.tipo_equipos.ToList() ?? new List<TipoEquipo>();
            ViewBag.tipos = new SelectList(tipoEq, "id_tipo", "nombre");

            var proveedores = _contexto.proveedores.ToList() ?? new List<Proveedor>();
            ViewBag.proveedores = new SelectList(proveedores, "id_proveedor", "nombre");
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
        public async Task<IActionResult> Editar(int id, [Bind("id", "nombre", "descripcion", "DuenioId", "ResponsableId")] Puesto puestoX)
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
        [HttpPost, ActionName(nameof(Borrar))]
        public async Task<IActionResult> BorradoConfirmado(int id)
        {

            var puestoABorrar = await _contexto.puestos.Include(p => p.equipos).FirstOrDefaultAsync(p => p.id == id);
            if (puestoABorrar == null) return NotFound();

            if (puestoABorrar.equipos.Count() != 0)
            {
                TempData["Mensaje"] = "Para poder Borrar, el puesto DEBE estar vacio";
                return RedirectToAction("Detalle", new { id = id });
            }
            if (ModelState.IsValid)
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


