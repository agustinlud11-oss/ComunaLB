using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LaBravaService.Models
{
    //[Table("TiposUsuario")]
    public class TipoUsuario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TipoUsuarioID { get; set; }

        [Required]
        [MaxLength(50)]
        public string NombreRol { get; set; }

        public string Descripcion { get; set; }
    }
}