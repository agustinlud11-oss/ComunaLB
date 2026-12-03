using LaBravaService.Models;

namespace LaBravaService.Services
{
    public class SolicitudServicioService : GenericService<SolicitudServicio>
    {
        public SolicitudServicioService(System.Net.Http.HttpClient? httpClient = null, Microsoft.Extensions.Caching.Memory.IMemoryCache? memoryCache = null)
            : base(httpClient, memoryCache)
        {
        }
    }
}