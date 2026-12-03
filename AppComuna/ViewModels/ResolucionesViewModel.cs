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
    public partial class ResolucionesViewModel : ObservableObject
    {
        private ResolucionService _resolucionService;

        public ObservableCollection<Resolucion> Resoluciones { get; } = new ObservableCollection<Resolucion>();

        [ObservableProperty]
        private Resolucion? selectedResolucion;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string? errorMessage;

        [ObservableProperty]
        private string? successMessage;

        [ObservableProperty]
        private string numero = string.Empty;

        [ObservableProperty]
        private string titulo = string.Empty;

        [ObservableProperty]
        private string descripcion = string.Empty;

        [ObservableProperty]
        private DateTime fecha = DateTime.Today;

        [ObservableProperty]
        private string documentoPdf = string.Empty;

        [ObservableProperty]
        private int publicadoPor;

        public ResolucionesViewModel(ResolucionService? resolucionService = null)
        {
            _resolucionService = resolucionService ?? new ResolucionService();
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
                var list = await _resolucionService.GetAllAsync(string.Empty);
                Resoluciones.Clear();
                if (list != null)
                {
                    foreach (var r in list.OrderByDescending(r => r.Fecha))
                        Resoluciones.Add(r);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar resoluciones: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void New()
        {
            SelectedResolucion = new Resolucion
            {
                Fecha = DateTime.Today,
                PublicadoPor = 1
            };
            Numero = string.Empty;
            Titulo = string.Empty;
            Descripcion = string.Empty;
            DocumentoPdf = string.Empty;
            PublicadoPor = 1;
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(Numero))
            {
                ErrorMessage = "El número de resolución es requerido.";
                return;
            }
            if (string.IsNullOrWhiteSpace(Titulo))
            {
                ErrorMessage = "El título es requerido.";
                return;
            }

            IsBusy = true;
            ErrorMessage = null;
            SuccessMessage = null;

            try
            {
                var entity = SelectedResolucion ?? new Resolucion();
                entity.Numero = Numero.Trim();
                entity.Titulo = Titulo.Trim();
                entity.Descripcion = Descripcion?.Trim();
                entity.Fecha = Fecha;
                entity.DocumentoPDF = DocumentoPdf?.Trim();
                entity.PublicadoPor = PublicadoPor;

                if (entity.ResolucionID == 0)
                {
                    var created = await _resolucionService.AddAsync(entity);
                    if (created != null)
                    {
                        Resoluciones.Insert(0, created);
                        SuccessMessage = "Resolución creada correctamente.";
                    }
                }
                else
                {
                    await _resolucionService.UpdateAsync(entity);
                    var idx = Resoluciones.IndexOf(Resoluciones.First(r => r.ResolucionID == entity.ResolucionID));
                    if (idx >= 0) Resoluciones[idx] = entity;
                    SuccessMessage = "Resolución actualizada correctamente.";
                }

                SelectedResolucion = null;
                ClearForm();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al guardar la resolución: {ex.Message}";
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
                await _resolucionService.DeleteAsync(id);
                var item = Resoluciones.FirstOrDefault(r => r.ResolucionID == id);
                if (item != null) Resoluciones.Remove(item);
                SuccessMessage = "Resolución eliminada correctamente.";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar la resolución: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void Edit(Resolucion? resolucion)
        {
            if (resolucion == null) return;

            SelectedResolucion = resolucion;
            Numero = resolucion.Numero ?? string.Empty;
            Titulo = resolucion.Titulo ?? string.Empty;
            Descripcion = resolucion.Descripcion ?? string.Empty;
            Fecha = resolucion.Fecha;
            DocumentoPdf = resolucion.DocumentoPDF ?? string.Empty;
            PublicadoPor = resolucion.PublicadoPor;
        }

        [RelayCommand]
        public void Cancel()
        {
            SelectedResolucion = null;
            ClearForm();
            ErrorMessage = null;
            SuccessMessage = null;
        }

        private void ClearForm()
        {
            Numero = string.Empty;
            Titulo = string.Empty;
            Descripcion = string.Empty;
            Fecha = DateTime.Today;
            DocumentoPdf = string.Empty;
            PublicadoPor = 1;
        }

        [RelayCommand]
        public async Task RefreshAsync()
        {
            await LoadAsync();
        }
    }
}