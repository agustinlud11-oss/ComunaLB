using Microsoft.Maui.Controls;
using AppComuna.ViewModels;
using LaBravaService.Models;

namespace AppComuna.Pages
{
    public partial class TiposUsuariosPage : ContentPage
    {
        private TiposUsuariosViewModel viewModel;

        public TiposUsuariosPage(TiposUsuariosViewModel viewModel)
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
            if (e.CurrentSelection.FirstOrDefault() is TipoUsuario tipoUsuario)
            {
                viewModel.Edit(tipoUsuario);
            }
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int id)
            {
                var tipo = viewModel.TiposUsuario.FirstOrDefault(t => t.TipoUsuarioID == id);
                if (tipo != null)
                {
                    viewModel.Edit(tipo);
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