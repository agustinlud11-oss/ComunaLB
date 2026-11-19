using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LaBravaService.Models
{
    
    public class Usuario
    {
        public int UsuarioID { get; set; }

        [Required]
        public string Nombre { get; set; }
        public string Apellido { get; set; }

        [Required]
        public string DNI { get; set; }

        [Required]
        public string Email { get; set; }

        public string Telefono { get; set; }

        public string Direccion { get; set; }
        public string PasswordHash { get; set; }

        [ForeignKey("TipoUsuario")]
        public int TipoUsuarioID { get; set; }

        public DateTime FechaRegistro { get; set; }

        // Propiedad de navegación (opcional)
        //public virtual TipoUsuario TipoUsuario { get; set; }
    }
}