using Microsoft.Maui.Controls;
using AppComuna.ViewModels;
using LaBravaService.Models;

namespace AppComuna.Pages
{
    public partial class UsuariosPage : ContentPage
    {
        private UsuariosViewModel viewModel;

        public UsuariosPage(UsuariosViewModel viewModel)
        {
            InitializeComponent();
            this.viewModel = viewModel;
            BindingContext = viewModel;
            MainThread.BeginInvokeOnMainThread(async () => await viewModel.LoadAsync());
        }

        private async void OnLoadClicked(object sender, EventArgs e)
        {
            await viewModel.RefreshAsync();
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            await viewModel.SaveAsync();
        }

        private void OnCancelClicked(object sender, EventArgs e)
        {
            viewModel.Cancel();
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Usuario usuario)
            {
                viewModel.Edit(usuario);
            }
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int id)
            {
                var usuario = viewModel.Usuarios.FirstOrDefault(u => u.UsuarioID == id);
                if (usuario != null)
                {
                    viewModel.Edit(usuario);
                }
            }
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int id)
            {
                await viewModel.DeleteAsync(id);
            }
        }
    }
}