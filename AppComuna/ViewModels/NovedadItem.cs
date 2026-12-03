using System;

namespace AppComuna.ViewModels
{
    public class NovedadItem
    {
        public string Titulo { get; set; } = string.Empty;
        public string DescripcionBreve { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; } = string.Empty;
    }
}