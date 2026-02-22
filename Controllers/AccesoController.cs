using GestionInventario.Datos;
using GestionInventario.Models;
using GestionInventario.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace GestionInventario.Controllers
{

    //[Authorize]
    public class AccesoController : Controller
    {

        private readonly ApplicationDbContext _contexto;
        public AccesoController(ApplicationDbContext contexto)
        {
            _contexto = contexto;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password )
        {
            
            var user = await _contexto.Personas
                .Include(r=>r.Roles)
                .FirstOrDefaultAsync(u => u.username == username && u.password == password);
           
            //if (ModelState.IsValid)
            //{
                
            if (user != null)
            {
                //var claims = new List<Claim>
                //{
                //    new Claim(ClaimTypes.Name,user.nombre),
                //    new Claim("Correo",user.username)
                //};
                //foreach (int rol in user.Roles)
                //{
                //    claims.Add(new Claim(ClaimTypes.Role, rol.nombre));
                //}
                //var claimsIdentity=new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme);
                //await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,new ClaimsPrincipal(claimsIdentity));
                return RedirectToAction("Index", "Home");
            }
            
            ModelState.AddModelError("", "Usuario o contraseña incorrectos");
            return View();
            
        }

        public async Task<IActionResult> Salir()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
