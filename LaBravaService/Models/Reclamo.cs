using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LaBravaService.Models
{
    //[Table("Reclamos")]
    public class Reclamo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReclamoID { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioID { get; set; }

        [Required]
        [MaxLength(200)]
        public string Titulo { get; set; }

        public string Descripcion { get; set; }

        [MaxLength(255)]
        public string FotoURL { get; set; }

        [MaxLength(255)]
        public string Ubicacion { get; set; }

        [Required]
        [MaxLength(50)]
        public string Estado { get; set; } // Ej: Pendiente, En proceso, Resuelto

        public DateTime Fecha { get; set; }

        // Propiedad de navegación (opcional)
        // public virtual Usuario Usuario { get; set; }
    }
}