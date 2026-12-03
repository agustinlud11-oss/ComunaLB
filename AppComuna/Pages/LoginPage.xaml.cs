using System;
using LaBravaService.Models;

namespace AppComuna.Pages
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        // Nota: Reemplaza la validaci�n por la llamada al servicio real de autenticaci�n.
        private async void OnLoginClicked(object sender, EventArgs e)
        {
            try
            {
                var email = EmailEntry.Text?.Trim();
                var password = PasswordEntry.Text;

                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                {
                    MessageLabel.Text = "Email y contrase�a son requeridos.";
                    MessageLabel.IsVisible = true;
                    return;
                }

                // Simulaci�n de login: aceptar cualquier credencial y crear un usuario de ejemplo.
                // Cambia esto por tu l�gica real (llamada a API / servicio).
                var usuario = new Usuario
                {
                    UsuarioID = 2,
                    Email = email,
                    TipoUsuarioID = 2 // ejemplo: vecino
                };

                // Generar el men� en AppShell y navegar a la primera p�gina
                if (Shell.Current is AppShell appShell)
                {
                    appShell.GenerarMenu(usuario);
                }

                // Opcional: limpiar campos
                EmailEntry.Text = string.Empty;
                PasswordEntry.Text = string.Empty;
                MessageLabel.IsVisible = false;
            }
            catch (Exception ex)
            {
                MessageLabel.Text = $"Error durante el login: {ex.Message}";
                MessageLabel.IsVisible = true;
            }
        }

        private void Button_Clicked(object sender, EventArgs e)
        {

        }
    }
}