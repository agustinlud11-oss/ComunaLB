using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LaBravaService.Models
{
    //[Table("Noticias")]
    public class Noticia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int NoticiaID { get; set; }

        [Required]
        [MaxLength(200)]
        public string Titulo { get; set; }

        public string Contenido { get; set; }

        public DateTime FechaPublicacion { get; set; }

        [ForeignKey("Usuario")]
        public int PublicadoPor { get; set; }

        // Propiedad de navegación (opcional)
        // public virtual Usuario Usuario { get; set; }
    }
}