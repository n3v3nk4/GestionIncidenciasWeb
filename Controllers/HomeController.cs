using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionIncidenciasWeb.Models;
using GestionIncidenciasWeb.Data;
using System.Text;

namespace GestionIncidenciasWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public HomeController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Página principal
        public IActionResult Index()
        {
            return View();
        }

        // GET: Mis Tickets
        public IActionResult MisTickets()
        {
            return View();
        }

        // POST: Mis Tickets - Buscar por correo
        [HttpPost]
        public async Task<IActionResult> MisTickets(string correo)
        {
            if (string.IsNullOrEmpty(correo))
            {
                ViewBag.Error = "Ingrese un correo válido";
                return View();
            }

            var tickets = await _context.Tickets
                .Include(t => t.Estado)
                .Include(t => t.Prioridad)
                .Where(t => t.CorreoSolicitante == correo)
                .OrderByDescending(t => t.FechaCreacion)
                .ToListAsync();

            ViewBag.Correo = correo;
            return View(tickets);
        }

        // GET: Formulario para crear ticket
        public IActionResult CrearTicket()
        {
            ViewBag.Prioridades = _context.Prioridades.ToList();
            return View();
        }

        // POST: Guardar ticket con archivos
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearTicket(string titulo, string descripcion, int prioridadId,
            string nombreSolicitante, string correoSolicitante, List<IFormFile> archivos)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(descripcion))
            {
                TempData["Error"] = "Todos los campos son obligatorios";
                return RedirectToAction("CrearTicket");
            }

            if (string.IsNullOrWhiteSpace(nombreSolicitante) || string.IsNullOrWhiteSpace(correoSolicitante))
            {
                TempData["Error"] = "Nombre y correo son obligatorios";
                return RedirectToAction("CrearTicket");
            }

            // Validar formato de correo
            try
            {
                var mail = new System.Net.Mail.MailAddress(correoSolicitante);
                correoSolicitante = mail.Address;
            }
            catch
            {
                TempData["Error"] = "El correo ingresado no es válido";
                return RedirectToAction("CrearTicket");
            }

            // Buscar o crear usuario
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == correoSolicitante);
            if (usuario == null)
            {
                usuario = new Usuario
                {
                    NombreCompleto = nombreSolicitante,
                    Email = correoSolicitante,
                    PasswordHash = "externo",
                    RolId = 1
                };
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
            }
            else
            {
                usuario.NombreCompleto = nombreSolicitante;
                _context.Usuarios.Update(usuario);
                await _context.SaveChangesAsync();
            }

            // Crear ticket
            var ticket = new Ticket
            {
                Titulo = titulo,
                Descripcion = descripcion,
                UsuarioCreadorId = usuario.Id,
                PrioridadId = prioridadId,
                EstadoId = 1,
                FechaCreacion = DateTime.Now,
                NombreSolicitante = nombreSolicitante,
                CorreoSolicitante = correoSolicitante
            };

            _context.Add(ticket);
            await _context.SaveChangesAsync();

            // Procesar archivos
            if (archivos != null && archivos.Count > 0)
            {
                string carpetaBase = Path.Combine(_environment.WebRootPath, "uploads");
                if (!Directory.Exists(carpetaBase)) Directory.CreateDirectory(carpetaBase);

                foreach (var archivo in archivos)
                {
                    if (archivo.Length > 0 && archivo.Length <= 10 * 1024 * 1024)
                    {
                        string[] extensionesPermitidas = { ".jpg", ".jpeg", ".png", ".gif", ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".txt" };
                        string extension = Path.GetExtension(archivo.FileName).ToLower();
                        if (extensionesPermitidas.Contains(extension))
                        {
                            string nombreUnico = $"{Guid.NewGuid()}{extension}";
                            string rutaCompleta = Path.Combine(carpetaBase, nombreUnico);
                            using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                            {
                                await archivo.CopyToAsync(stream);
                            }

                            var adjunto = new ArchivoAdjunto
                            {
                                TicketId = ticket.Id,
                                NombreArchivo = archivo.FileName,
                                RutaArchivo = $"/uploads/{nombreUnico}",
                                TipoContenido = archivo.ContentType,
                                Tamaño = archivo.Length,
                                FechaSubida = DateTime.Now
                            };
                            _context.ArchivosAdjuntos.Add(adjunto);
                        }
                    }
                }
                await _context.SaveChangesAsync();
            }

            TempData["Mensaje"] = $"✅ Ticket #{ticket.Id} creado correctamente. 📌 Guarde su número: {ticket.NumeroTicket}";
            return RedirectToAction("VerTicket", new { id = ticket.Id });
        }

        // GET: Ver ticket público
        public async Task<IActionResult> VerTicket(int? id)
        {
            if (id == null) return NotFound();

            var ticket = await _context.Tickets
                .Include(t => t.Estado)
                .Include(t => t.Prioridad)
                .Include(t => t.UsuarioCreador)
                .Include(t => t.TecnicoAsignado)
                .Include(t => t.Respuestas)
                    .ThenInclude(r => r.Usuario)
                .Include(t => t.ArchivosAdjuntos)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null) return NotFound();

            return View(ticket);
        }

        // ==================== TÉCNICO ====================
        public IActionResult LoginTecnico() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginTecnico(string email, string password)
        {
            var tecnico = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email && u.PasswordHash == password && u.RolId == 2);

            if (tecnico != null)
            {
                HttpContext.Session.SetInt32("TecnicoId", tecnico.Id);
                HttpContext.Session.SetString("TecnicoNombre", tecnico.NombreCompleto);
                return RedirectToAction("PanelTecnico");
            }

            ViewBag.Error = "Email o contraseña incorrectos";
            return View();
        }

        public async Task<IActionResult> PanelTecnico()
        {
            var tecnicoId = HttpContext.Session.GetInt32("TecnicoId");
            if (tecnicoId == null) return RedirectToAction("LoginTecnico");

            var ticketsEnProgreso = await _context.Tickets
                .Include(t => t.UsuarioCreador).Include(t => t.Estado).Include(t => t.Prioridad)
                .Include(t => t.Respuestas).Include(t => t.ArchivosAdjuntos)
                .Where(t => t.TecnicoAsignadoId == tecnicoId && t.EstadoId != 4)
                .OrderByDescending(t => t.FechaCreacion).ToListAsync();

            var ticketsCerrados = await _context.Tickets
                .Include(t => t.UsuarioCreador).Include(t => t.Estado).Include(t => t.Prioridad)
                .Include(t => t.Respuestas).Include(t => t.ArchivosAdjuntos)
                .Where(t => t.TecnicoAsignadoId == tecnicoId && t.EstadoId == 4)
                .OrderByDescending(t => t.FechaCreacion).ToListAsync();

            var ticketsDisponibles = await _context.Tickets
                .Include(t => t.UsuarioCreador).Include(t => t.Estado).Include(t => t.Prioridad)
                .Include(t => t.ArchivosAdjuntos)
                .Where(t => t.TecnicoAsignadoId == null && t.EstadoId != 4)
                .OrderByDescending(t => t.FechaCreacion).ToListAsync();

            ViewBag.TicketsEnProgreso = ticketsEnProgreso;
            ViewBag.TicketsCerrados = ticketsCerrados;
            ViewBag.TicketsDisponibles = ticketsDisponibles;
            ViewBag.TecnicoNombre = HttpContext.Session.GetString("TecnicoNombre");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsignarTicket(int ticketId)
        {
            var tecnicoId = HttpContext.Session.GetInt32("TecnicoId");
            if (tecnicoId == null) return RedirectToAction("LoginTecnico");

            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket != null)
            {
                ticket.TecnicoAsignadoId = tecnicoId;
                ticket.EstadoId = 2;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Ticket asignado correctamente";
            }
            return RedirectToAction("PanelTecnico");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResponderTicket(int ticketId, string contenido)
        {
            var tecnicoId = HttpContext.Session.GetInt32("TecnicoId");
            if (tecnicoId == null) return RedirectToAction("LoginTecnico");

            if (string.IsNullOrWhiteSpace(contenido))
            {
                TempData["Error"] = "La respuesta no puede estar vacía";
                return RedirectToAction("PanelTecnico");
            }

            var respuesta = new Respuesta
            {
                TicketId = ticketId,
                Contenido = contenido,
                UsuarioId = tecnicoId.Value,
                EsTecnico = true,
                Fecha = DateTime.Now
            };

            _context.Add(respuesta);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "Respuesta enviada";
            return RedirectToAction("PanelTecnico");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActualizarEstadoTicket(int ticketId, int estadoId)
        {
            var tecnicoId = HttpContext.Session.GetInt32("TecnicoId");
            if (tecnicoId == null) return RedirectToAction("LoginTecnico");

            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket != null)
            {
                ticket.EstadoId = estadoId;
                ticket.FechaActualizacion = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = $"Ticket {ticket.NumeroTicket} cambiado a estado '{ticket.Estado?.Nombre}'";
            }
            return RedirectToAction("PanelTecnico");
        }

        public IActionResult LogoutTecnico()
        {
            HttpContext.Session.Remove("TecnicoId");
            return RedirectToAction("Index");
        }

        // ==================== ADMINISTRADOR ====================
        public IActionResult LoginAdmin() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginAdmin(string email, string password)
        {
            var admin = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email && u.PasswordHash == password && u.RolId == 3);

            if (admin != null)
            {
                HttpContext.Session.SetInt32("AdminId", admin.Id);
                HttpContext.Session.SetString("AdminNombre", admin.NombreCompleto);
                return RedirectToAction("AdminTickets");
            }

            ViewBag.Error = "Email o contraseña incorrectos";
            return View();
        }

        public async Task<IActionResult> AdminTickets(string search, string estadoFilter, string prioridadFilter)
        {
            var adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null) return RedirectToAction("LoginAdmin");

            var query = _context.Tickets
                .Include(t => t.UsuarioCreador)
                .Include(t => t.TecnicoAsignado)
                .Include(t => t.Estado)
                .Include(t => t.Prioridad)
                .Include(t => t.ArchivosAdjuntos)
                .AsQueryable();

            // Búsqueda por texto
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(t => t.Titulo.Contains(search) ||
                                         t.NumeroTicket.Contains(search) ||
                                         (t.UsuarioCreador != null && t.UsuarioCreador.NombreCompleto.Contains(search)));
            }

            // Filtro por estado
            if (!string.IsNullOrEmpty(estadoFilter) && estadoFilter != "all")
            {
                int estadoId = int.Parse(estadoFilter);
                query = query.Where(t => t.EstadoId == estadoId);
            }

            // Filtro por prioridad
            if (!string.IsNullOrEmpty(prioridadFilter) && prioridadFilter != "all")
            {
                int prioridadId = int.Parse(prioridadFilter);
                query = query.Where(t => t.PrioridadId == prioridadId);
            }

            var tickets = await query.OrderByDescending(t => t.Id).ToListAsync();

            // Estadísticas
            var totalTickets = tickets.Count();
            var ticketsCerrados = tickets.Count(t => t.EstadoId == 4);
            var ticketsEnProgreso = tickets.Count(t => t.EstadoId == 2);
            var ticketsAlta = tickets.Count(t => t.PrioridadId == 3);
            var ticketsCritica = tickets.Count(t => t.PrioridadId == 4);
            var ticketsSinTecnico = tickets.Count(t => t.TecnicoAsignadoId == null);
            var tasaCierre = totalTickets > 0 ? (ticketsCerrados * 100 / totalTickets) : 0;

            // Gráfico tickets por técnico
            var ticketsPorTecnico = await _context.Tickets
                .Where(t => t.TecnicoAsignadoId != null)
                .GroupBy(t => t.TecnicoAsignado!.NombreCompleto)
                .Select(g => new { Tecnico = g.Key, Cantidad = g.Count() })
                .ToListAsync();

            ViewBag.TicketsPorTecnico = ticketsPorTecnico;
            ViewBag.TotalTickets = totalTickets;
            ViewBag.TicketsCerrados = ticketsCerrados;
            ViewBag.TicketsEnProgreso = ticketsEnProgreso;
            ViewBag.TicketsAltaCritica = ticketsAlta + ticketsCritica;
            ViewBag.TicketsSinTecnico = ticketsSinTecnico;
            ViewBag.TasaCierre = tasaCierre;
            ViewBag.AdminNombre = HttpContext.Session.GetString("AdminNombre");
            ViewBag.SearchTerm = search;
            ViewBag.EstadoFilter = estadoFilter;
            ViewBag.PrioridadFilter = prioridadFilter;

            return View(tickets);
        }

        // GET: Reporte PDF
        public async Task<IActionResult> ReportePDF()
        {
            var adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null) return RedirectToAction("LoginAdmin");

            var tickets = await _context.Tickets
                .Include(t => t.UsuarioCreador)
                .Include(t => t.TecnicoAsignado)
                .Include(t => t.Estado)
                .Include(t => t.Prioridad)
                .OrderByDescending(t => t.Id)
                .ToListAsync();

            // Generar HTML para el reporte
            var html = new StringBuilder();
            html.Append("<html><head><meta charset='utf-8'><title>Reporte de Tickets</title>");
            html.Append("<style>");
            html.Append("body { font-family: Arial, sans-serif; margin: 20px; }");
            html.Append("h1 { color: #333; text-align: center; }");
            html.Append("table { width: 100%; border-collapse: collapse; margin-top: 20px; }");
            html.Append("th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }");
            html.Append("th { background-color: #f2f2f2; }");
            html.Append(".footer { text-align: center; margin-top: 30px; font-size: 12px; color: #777; }");
            html.Append("</style></head><body>");

            html.Append("<h1>Reporte de Tickets</h1>");
            html.Append($"<p>Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}</p>");
            html.Append("<table>");
            html.Append("<tr><th>Ticket</th><th>Título</th><th>Solicitante</th><th>Estado</th><th>Prioridad</th><th>Técnico</th><th>Fecha</th></tr>");

            foreach (var t in tickets)
            {
                html.Append("<tr>");
                html.Append($"<td>{t.NumeroTicket}</td>");
                html.Append($"<td>{t.Titulo}</td>");
                html.Append($"<td>{t.NombreSolicitante ?? t.UsuarioCreador?.NombreCompleto}</td>");
                html.Append($"<td>{t.Estado?.Nombre}</td>");
                html.Append($"<td>{t.Prioridad?.Nombre}</td>");
                html.Append($"<td>{t.TecnicoAsignado?.NombreCompleto ?? "-"}</td>");
                html.Append($"<td>{t.FechaCreacion:dd/MM/yyyy}</td>");
                html.Append("</tr>");
            }

            html.Append("</table>");
            html.Append("<div class='footer'>Sistema de Gestión de Incidencias - Nevenka Madrid</div>");
            html.Append("</body></html>");

            var bytes = System.Text.Encoding.UTF8.GetBytes(html.ToString());
            return File(bytes, "application/pdf", $"Reporte_Tickets_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
        }

        public IActionResult LogoutAdmin()
        {
            HttpContext.Session.Remove("AdminId");
            return RedirectToAction("Index");
        }
    }
}