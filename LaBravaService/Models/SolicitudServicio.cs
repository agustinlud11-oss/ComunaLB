using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LaBravaService.Models
{
    //[Table("SolicitudesServicios")]
    public class SolicitudServicio
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SolicitudID { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioID { get; set; }

        [ForeignKey("Servicio")]
        public int ServicioID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Estado { get; set; } // Ej: Pendiente, En proceso, Resuelto

        public DateTime FechaSolicitud { get; set; }

        // Propiedades de navegación (opcionales)
        // public virtual Usuario Usuario { get; set; }
        // public virtual Servicio Servicio { get; set; }
    }
}