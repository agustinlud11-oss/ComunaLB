using System;
using System;
using System.Linq;
using Microsoft.Maui.Controls;
using AppComuna.ViewModels;

namespace AppComuna.Pages
{
    public partial class ReclamosPage : ContentPage
    {
        private ReclamosViewModel viewModel;

        public ReclamosPage(ReclamosViewModel viewModel)
        {
            InitializeComponent();
            this.viewModel = viewModel;
            BindingContext = viewModel;
            // Cargar reclamos al abrir la página
            MainThread.BeginInvokeOnMainThread(async () => await viewModel.LoadCommand.ExecuteAsync(null));
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            // Buscar reclamos
            MainThread.BeginInvokeOnMainThread(async () => await viewModel.SearchCommand.ExecuteAsync(null));
        }

        private void Button_Clicked_1(object sender, EventArgs e)
        {
            // Nuevo Reclamo
            viewModel.NewCommand.Execute(null);
        }

        private void ReclamosCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Manejar selección si es necesario
        }

        private void Button_Clicked_2(object sender, EventArgs e)
        {
            // Editar - Obtener el ID del CommandParameter
            if (sender is Button button && button.CommandParameter is int id)
            {
                // Buscar el reclamo y preparar para editar
                var reclamo = viewModel.Reclamos.FirstOrDefault(r => r.ReclamoID == id);
                if (reclamo != null)
                {
                    viewModel.SelectedReclamo = reclamo;
                }
            }
        }

        private void Button_Clicked_3(object sender, EventArgs e)
        {
            // Eliminar - Obtener el ID del CommandParameter
            if (sender is Button button && button.CommandParameter is int id)
            {
                MainThread.BeginInvokeOnMainThread(async () => await viewModel.DeleteCommand.ExecuteAsync(id));
            }
        }
    }
}