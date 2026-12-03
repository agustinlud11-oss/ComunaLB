using LaBravaService.Models;

namespace LaBravaService.Services
{
    public class ResolucionService : GenericService<Resolucion>
    {
        public ResolucionService(System.Net.Http.HttpClient? httpClient = null, Microsoft.Extensions.Caching.Memory.IMemoryCache? memoryCache = null)
            : base(httpClient, memoryCache)
        {
        }
    }
}