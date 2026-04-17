using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionIncidenciasWeb.Data;
using GestionIncidenciasWeb.Models;

namespace GestionIncidenciasWeb.Controllers
{
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TicketsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tickets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ticket = await _context.Tickets
                .Include(t => t.ArchivosAdjuntos)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null) return NotFound();

            ViewBag.Estados = _context.EstadosTicket.ToList();
            ViewBag.Prioridades = _context.Prioridades.ToList();
            ViewBag.Tecnicos = _context.Usuarios.Where(u => u.RolId == 2).ToList();

            return View(ticket);
        }

        // POST: Tickets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ticket ticket)
        {
            if (id != ticket.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ticket);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = "Ticket actualizado";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TicketExists(ticket.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction("AdminTickets", "Home");
            }
            return View(ticket);
        }

        // GET: Tickets/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ticket = await _context.Tickets
                .Include(t => t.ArchivosAdjuntos)
                .Include(t => t.Respuestas)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ticket == null) return NotFound();

            return View(ticket);
        }

        // POST: Tickets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ticket = await _context.Tickets
                .Include(t => t.ArchivosAdjuntos)
                .Include(t => t.Respuestas)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket != null)
            {
                // Eliminar archivos físicos
                if (ticket.ArchivosAdjuntos != null)
                {
                    foreach (var archivo in ticket.ArchivosAdjuntos)
                    {
                        string rutaFisica = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", archivo.RutaArchivo.TrimStart('/'));
                        if (System.IO.File.Exists(rutaFisica))
                        {
                            System.IO.File.Delete(rutaFisica);
                        }
                    }
                }

                _context.Tickets.Remove(ticket);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Ticket eliminado";
            }

            return RedirectToAction("AdminTickets", "Home");
        }

        private bool TicketExists(int id)
        {
            return _context.Tickets.Any(e => e.Id == id);
        }
    }
}