using Microsoft.Maui.Controls;
using AppComuna.ViewModels;
using LaBravaService.Models;

namespace AppComuna.Pages
{
    public partial class SolicitudesServiciosPage : ContentPage
    {
        private SolicitudesServiciosViewModel viewModel;

        public SolicitudesServiciosPage(SolicitudesServiciosViewModel viewModel)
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
            if (e.CurrentSelection.FirstOrDefault() is SolicitudServicio solicitud)
            {
                viewModel.Edit(solicitud);
            }
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int id)
            {
                var solicitud = viewModel.Solicitudes.FirstOrDefault(s => s.SolicitudID == id);
                if (solicitud != null)
                {
                    viewModel.Edit(solicitud);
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