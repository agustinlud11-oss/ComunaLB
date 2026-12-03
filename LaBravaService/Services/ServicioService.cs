using LaBravaService.Models;

namespace LaBravaService.Services
{
    public class ServicioService : GenericService<Servicio>
    {
        public ServicioService(System.Net.Http.HttpClient? httpClient = null, Microsoft.Extensions.Caching.Memory.IMemoryCache? memoryCache = null)
            : base(httpClient, memoryCache)
        {
        }
    }
}