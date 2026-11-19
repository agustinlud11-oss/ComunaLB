using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LaBravaService.Models
{
    //[Table("Ordenanzas")]
    public class Ordenanza
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrdenanzaID { get; set; }

        [Required]
        [MaxLength(50)]
        public string Numero { get; set; }

        [Required]
        [MaxLength(200)]
        public string Titulo { get; set; }

        public string Descripcion { get; set; }

        [Column(TypeName = "date")]
        public DateTime Fecha { get; set; }

        [MaxLength(255)]
        public string DocumentoPDF { get; set; }

        [ForeignKey("Usuario")]
        public int PublicadoPor { get; set; }

        // Propiedad de navegación (opcional)
        // public virtual Usuario Usuario { get; set; }
    }
}