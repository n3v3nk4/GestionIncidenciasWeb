using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionIncidenciasWeb.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres")]
        [Display(Name = "Nombre Completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        public string PasswordHash { get; set; } = string.Empty;

        // Relación con Rol
        [Required]
        [Display(Name = "Rol")]
        public int RolId { get; set; }

        [ForeignKey("RolId")]
        public virtual Rol Rol { get; set; } = null!;

        // Tickets creados por este usuario
        public virtual ICollection<Ticket> TicketsCreados { get; set; } = new List<Ticket>();

        // Tickets asignados a este usuario (si es técnico)
        public virtual ICollection<Ticket> TicketsAsignados { get; set; } = new List<Ticket>();
    }
}