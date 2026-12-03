using LaBravaService.Models;

namespace LaBravaService.Services
{
    public class OrdenanzaService : GenericService<Ordenanza>
    {
        public OrdenanzaService(System.Net.Http.HttpClient? httpClient = null, Microsoft.Extensions.Caching.Memory.IMemoryCache? memoryCache = null)
            : base(httpClient, memoryCache)
        {
        }
    }
}