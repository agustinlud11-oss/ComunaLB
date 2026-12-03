using Microsoft.Maui.Controls;
using AppComuna.ViewModels;

namespace AppComuna.Pages
{
    public partial class HomePage : ContentPage
    {
        private HomeViewModel viewModel;

        public HomePage(HomeViewModel viewModel)
        {
            InitializeComponent();
            this.viewModel = viewModel;
            BindingContext = viewModel;
            MainThread.BeginInvokeOnMainThread(async () => await viewModel.LoadAsync());
        }
    }
}