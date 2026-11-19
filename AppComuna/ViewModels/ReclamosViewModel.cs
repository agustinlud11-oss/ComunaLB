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
        // Reemplazamos el uso de "_api" por un servicio local sin "api" en el nombre.
        private ReclamoService _reclamoService = new();

        private CancellationTokenSource? _cts;

        public ObservableCollection<Reclamo> Reclamos { get; } = new ObservableCollection<Reclamo>();

        [ObservableProperty]
        private Reclamo? selectedReclamo;

        [ObservableProperty]
        private string filterText = string.Empty;

        [ObservableProperty]
        private bool isBusy;

        [RelayCommand]
        public async Task LoadAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            _cts?.Cancel();
            _cts = new CancellationTokenSource();
            try
            {
                // Se corrige el argumento: GetAllAsync espera un string? (filtro), no un CancellationToken.
                var list = await _reclamoService.GetAllAsync(string.Empty);
                Reclamos.Clear();
                foreach (var r in list.OrderByDescending(r => r.Fecha))
                    Reclamos.Add(r);
            }
            catch (OperationCanceledException) { }
            catch (Exception) { throw; }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task SearchAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            try
            {
                var all = await _reclamoService.GetAllAsync(string.Empty);
                var filtered = string.IsNullOrWhiteSpace(FilterText)
                    ? all
                    : all.Where(r =>
                        (!string.IsNullOrEmpty(r.Titulo) && r.Titulo.Contains(FilterText, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(r.Ubicacion) && r.Ubicacion.Contains(FilterText, StringComparison.OrdinalIgnoreCase))
                      ).ToList();

                Reclamos.Clear();
                foreach (var r in filtered.OrderByDescending(r => r.Fecha))
                    Reclamos.Add(r);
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
            try
            {
                if (SelectedReclamo.ReclamoID == 0)
                {
                    var created = await _reclamoService.AddAsync(SelectedReclamo);
                    Reclamos.Insert(0, created);
                }
                else
                {
                    await _reclamoService.UpdateAsync(SelectedReclamo);
                    // actualizar colección local
                    var idx = Reclamos.IndexOf(Reclamos.First(r => r.ReclamoID == SelectedReclamo.ReclamoID));
                    Reclamos[idx] = SelectedReclamo;
                }
                SelectedReclamo = null;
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
            try
            {
                await _reclamoService.DeleteAsync(id);
                var item = Reclamos.FirstOrDefault(r => r.ReclamoID == id);
                if (item != null) Reclamos.Remove(item);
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