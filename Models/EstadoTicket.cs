using System.ComponentModel.DataAnnotations;

namespace GestionIncidenciasWeb.Models
{
    public class EstadoTicket
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; } = string.Empty;

        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}