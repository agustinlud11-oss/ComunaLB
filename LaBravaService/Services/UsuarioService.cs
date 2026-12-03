using LaBravaService.Models;

namespace LaBravaService.Services
{
    public class UsuarioService : GenericService<Usuario>
    {
        public UsuarioService(System.Net.Http.HttpClient? httpClient = null, Microsoft.Extensions.Caching.Memory.IMemoryCache? memoryCache = null)
            : base(httpClient, memoryCache)
        {
        }
    }
}