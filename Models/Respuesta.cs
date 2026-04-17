using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionIncidenciasWeb.Models
{
    public class Respuesta
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La respuesta no puede estar vacía")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Respuesta")]
        public string Contenido { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        // Relación con Ticket
        [Required]
        [Display(Name = "Ticket")]
        public int TicketId { get; set; }

        [ForeignKey("TicketId")]
        public virtual Ticket Ticket { get; set; } = null!;

        // Relación con Usuario (quien responde)
        [Required]
        [Display(Name = "Respondido por")]
        public int UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        public virtual Usuario Usuario { get; set; } = null!;

        [Display(Name = "Es técnico")]
        public bool EsTecnico { get; set; }
    }
}