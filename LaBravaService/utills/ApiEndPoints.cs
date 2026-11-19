using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaBravaService.utills
{
    public static class ApiEndpoints
    {
        public static string Noticia { get; set; } = "noticias";
        public static string Ordenanza { get; set; } = "ordenanzas";
        public static string Pago { get; set; } = "pagos";
        public static string Reclamo { get; set; } = "reclamos";
        public static string Resolucion { get; set; } = "resoluciones";
        public static string Servicio { get; set; } = "servicios";
        public static string SolicitudServicio { get; set; } = "solicitudes-servicio";
        public static string TipoUsuario { get; set; } = "tipos-usuario";
        public static string Usuario { get; set; } = "usuarios";

        // Si más adelante necesitas auth o login
        public static string Login { get; set; } = "auth";
    }
}
