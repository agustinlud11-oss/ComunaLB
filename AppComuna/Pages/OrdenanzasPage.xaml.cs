using Microsoft.Maui.Controls;
using AppComuna.ViewModels;
using LaBravaService.Models;

namespace AppComuna.Pages;

public partial class OrdenanzasPage : ContentPage
{
        private OrdenanzasViewModel viewModel;

        public OrdenanzasPage(OrdenanzasViewModel viewModel)
        {
            InitializeComponent();
            this.viewModel = viewModel;
            BindingContext = viewModel;
            MainThread.BeginInvokeOnMainThread(async () => await viewModel.LoadAsync());
        }
	public void OnBackButtonPressed(object sender, EventArgs e)
	{
		Navigation.PopAsync();
		this.BindingContext = null;
		GC.Collect();
		GC.WaitForPendingFinalizers();
		GC.Collect();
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
            if (e.CurrentSelection.FirstOrDefault() is Ordenanza ordenanza)
            {
                viewModel.Edit(ordenanza);
            }
        }

        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int id)
            {
                var ordenanza = viewModel.Ordenanzas.FirstOrDefault(o => o.OrdenanzaID == id);
                if (ordenanza != null)
                {
                    viewModel.Edit(ordenanza);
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
