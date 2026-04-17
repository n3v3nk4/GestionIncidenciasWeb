using Microsoft.EntityFrameworkCore;
using GestionIncidenciasWeb.Models;

namespace GestionIncidenciasWeb.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<EstadoTicket> EstadosTicket { get; set; }
        public DbSet<Prioridad> Prioridades { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Respuesta> Respuestas { get; set; }
        public DbSet<ArchivoAdjunto> ArchivosAdjuntos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar índice único para Email
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Relación Ticket - Usuario Creador
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.UsuarioCreador)
                .WithMany(u => u.TicketsCreados)
                .HasForeignKey(t => t.UsuarioCreadorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Ticket - Técnico Asignado
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.TecnicoAsignado)
                .WithMany(u => u.TicketsAsignados)
                .HasForeignKey(t => t.TecnicoAsignadoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Ticket - Estado
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Estado)
                .WithMany(e => e.Tickets)
                .HasForeignKey(t => t.EstadoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Ticket - Prioridad
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Prioridad)
                .WithMany(p => p.Tickets)
                .HasForeignKey(t => t.PrioridadId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Usuario - Rol
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.RolId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Respuesta - Ticket
            modelBuilder.Entity<Respuesta>()
                .HasOne(r => r.Ticket)
                .WithMany(t => t.Respuestas)
                .HasForeignKey(r => r.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación Respuesta - Usuario
            modelBuilder.Entity<Respuesta>()
                .HasOne(r => r.Usuario)
                .WithMany()
                .HasForeignKey(r => r.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación ArchivoAdjunto - Ticket
            modelBuilder.Entity<ArchivoAdjunto>()
                .HasOne(a => a.Ticket)
                .WithMany(t => t.ArchivosAdjuntos)
                .HasForeignKey(a => a.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            // Datos semilla
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, Nombre = "Usuario" },
                new Rol { Id = 2, Nombre = "Técnico" },
                new Rol { Id = 3, Nombre = "Administrador" }
            );

            modelBuilder.Entity<EstadoTicket>().HasData(
                new EstadoTicket { Id = 1, Nombre = "Abierto" },
                new EstadoTicket { Id = 2, Nombre = "En Proceso" },
                new EstadoTicket { Id = 3, Nombre = "Derivado" },
                new EstadoTicket { Id = 4, Nombre = "Cerrado" }
            );

            modelBuilder.Entity<Prioridad>().HasData(
                new Prioridad { Id = 1, Nombre = "Baja" },
                new Prioridad { Id = 2, Nombre = "Media" },
                new Prioridad { Id = 3, Nombre = "Alta" },
                new Prioridad { Id = 4, Nombre = "Crítica" }
            );
        }
    }
}