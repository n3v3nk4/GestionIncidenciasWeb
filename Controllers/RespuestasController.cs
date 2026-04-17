using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionIncidenciasWeb.Data;
using GestionIncidenciasWeb.Models;

namespace GestionIncidenciasWeb.Controllers
{
    public class RespuestasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RespuestasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST: Respuestas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int ticketId, string contenido, bool esTecnico)
        {
            if (string.IsNullOrWhiteSpace(contenido))
            {
                TempData["Error"] = "La respuesta no puede estar vacía";
                return RedirectToAction("Details", "Tickets", new { id = ticketId });
            }

            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket == null)
            {
                return NotFound();
            }

            // Seleccionar usuario según el rol
            int usuarioId;
            string nombreUsuario = "";

            if (esTecnico)
            {
                var tecnicos = await _context.Usuarios
                    .Where(u => u.RolId == 2)
                    .ToListAsync();

                if (tecnicos.Any())
                {
                    var tecnico = tecnicos.First();
                    usuarioId = tecnico.Id;
                    nombreUsuario = tecnico.NombreCompleto;
                }
                else
                {
                    usuarioId = 2;
                    nombreUsuario = "Técnico";
                }
            }
            else
            {
                var usuarios = await _context.Usuarios
                    .Where(u => u.RolId == 1)
                    .ToListAsync();

                if (usuarios.Any())
                {
                    var usuario = usuarios.First();
                    usuarioId = usuario.Id;
                    nombreUsuario = usuario.NombreCompleto;
                }
                else
                {
                    usuarioId = 4;
                    nombreUsuario = "Usuario";
                }
            }

            var respuesta = new Respuesta
            {
                TicketId = ticketId,
                Contenido = contenido,
                UsuarioId = usuarioId,
                EsTecnico = esTecnico,
                Fecha = DateTime.Now
            };

            try
            {
                _context.Add(respuesta);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = $"Respuesta de {nombreUsuario} agregada correctamente";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al guardar la respuesta: " + ex.Message;
            }

            return RedirectToAction("Details", "Tickets", new { id = ticketId });
        }

        // GET: Respuestas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var respuesta = await _context.Respuestas
                .Include(r => r.Ticket)
                .Include(r => r.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (respuesta == null) return NotFound();

            return View(respuesta);
        }

        // POST: Respuestas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var respuesta = await _context.Respuestas.FindAsync(id);
            if (respuesta != null)
            {
                int ticketId = respuesta.TicketId;
                _context.Respuestas.Remove(respuesta);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Respuesta eliminada";
                return RedirectToAction("Details", "Tickets", new { id = ticketId });
            }

            return RedirectToAction("Index", "Tickets");
        }
    }
}