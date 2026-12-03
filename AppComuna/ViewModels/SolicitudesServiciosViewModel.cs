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
    public partial class SolicitudesServiciosViewModel : ObservableObject
    {
        private SolicitudServicioService _solicitudService;

        public ObservableCollection<SolicitudServicio> Solicitudes { get; } = new ObservableCollection<SolicitudServicio>();

        [ObservableProperty]
        private SolicitudServicio? selectedSolicitud;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string? errorMessage;

        [ObservableProperty]
        private string? successMessage;

        [ObservableProperty]
        private int usuarioId;

        [ObservableProperty]
        private int servicioId;

        [ObservableProperty]
        private string estado = string.Empty;

        [ObservableProperty]
        private DateTime fechaSolicitud = DateTime.Today;

        public SolicitudesServiciosViewModel(SolicitudServicioService? solicitudService = null)
        {
            _solicitudService = solicitudService ?? new SolicitudServicioService();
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
                var list = await _solicitudService.GetAllAsync(string.Empty);
                Solicitudes.Clear();
                if (list != null)
                {
                    foreach (var s in list.OrderByDescending(s => s.FechaSolicitud))
                        Solicitudes.Add(s);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar solicitudes de servicio: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void New()
        {
            SelectedSolicitud = new SolicitudServicio
            {
                Estado = "Pendiente",
                FechaSolicitud = DateTime.Today
            };
            UsuarioId = 0;
            ServicioId = 0;
            Estado = "Pendiente";
            FechaSolicitud = DateTime.Today;
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            if (IsBusy) return;

            if (UsuarioId <= 0)
            {
                ErrorMessage = "El ID de usuario es requerido.";
                return;
            }
            if (ServicioId <= 0)
            {
                ErrorMessage = "El ID de servicio es requerido.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Estado))
            {
                ErrorMessage = "El estado es requerido.";
                return;
            }

            IsBusy = true;
            ErrorMessage = null;
            SuccessMessage = null;

            try
            {
                var entity = SelectedSolicitud ?? new SolicitudServicio();
                entity.UsuarioID = UsuarioId;
                entity.ServicioID = ServicioId;
                entity.Estado = Estado.Trim();
                entity.FechaSolicitud = FechaSolicitud;

                if (entity.SolicitudID == 0)
                {
                    var created = await _solicitudService.AddAsync(entity);
                    if (created != null)
                    {
                        Solicitudes.Insert(0, created);
                        SuccessMessage = "Solicitud de servicio creada correctamente.";
                    }
                }
                else
                {
                    await _solicitudService.UpdateAsync(entity);
                    var idx = Solicitudes.IndexOf(Solicitudes.First(s => s.SolicitudID == entity.SolicitudID));
                    if (idx >= 0) Solicitudes[idx] = entity;
                    SuccessMessage = "Solicitud de servicio actualizada correctamente.";
                }

                SelectedSolicitud = null;
                ClearForm();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al guardar la solicitud de servicio: {ex.Message}";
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
                await _solicitudService.DeleteAsync(id);
                var item = Solicitudes.FirstOrDefault(s => s.SolicitudID == id);
                if (item != null) Solicitudes.Remove(item);
                SuccessMessage = "Solicitud de servicio eliminada correctamente.";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar la solicitud de servicio: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void Edit(SolicitudServicio? solicitud)
        {
            if (solicitud == null) return;

            SelectedSolicitud = solicitud;
            UsuarioId = solicitud.UsuarioID;
            ServicioId = solicitud.ServicioID;
            Estado = solicitud.Estado ?? string.Empty;
            FechaSolicitud = solicitud.FechaSolicitud;
        }

        [RelayCommand]
        public void Cancel()
        {
            SelectedSolicitud = null;
            ClearForm();
            ErrorMessage = null;
            SuccessMessage = null;
        }

        private void ClearForm()
        {
            UsuarioId = 0;
            ServicioId = 0;
            Estado = "Pendiente";
            FechaSolicitud = DateTime.Today;
        }

        [RelayCommand]
        public async Task RefreshAsync()
        {
            await LoadAsync();
        }
    }
}