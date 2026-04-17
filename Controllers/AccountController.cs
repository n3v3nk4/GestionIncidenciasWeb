using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using GestionIncidenciasWeb.Models;
using GestionIncidenciasWeb.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionIncidenciasWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AccountController(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // GET: Account/Login
        public IActionResult Login()
        {
            // Si ya está logueado, redirigir
            if (HttpContext.Session.GetInt32("UsuarioId") != null)
            {
                return RedirectToAction("Dashboard", "Home");
            }
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var usuario = await _context.Usuarios
                    .Include(u => u.Rol)
                    .FirstOrDefaultAsync(u => u.Email == model.Email && u.PasswordHash == model.Password);

                if (usuario != null)
                {
                    // Guardar en sesión
                    HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
                    HttpContext.Session.SetString("UsuarioNombre", usuario.NombreCompleto);
                    HttpContext.Session.SetInt32("UsuarioRol", usuario.RolId);
                    HttpContext.Session.SetString("UsuarioRolNombre", usuario.Rol?.Nombre ?? "");

                    TempData["Mensaje"] = $"Bienvenido {usuario.NombreCompleto}";
                    return RedirectToAction("Dashboard", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Email o contraseña incorrectos");
                }
            }
            return View(model);
        }

        // GET: Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // GET: Account/AccessDenied
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}