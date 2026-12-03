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
    public partial class ServiciosViewModel : ObservableObject
    {
        private ServicioService _servicioService;

        public ObservableCollection<Servicio> Servicios { get; } = new ObservableCollection<Servicio>();

        [ObservableProperty]
        private Servicio? selectedServicio;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string? errorMessage;

        [ObservableProperty]
        private string? successMessage;

        // Campos del formulario
        [ObservableProperty]
        private string nombre = string.Empty;

        [ObservableProperty]
        private string descripcion = string.Empty;

        [ObservableProperty]
        private decimal costo;

        public ServiciosViewModel(ServicioService? servicioService = null)
        {
            _servicioService = servicioService ?? new ServicioService();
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
                var list = await _servicioService.GetAllAsync(string.Empty);
                Servicios.Clear();
                if (list != null)
                {
                    foreach (var s in list.OrderBy(s => s.Nombre))
                        Servicios.Add(s);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar servicios: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void New()
        {
            SelectedServicio = new Servicio();
            Nombre = string.Empty;
            Descripcion = string.Empty;
            Costo = 0;
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(Nombre))
            {
                ErrorMessage = "El nombre del servicio es requerido.";
                return;
            }

            IsBusy = true;
            ErrorMessage = null;
            SuccessMessage = null;

            try
            {
                var entity = SelectedServicio ?? new Servicio();
                entity.Nombre = Nombre.Trim();
                entity.Descripcion = Descripcion?.Trim();
                entity.Costo = Costo;

                if (entity.ServicioID == 0)
                {
                    var created = await _servicioService.AddAsync(entity);
                    if (created != null)
                    {
                        Servicios.Insert(0, created);
                        SuccessMessage = "Servicio creado correctamente.";
                    }
                }
                else
                {
                    await _servicioService.UpdateAsync(entity);
                    var idx = Servicios.IndexOf(Servicios.First(s => s.ServicioID == entity.ServicioID));
                    if (idx >= 0) Servicios[idx] = entity;
                    SuccessMessage = "Servicio actualizado correctamente.";
                }

                SelectedServicio = null;
                ClearForm();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al guardar el servicio: {ex.Message}";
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
                await _servicioService.DeleteAsync(id);
                var item = Servicios.FirstOrDefault(s => s.ServicioID == id);
                if (item != null) Servicios.Remove(item);
                SuccessMessage = "Servicio eliminado correctamente.";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar el servicio: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void Edit(Servicio? servicio)
        {
            if (servicio == null) return;

            SelectedServicio = servicio;
            Nombre = servicio.Nombre ?? string.Empty;
            Descripcion = servicio.Descripcion ?? string.Empty;
            Costo = servicio.Costo;
        }

        [RelayCommand]
        public void Cancel()
        {
            SelectedServicio = null;
            ClearForm();
            ErrorMessage = null;
            SuccessMessage = null;
        }

        private void ClearForm()
        {
            Nombre = string.Empty;
            Descripcion = string.Empty;
            Costo = 0;
        }

        [RelayCommand]
        public async Task RefreshAsync()
        {
            await LoadAsync();
        }
    }
}