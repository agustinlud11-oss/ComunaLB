using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using LaBravaService.Models;

namespace LaBravaService.Services
{
    // Ajusta el nombre de la interfaz si en tu proyecto es otro (por ejemplo IReclamoService)
    public class ReclamoService : GenericService<Reclamo>, IReclamoService
    {
        public ReclamoService(HttpClient? httpClient = null, IMemoryCache? memoryCache = null)
            : base(httpClient, memoryCache)
        {
        }

        public async Task<List<Reclamo>?> GetByUsuarioAsync(int idUsuario)
        {
            SetAuthorizationHeader();
            var response = await _httpClient.GetAsync($"{_endpoint}/byusuario?idusuario={idUsuario}");
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Error al obtener los reclamos: {response.StatusCode}");
            }
            return JsonSerializer.Deserialize<List<Reclamo>>(content, _options);
        }
    }
}