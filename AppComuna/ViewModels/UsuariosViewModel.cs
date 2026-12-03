using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LaBravaService.Models;
using LaBravaService.Services;

namespace AppComuna.ViewModels
{
    public partial class UsuariosViewModel : ObservableObject
    {
        private UsuarioService _usuarioService;

        public ObservableCollection<Usuario> Usuarios { get; } = new ObservableCollection<Usuario>();

        [ObservableProperty]
        private Usuario? selectedUsuario;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string? errorMessage;

        [ObservableProperty]
        private string? successMessage;

        [ObservableProperty]
        private string nombre = string.Empty;

        [ObservableProperty]
        private string apellido = string.Empty;

        [ObservableProperty]
        private string dni = string.Empty;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string telefono = string.Empty;

        [ObservableProperty]
        private string direccion = string.Empty;

        [ObservableProperty]
        private int tipoUsuarioId;

        [ObservableProperty]
        private DateTime fechaRegistro = DateTime.Today;

        public UsuariosViewModel(UsuarioService? usuarioService = null)
        {
            _usuarioService = usuarioService ?? new UsuarioService();
        }

        [RelayCommand]
        public async Task LoadAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            ErrorMessage = null;
            SuccessMessage = null;

            try
            {
                var list = await _usuarioService.GetAllAsync(string.Empty);
                Usuarios.Clear();
                if (list != null)
                {
                    foreach (var u in list.OrderByDescending(u => u.FechaRegistro))
                        Usuarios.Add(u);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar usuarios: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void New()
        {
            SelectedUsuario = new Usuario
            {
                FechaRegistro = DateTime.Today,
                TipoUsuarioID = 2
            };
            Nombre = string.Empty;
            Apellido = string.Empty;
            Dni = string.Empty;
            Email = string.Empty;
            Telefono = string.Empty;
            Direccion = string.Empty;
            TipoUsuarioId = 2;
            FechaRegistro = DateTime.Today;
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(Nombre))
            {
                ErrorMessage = "El nombre es requerido.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Apellido))
            {
                ErrorMessage = "El apellido es requerido.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Dni))
            {
                ErrorMessage = "El DNI es requerido.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Email))
            {
                ErrorMessage = "El email es requerido.";
                return;
            }
            if (TipoUsuarioId <= 0)
            {
                ErrorMessage = "El tipo de usuario es requerido.";
                return;
            }

            IsBusy = true;
            ErrorMessage = null;
            SuccessMessage = null;

            try
            {
                var entity = SelectedUsuario ?? new Usuario();
                entity.Nombre = Nombre.Trim();
                entity.Apellido = Apellido.Trim();
                entity.DNI = Dni.Trim();
                entity.Email = Email.Trim();
                entity.Telefono = Telefono?.Trim();
                entity.Direccion = Direccion?.Trim();
                entity.TipoUsuarioID = TipoUsuarioId;
                entity.FechaRegistro = FechaRegistro;

                if (entity.UsuarioID == 0)
                {
                    var created = await _usuarioService.AddAsync(entity);
                    if (created != null)
                    {
                        Usuarios.Insert(0, created);
                        SuccessMessage = "Usuario creado correctamente.";
                    }
                }
                else
                {
                    await _usuarioService.UpdateAsync(entity);
                    var idx = Usuarios.IndexOf(Usuarios.First(u => u.UsuarioID == entity.UsuarioID));
                    if (idx >= 0) Usuarios[idx] = entity;
                    SuccessMessage = "Usuario actualizado correctamente.";
                }

                SelectedUsuario = null;
                ClearForm();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al guardar el usuario: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task DeleteAsync(int id)
        {
            if (IsBusy) return;
            IsBusy = true;
            ErrorMessage = null;

            try
            {
                await _usuarioService.DeleteAsync(id);
                var item = Usuarios.FirstOrDefault(u => u.UsuarioID == id);
                if (item != null) Usuarios.Remove(item);
                SuccessMessage = "Usuario eliminado correctamente.";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar el usuario: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void Edit(Usuario? usuario)
        {
            if (usuario == null) return;

            SelectedUsuario = usuario;
            Nombre = usuario.Nombre ?? string.Empty;
            Apellido = usuario.Apellido ?? string.Empty;
            Dni = usuario.DNI ?? string.Empty;
            Email = usuario.Email ?? string.Empty;
            Telefono = usuario.Telefono ?? string.Empty;
            Direccion = usuario.Direccion ?? string.Empty;
            TipoUsuarioId = usuario.TipoUsuarioID;
            FechaRegistro = usuario.FechaRegistro;
        }

        [RelayCommand]
        public void Cancel()
        {
            SelectedUsuario = null;
            ClearForm();
            ErrorMessage = null;
            SuccessMessage = null;
        }

        private void ClearForm()
        {
            Nombre = string.Empty;
            Apellido = string.Empty;
            Dni = string.Empty;
            Email = string.Empty;
            Telefono = string.Empty;
            Direccion = string.Empty;
            TipoUsuarioId = 2;
            FechaRegistro = DateTime.Today;
        }

        [RelayCommand]
        public async Task RefreshAsync()
        {
            await LoadAsync();
        }
    }
}