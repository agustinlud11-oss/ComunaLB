using LaBravaService.Models;

namespace LaBravaService.Services
{
    public class TipoUsuarioService : GenericService<TipoUsuario>
    {
        public TipoUsuarioService(System.Net.Http.HttpClient? httpClient = null, Microsoft.Extensions.Caching.Memory.IMemoryCache? memoryCache = null)
            : base(httpClient, memoryCache)
        {
        }
    }
}