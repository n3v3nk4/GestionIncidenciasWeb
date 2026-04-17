using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionIncidenciasWeb.Models
{
    public class ArchivoAdjunto
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Ticket")]
        public int TicketId { get; set; }

        [ForeignKey("TicketId")]
        public virtual Ticket Ticket { get; set; } = null!;

        [Required]
        [StringLength(255)]
        [Display(Name = "Nombre del archivo")]
        public string NombreArchivo { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        [Display(Name = "Ruta del archivo")]
        public string RutaArchivo { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Tipo de contenido")]
        public string? TipoContenido { get; set; }

        [Display(Name = "Tamaño (bytes)")]
        public long? Tamaño { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Fecha de subida")]
        public DateTime FechaSubida { get; set; } = DateTime.Now;

        [Display(Name = "Es imagen")]
        public bool EsImagen => TipoContenido?.StartsWith("image/") ?? false;
    }
}