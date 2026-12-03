using System;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LaBravaService.Models;
using LaBravaService.Services;

namespace AppComuna.ViewModels
{
    public partial class ReclamosViewModel : ObservableObject
    {
        private ReclamoService _reclamoService;
        private CancellationTokenSource? _cts;

        public ObservableCollection<Reclamo> Reclamos { get; } = new ObservableCollection<Reclamo>();

        [ObservableProperty]
        private Reclamo? selectedReclamo;

        [ObservableProperty]
        private string filterText = string.Empty;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string? errorMessage;

        public ReclamosViewModel(ReclamoService? reclamoService = null)
        {
            _reclamoService = reclamoService ?? new ReclamoService();
        }

        [RelayCommand]
        public async Task LoadAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            ErrorMessage = null;
            _cts?.Cancel();
            _cts = new CancellationTokenSource();
            try
            {
                var list = await _reclamoService.GetAllAsync(string.Empty);
                Reclamos.Clear();
                if (list != null)
                {
                    foreach (var r in list.OrderByDescending(r => r.Fecha))
                        Reclamos.Add(r);
                }
                else
                {
                    // Si no hay datos, cargar datos de ejemplo
                    CargarDatosEjemplo();
                }
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = $"Error de conexión: {ex.Message}. Mostrando datos de ejemplo.";
                System.Diagnostics.Debug.WriteLine($"HttpRequestException: {ex}");
                CargarDatosEjemplo();
            }
            catch (OperationCanceledException)
            {
                ErrorMessage = "Operación cancelada.";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error inesperado: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Exception en LoadAsync: {ex}");
                CargarDatosEjemplo();
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void CargarDatosEjemplo()
        {
            Reclamos.Clear();
            Reclamos.Add(new Reclamo
            {
                ReclamoID = 1,
                Titulo = "Reclamo de Ejemplo 1",
                Ubicacion = "Calle Principal 123",
                Descripcion = "Este es un reclamo de ejemplo mientras se conecta a la API.",
                Estado = "Pendiente",
                Fecha = DateTime.Now.AddDays(-5)
            });

            Reclamos.Add(new Reclamo
            {
                ReclamoID = 2,
                Titulo = "Reclamo de Ejemplo 2",
                Ubicacion = "Avenida Central 456",
                Descripcion = "Otro reclamo de ejemplo para pruebas.",
                Estado = "En Proceso",
                Fecha = DateTime.Now.AddDays(-3)
            });

            Reclamos.Add(new Reclamo
            {
                ReclamoID = 3,
                Titulo = "Reclamo de Ejemplo 3",
                Ubicacion = "Plaza Principal 789",
                Descripcion = "Tercer reclamo de ejemplo.",
                Estado = "Resuelto",
                Fecha = DateTime.Now.AddDays(-1)
            });
        }

        [RelayCommand]
        public async Task SearchAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            ErrorMessage = null;
            try
            {
                var all = await _reclamoService.GetAllAsync(string.Empty);
                var filtered = string.IsNullOrWhiteSpace(FilterText)
                    ? all
                    : all?.Where(r =>
                        (!string.IsNullOrEmpty(r.Titulo) && r.Titulo.Contains(FilterText, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(r.Ubicacion) && r.Ubicacion.Contains(FilterText, StringComparison.OrdinalIgnoreCase))
                      ).ToList();

                Reclamos.Clear();
                if (filtered != null)
                {
                    foreach (var r in filtered.OrderByDescending(r => r.Fecha))
                        Reclamos.Add(r);
                }
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = $"Error de conexión durante búsqueda: {ex.Message}";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error en búsqueda: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void New()
        {
            SelectedReclamo = new Reclamo
            {
                Fecha = DateTime.UtcNow,
                Estado = "Pendiente"
            };
        }

        [RelayCommand]
        public async Task SaveAsync()
        {
            if (SelectedReclamo == null) return;
            IsBusy = true;
            ErrorMessage = null;
            try
            {
                if (SelectedReclamo.ReclamoID == 0)
                {
                    var created = await _reclamoService.AddAsync(SelectedReclamo);
                    if (created != null)
                        Reclamos.Insert(0, created);
                }
                else
                {
                    await _reclamoService.UpdateAsync(SelectedReclamo);
                    var idx = Reclamos.IndexOf(Reclamos.First(r => r.ReclamoID == SelectedReclamo.ReclamoID));
                    Reclamos[idx] = SelectedReclamo;
                }
                SelectedReclamo = null;
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = $"Error de conexión al guardar: {ex.Message}";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al guardar: {ex.Message}";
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
                await _reclamoService.DeleteAsync(id);
                var item = Reclamos.FirstOrDefault(r => r.ReclamoID == id);
                if (item != null) Reclamos.Remove(item);
            }
            catch (HttpRequestException ex)
            {
                ErrorMessage = $"Error de conexión al eliminar: {ex.Message}";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al eliminar: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task RefreshAsync()
        {
            await LoadAsync();
        }
    }
}