using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionIncidenciasWeb.Models
{
    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "El título debe tener entre 5 y 200 caracteres")]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha de Creación")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        [Display(Name = "Última Actualización")]
        public DateTime? FechaActualizacion { get; set; }

        // Relación con el usuario que creó el ticket
        [Required]
        [Display(Name = "Usuario Creador")]
        public int UsuarioCreadorId { get; set; }

        [ForeignKey("UsuarioCreadorId")]
        public virtual Usuario UsuarioCreador { get; set; } = null!;

        // Relación con el técnico asignado (puede ser nulo)
        [Display(Name = "Técnico Asignado")]
        public int? TecnicoAsignadoId { get; set; }

        [ForeignKey("TecnicoAsignadoId")]
        public virtual Usuario? TecnicoAsignado { get; set; }

        // Relación con Estado
        [Required]
        [Display(Name = "Estado")]
        public int EstadoId { get; set; }

        [ForeignKey("EstadoId")]
        public virtual EstadoTicket Estado { get; set; } = null!;

        // Relación con Prioridad
        [Required]
        [Display(Name = "Prioridad")]
        public int PrioridadId { get; set; }

        [ForeignKey("PrioridadId")]
        public virtual Prioridad Prioridad { get; set; } = null!;

        // Respuestas al ticket
        public virtual ICollection<Respuesta> Respuestas { get; set; } = new List<Respuesta>();

        // Archivos adjuntos al ticket
        public virtual ICollection<ArchivoAdjunto> ArchivosAdjuntos { get; set; } = new List<ArchivoAdjunto>();

        // 👇 NUEVOS CAMPOS PARA DATOS DEL SOLICITANTE
        [Display(Name = "Nombre del solicitante")]
        [StringLength(100)]
        public string? NombreSolicitante { get; set; }

        [Display(Name = "Correo institucional")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        [StringLength(100)]
        public string? CorreoSolicitante { get; set; }

        [Display(Name = "N° Ticket")]
        public string NumeroTicket => $"TKT-{Id:D6}";
    }
}