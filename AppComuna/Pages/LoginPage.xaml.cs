using System;
using LaBravaService.Models;

namespace AppComuna.Pages
{
    public partial class LoginPage : ContentPage
    {
        // Agrega esta línea para declarar MessageLabel si no está generado por XAML
        private Label MessageLabel => this.FindByName<Label>("MessageLabel");

        public LoginPage()
        {
            InitializeComponent();
        }

        // Nota: Reemplaza la validación por la llamada al servicio real de autenticación.
        private async void OnLoginClicked(object sender, EventArgs e)
        {
            var email = EmailEntry.Text?.Trim();
            var password = PasswordEntry.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageLabel.Text = "Email y contraseña son requeridos.";
                MessageLabel.IsVisible = true;
                return;
            }

            // Simulación de login: aceptar cualquier credencial y crear un usuario de ejemplo.
            // Cambia esto por tu lógica real (llamada a API / servicio).
            var usuario = new Usuario
            {
                UsuarioID = 2,
                Email = email,
                TipoUsuarioID = 2 // ejemplo: vecino
            };

            // Generar el menú en AppShell y navegar a la primera página
            if (Shell.Current is AppShell appShell)
            {
                appShell.GenerarMenu(usuario);
                // Esperar un frame antes de continuar navegación (opcional)
                await Task.Delay(100);
                // Establecer la primera pestaña como actual (GenerarMenu ya lo hace)
            }

            // Opcional: limpiar campos
            EmailEntry.Text = string.Empty;
            PasswordEntry.Text = string.Empty;
            MessageLabel.IsVisible = false;
        }

        private void Button_Clicked(object sender, EventArgs e)
        {

        }
    }
}