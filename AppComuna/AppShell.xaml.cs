using System.Linq;
using System.Linq;
using LaBravaService.Models;
using AppComuna.Pages;

namespace AppComuna
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Iniciamos con el Flyout deshabilitado; el Login habilitará el menú.
        }

        public void GenerarMenu(Usuario usuario)
        {
            Items.Clear();

            // Pantalla inicial (Home/Inicio)
            Items.Add(new ShellContent
            {
                Title = "Inicio",
                Route = "HomePage",
                ContentTemplate = new DataTemplate(() => MauiProgram.Services?.GetService<HomePage>())
            });

            // Menú común
            Items.Add(new FlyoutItem
            {
                Title = "Reclamos",
                Icon = "reclamo.png",
                Items = { new ShellContent { Title = "Reclamos", ContentTemplate = new DataTemplate(() => MauiProgram.Services?.GetService<ReclamosPage>()) } }
            });
            Items.Add(new FlyoutItem
            {
                Title = "Servicios",
                Icon = "service.png",
                Items = { new ShellContent { Title = "Servicios", ContentTemplate = new DataTemplate(() => MauiProgram.Services?.GetService<ServiciosPage>()) } }
            });
            Items.Add(new FlyoutItem
            {
                Title = "Ordenanzas",
                Icon = "ordenanza.png",
                Items = { new ShellContent { Title = "Ordenanzas", ContentTemplate = new DataTemplate(() => MauiProgram.Services?.GetService<OrdenanzasPage>()) } }
            });

            // Si es empleado, agrega recibo de sueldo
            if (usuario != null && usuario.TipoUsuarioID == 3) // Ajusta el ID según tu base
            {
                Items.Add(new FlyoutItem
                {
                    Title = "Recibo de Sueldo",
                    Icon = "recibo.png",
                    Items = { new ShellContent { Title = "Recibo de Sueldo", ContentTemplate = new DataTemplate(() => MauiProgram.Services?.GetService<ResivoDeSueldoPage>()) } }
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
