using LaBravaService.Models;

namespace LaBravaService.Services
{
    public class NoticiaService : GenericService<Noticia>
    {
        public NoticiaService(System.Net.Http.HttpClient? httpClient = null, Microsoft.Extensions.Caching.Memory.IMemoryCache? memoryCache = null)
            : base(httpClient, memoryCache)
        {
        }
    }
}