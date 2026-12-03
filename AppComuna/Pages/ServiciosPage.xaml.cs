using Microsoft.Maui.Controls;
using AppComuna.ViewModels;
using LaBravaService.Models;

namespace AppComuna.Pages
{
    public partial class ServiciosPage : ContentPage
    {
        private ServiciosViewModel viewModel;

        public ServiciosPage(ServiciosViewModel viewModel)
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
            if (e.CurrentSelection.FirstOrDefault() is Servicio servicio)
            {
                viewModel.Edit(servicio);
            }
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int id)
            {
                var servicio = viewModel.Servicios.FirstOrDefault(s => s.ServicioID == id);
                if (servicio != null)
                {
                    viewModel.Edit(servicio);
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