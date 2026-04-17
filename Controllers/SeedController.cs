using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionIncidenciasWeb.Data;
using GestionIncidenciasWeb.Models;

namespace GestionIncidenciasWeb.Controllers
{
    public class SeedController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SeedController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Verificar si ya hay usuarios
            if (_context.Usuarios.Any())
            {
                ViewBag.Mensaje = "La base de datos ya tiene datos";
                return View();
            }

            // Crear usuarios de prueba
            var admin = new Usuario
            {
                NombreCompleto = "Administrador Sistema",
                Email = "admin@empresa.com",
                PasswordHash = "admin123", // En un sistema real, deberías hashear la contraseña
                RolId = 3 // Administrador
            };

            var tecnico1 = new Usuario
            {
                NombreCompleto = "Juan Pérez (Técnico)",
                Email = "juan.perez@empresa.com",
                PasswordHash = "tecnico123",
                RolId = 2 // Técnico
            };

            var tecnico2 = new Usuario
            {
                NombreCompleto = "María García (Técnico)",
                Email = "maria.garcia@empresa.com",
                PasswordHash = "tecnico123",
                RolId = 2 // Técnico
            };

            var usuario1 = new Usuario
            {
                NombreCompleto = "Carlos López (Usuario)",
                Email = "carlos.lopez@empresa.com",
                PasswordHash = "usuario123",
                RolId = 1 // Usuario
            };

            var usuario2 = new Usuario
            {
                NombreCompleto = "Ana Martínez (Usuario)",
                Email = "ana.martinez@empresa.com",
                PasswordHash = "usuario123",
                RolId = 1 // Usuario
            };

            _context.Usuarios.AddRange(admin, tecnico1, tecnico2, usuario1, usuario2);
            await _context.SaveChangesAsync();

            // Crear tickets de ejemplo - CORREGIDO: UsuarioCreadorId en lugar de UsuarioId
            var tickets = new List<Ticket>
            {
                new Ticket
                {
                    Titulo = "Computador no enciende",
                    Descripcion = "El computador del puesto 5 no responde al botón de encendido",
                    UsuarioCreadorId = usuario1.Id,  // 👈 CORREGIDO
                    EstadoId = 1, // Abierto
                    PrioridadId = 3, // Alta
                    FechaCreacion = DateTime.Now.AddDays(-2)
                },
                new Ticket
                {
                    Titulo = "Problema con impresora",
                    Descripcion = "La impresora de contabilidad no imprime, muestra error de papel",
                    UsuarioCreadorId = usuario2.Id,  // 👈 CORREGIDO
                    EstadoId = 2, // En Proceso
                    PrioridadId = 2, // Media
                    TecnicoAsignadoId = tecnico1.Id,
                    FechaCreacion = DateTime.Now.AddDays(-1)
                },
                new Ticket
                {
                    Titulo = "Sistema contable lento",
                    Descripcion = "El sistema tarda mucho en cargar los reportes",
                    UsuarioCreadorId = usuario1.Id,  // 👈 CORREGIDO
                    EstadoId = 3, // Derivado
                    PrioridadId = 3, // Alta
                    TecnicoAsignadoId = tecnico2.Id,
                    FechaCreacion = DateTime.Now.AddDays(-3)
                },
                new Ticket
                {
                    Titulo = "No puedo acceder a mi correo",
                    Descripcion = "Desde ayer no puedo iniciar sesión en Outlook",
                    UsuarioCreadorId = usuario2.Id,  // 👈 CORREGIDO
                    EstadoId = 4, // Cerrado
                    PrioridadId = 2, // Media
                    TecnicoAsignadoId = tecnico1.Id,
                    FechaCreacion = DateTime.Now.AddDays(-5),
                    FechaActualizacion = DateTime.Now.AddDays(-1)
                }
            };

            _context.Tickets.AddRange(tickets);
            await _context.SaveChangesAsync();

            ViewBag.Mensaje = "Datos de prueba creados exitosamente";
            return View();
        }
    }
}