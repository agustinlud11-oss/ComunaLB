using Microsoft.Maui.Controls;
using AppComuna.ViewModels;

namespace AppComuna.Pages
{
    public partial class NoticiasPage : ContentPage
    {
        public NoticiasPage(NoticiaViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}