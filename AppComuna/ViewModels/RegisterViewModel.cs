using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LaBravaService.Models;
using LaBravaService.Services;
using AppComuna.Services;
//using IntelliJ.Lang.Annotations;
using System;
using System.Collections.ObjectModel;
using System.Net;
using System.Threading.Tasks;

namespace AppComuna.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        public ObservableCollection<Usuario> Usuario { get; } = new ObservableCollection<Usuario>();
        private readonly AuthApiService _auth;

        public event EventHandler? RegisterSucceeded;

        public RegisterViewModel(AuthApiService auth)
        {
            _auth = auth;
        }

        [ObservableProperty]
        private string nombre = string.Empty;
        [ObservableProperty]
        private string apellido = string.Empty;
        [ObservableProperty]
        private string dni = string.Empty;
        [ObservableProperty]
        private string email = string.Empty;
        [ObservableProperty]
        private string password = string.Empty;
        [ObservableProperty]
        private bool isBusy;
        [ObservableProperty]
        private string errorMessage = string.Empty;

        [RelayCommand]
        public async Task RegisterAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            ErrorMessage = string.Empty;
            try
            {
                var req = new RegisterRequest
                {
                    Nombre = Nombre?.Trim() ?? string.Empty,
                    Apellido = Apellido?.Trim() ?? string.Empty,
                    DNI = Dni?.Trim() ?? string.Empty,
                    Email = Email?.Trim() ?? string.Empty,
                    Password = Password ?? string.Empty
                };

                var resp = await _auth.RegisterAsync(req);
                if (resp != null && !string.IsNullOrEmpty(resp.Token))
                {
                    RegisterSucceeded?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    ErrorMessage = "No se pudo registrar.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}