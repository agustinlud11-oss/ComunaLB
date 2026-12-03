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
    public partial class OrdenanzasViewModel : ObservableObject
    {
        private OrdenanzaService _ordenanzaService;

        public ObservableCollection<Ordenanza> Ordenanzas { get; } = new ObservableCollection<Ordenanza>();

        [ObservableProperty]
        private Ordenanza? selectedOrdenanza;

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

        public OrdenanzasViewModel(OrdenanzaService? ordenanzaService = null)
        {
            _ordenanzaService = ordenanzaService ?? new OrdenanzaService();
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
                var list = await _ordenanzaService.GetAllAsync(string.Empty);
                Ordenanzas.Clear();
                if (list != null)
                {
                    foreach (var o in list.OrderByDescending(o => o.Fecha))
                        Ordenanzas.Add(o);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar ordenanzas: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void New()
        {
            SelectedOrdenanza = new Ordenanza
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
                ErrorMessage = "El número de ordenanza es requerido.";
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
                var entity = SelectedOrdenanza ?? new Ordenanza();
                entity.Numero = Numero.Trim();
                entity.Titulo = Titulo.Trim();
                entity.Descripcion = Descripcion?.Trim();
                entity.Fecha = Fecha;
                entity.DocumentoPDF = DocumentoPdf?.Trim();
                entity.PublicadoPor = PublicadoPor;

                if (entity.OrdenanzaID == 0)
                {
                    var created = await _ordenanzaService.AddAsync(entity);
                    if (created != null)
                    {
                        Ordenanzas.Insert(0, created);
                        SuccessMessage = "Ordenanza creada correctamente.";
                    }
                }
                else
                {
                    await _ordenanzaService.UpdateAsync(entity);
                    var idx = Ordenanzas.IndexOf(Ordenanzas.First(o => o.OrdenanzaID == entity.OrdenanzaID));
                    if (idx >= 0) Ordenanzas[idx] = entity;
                    SuccessMessage = "Ordenanza actualizada correctamente.";
                }

                SelectedOrdenanza = null;
                ClearForm();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al guardar la ordenanza: {ex.Message}";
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
                await _ordenanzaService.DeleteAsync(id);
                var item = Ordenanzas.FirstOrDefault(o => o.OrdenanzaID == id);
                if (item != null) Ordenanzas.Remove(item);
                SuccessMessage = "Ordenanza eliminada correctamente.";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar la ordenanza: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void Edit(Ordenanza? ordenanza)
        {
            if (ordenanza == null) return;

            SelectedOrdenanza = ordenanza;
            Numero = ordenanza.Numero ?? string.Empty;
            Titulo = ordenanza.Titulo ?? string.Empty;
            Descripcion = ordenanza.Descripcion ?? string.Empty;
            Fecha = ordenanza.Fecha;
            DocumentoPdf = ordenanza.DocumentoPDF ?? string.Empty;
            PublicadoPor = ordenanza.PublicadoPor;
        }

        [RelayCommand]
        public void Cancel()
        {
            SelectedOrdenanza = null;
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