using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LaBravaService.Models
{
    //[Table("Pagos")]
    public class Pago
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PagoID { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioID { get; set; }

        [Required]
        [MaxLength(200)]
        public string Concepto { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        public DateTime FechaPago { get; set; }

        [Required]
        [MaxLength(50)]
        public string MetodoPago { get; set; } // Ej: Efectivo, Online

        // Propiedad de navegación (opcional)
        // public virtual Usuario Usuario { get; set; }
    }
}