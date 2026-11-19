using System.Linq;
using LaBravaService.Models;

namespace AppComuna
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Iniciamos con el Flyout deshabilitado; el Login habilitará el menú.
        }

        public  void GenerarMenu(Usuario usuario)
        {
            Items.Clear();

            // Pantalla inicial (Noticias)
            Items.Add(new ShellContent
            {
                Title = "Inicio",
                ContentTemplate = new DataTemplate(typeof(Pages.NoticiasPage))
            });

            // Menú común
            Items.Add(new FlyoutItem
            {
                Title = "Reclamos",
                Icon = "reclamo.png",
                Items = { new ShellContent { ContentTemplate = new DataTemplate(typeof(Pages.ReclamosPage)) } }
            });
            Items.Add(new FlyoutItem
            {
                Title = "Servicios",
                Icon = "service.png",
                Items = { new ShellContent { ContentTemplate = new DataTemplate(typeof(Pages.ServiciosPage)) } }
            });
            Items.Add(new FlyoutItem
            {
                Title = "Ordenanzas",
                Icon = "ordenanza.png",
                Items = { new ShellContent { ContentTemplate = new DataTemplate(typeof(Pages.OrdenanzasPage)) } }
            });

            // Si es empleado, agrega recibo de sueldo
            if (usuario != null && usuario.TipoUsuarioID == 3) // Ajusta el ID según tu base
            {
                Items.Add(new FlyoutItem
                {
                    Title = "Recibo de Sueldo",
                    Icon = "recibo.png",
                    Items = { new ShellContent { ContentTemplate = new DataTemplate(typeof(Pages.ResivoDeSueldoPage)) } }
                });
            }

            // Habilitar el Flyout y establecer la primera página como actual
            this.FlyoutBehavior = FlyoutBehavior.Flyout;
            if (Items.Any())
            {
                this.CurrentItem = Items.First();
            }
        }
    }
}
