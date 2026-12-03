using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LaBravaService.Models;
using LaBravaService.Services;

namespace AppComuna.ViewModels
{
    public partial class TiposUsuariosViewModel : ObservableObject
    {
        private TipoUsuarioService _tipoUsuarioService;

        public ObservableCollection<TipoUsuario> TiposUsuario { get; } = new ObservableCollection<TipoUsuario>();

        [ObservableProperty]
        private TipoUsuario? selectedTipoUsuario;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string? errorMessage;

        [ObservableProperty]
        private string? successMessage;

        // Campos del formulario
        [ObservableProperty]
        private string nombreRol = string.Empty;

        [ObservableProperty]
        private string descripcion = string.Empty;

        public TiposUsuariosViewModel(TipoUsuarioService? tipoUsuarioService = null)
        {
            _tipoUsuarioService = tipoUsuarioService ?? new TipoUsuarioService();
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
                var list = await _tipoUsuarioService.GetAllAsync(string.Empty);
                TiposUsuario.Clear();
                if (list != null)
                {
                    foreach (var t in list.OrderBy(t => t.NombreRol))
                        TiposUsuario.Add(t);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar tipos de usuario: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void New()
        {
            SelectedTipoUsuario = new TipoUsuario();
            NombreRol = string.Empty;
            Descripcion = string.Empty;
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(NombreRol))
            {
                ErrorMessage = "El nombre del rol es requerido.";
                return;
            }

            IsBusy = true;
            ErrorMessage = null;
            SuccessMessage = null;

            try
            {
                var entity = SelectedTipoUsuario ?? new TipoUsuario();
                entity.NombreRol = NombreRol.Trim();
                entity.Descripcion = Descripcion?.Trim();

                if (entity.TipoUsuarioID == 0)
                {
                    var created = await _tipoUsuarioService.AddAsync(entity);
                    if (created != null)
                    {
                        TiposUsuario.Insert(0, created);
                        SuccessMessage = "Tipo de usuario creado correctamente.";
                    }
                }
                else
                {
                    await _tipoUsuarioService.UpdateAsync(entity);
                    var idx = TiposUsuario.IndexOf(TiposUsuario.First(t => t.TipoUsuarioID == entity.TipoUsuarioID));
                    if (idx >= 0) TiposUsuario[idx] = entity;
                    SuccessMessage = "Tipo de usuario actualizado correctamente.";
                }

                SelectedTipoUsuario = null;
                ClearForm();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al guardar el tipo de usuario: {ex.Message}";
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
                await _tipoUsuarioService.DeleteAsync(id);
                var item = TiposUsuario.FirstOrDefault(t => t.TipoUsuarioID == id);
                if (item != null) TiposUsuario.Remove(item);
                SuccessMessage = "Tipo de usuario eliminado correctamente.";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar el tipo de usuario: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void Edit(TipoUsuario? tipoUsuario)
        {
            if (tipoUsuario == null) return;

            SelectedTipoUsuario = tipoUsuario;
            NombreRol = tipoUsuario.NombreRol ?? string.Empty;
            Descripcion = tipoUsuario.Descripcion ?? string.Empty;
        }

        [RelayCommand]
        public void Cancel()
        {
            SelectedTipoUsuario = null;
            ClearForm();
            ErrorMessage = null;
            SuccessMessage = null;
        }

        private void ClearForm()
        {
            NombreRol = string.Empty;
            Descripcion = string.Empty;
        }

        [RelayCommand]
        public async Task RefreshAsync()
        {
            await LoadAsync();
        }
    }
}