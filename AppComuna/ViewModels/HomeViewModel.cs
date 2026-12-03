using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LaBravaService.Services;

namespace AppComuna.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly NoticiaService _noticiaService;
        private readonly OrdenanzaService _ordenanzaService;
        private readonly ResolucionService _resolucionService;
        private readonly ServicioService _servicioService;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string? errorMessage;

        [ObservableProperty]
        private bool hayNovedades;

        public bool NoHayNovedades => !HayNovedades;

        public ObservableCollection<NovedadItem> Novedades { get; } = new ObservableCollection<NovedadItem>();

        public HomeViewModel(
            NoticiaService noticiaService,
            OrdenanzaService ordenanzaService,
            ResolucionService resolucionService,
            ServicioService servicioService)
        {
            _noticiaService = noticiaService;
            _ordenanzaService = ordenanzaService;
            _resolucionService = resolucionService;
            _servicioService = servicioService;
        }

        [RelayCommand]
        public async Task LoadAsync()
        {
            if (IsBusy) return;
            IsBusy = true;
            ErrorMessage = null;
            Novedades.Clear();

            try
            {
                // Cargar noticias
                var noticias = await _noticiaService.GetAllAsync(string.Empty);
                if (noticias != null)
                {
                    foreach (var n in noticias.OrderByDescending(n => n.FechaPublicacion).Take(5))
                    {
                        Novedades.Add(new NovedadItem
                        {
                            Titulo = n.Titulo,
                            DescripcionBreve = n.Contenido?.Length > 100 ? n.Contenido.Substring(0, 100) + "..." : n.Contenido ?? string.Empty,
                            Fecha = n.FechaPublicacion,
                            Tipo = "Noticia"
                        });
                    }
                }

                // Cargar ordenanzas
                var ordenanzas = await _ordenanzaService.GetAllAsync(string.Empty);
                if (ordenanzas != null)
                {
                    foreach (var o in ordenanzas.OrderByDescending(o => o.Fecha).Take(5))
                    {
                        Novedades.Add(new NovedadItem
                        {
                            Titulo = o.Titulo,
                            DescripcionBreve = o.Descripcion?.Length > 100 ? o.Descripcion.Substring(0, 100) + "..." : o.Descripcion ?? string.Empty,
                            Fecha = o.Fecha,
                            Tipo = "Ordenanza"
                        });
                    }
                }

                // Cargar resoluciones
                var resoluciones = await _resolucionService.GetAllAsync(string.Empty);
                if (resoluciones != null)
                {
                    foreach (var r in resoluciones.OrderByDescending(r => r.Fecha).Take(5))
                    {
                        Novedades.Add(new NovedadItem
                        {
                            Titulo = r.Titulo,
                            DescripcionBreve = r.Descripcion?.Length > 100 ? r.Descripcion.Substring(0, 100) + "..." : r.Descripcion ?? string.Empty,
                            Fecha = r.Fecha,
                            Tipo = "Resolución"
                        });
                    }
                }

                // Cargar servicios
                var servicios = await _servicioService.GetAllAsync(string.Empty);
                if (servicios != null)
                {
                    foreach (var s in servicios.OrderByDescending(s => s.ServicioID).Take(5))
                    {
                        Novedades.Add(new NovedadItem
                        {
                            Titulo = s.Nombre,
                            DescripcionBreve = s.Descripcion ?? string.Empty,
                            Fecha = DateTime.Now,
                            Tipo = "Servicio"
                        });
                    }
                }

                // Ordenar todas las novedades por fecha descendente y tomar las 5 primeras
                var todas = Novedades.OrderByDescending(n => n.Fecha).Take(5).ToList();
                Novedades.Clear();
                foreach (var n in todas)
                    Novedades.Add(n);

                HayNovedades = Novedades.Count > 0;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar novedades: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}