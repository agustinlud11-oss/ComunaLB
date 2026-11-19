using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using LaBravaService.Interfaces;
using LaBravaService.utills;

namespace LaBravaService.Services
{
    public class GenericService<T> : IGenericService<T> where T : class
    {
        protected readonly HttpClient _httpClient;
        protected readonly IMemoryCache? _memoryCache;
        protected readonly JsonSerializerOptions _options;
        protected readonly string _endpoint;

        public GenericService(HttpClient? httpClient = null, IMemoryCache? memoryCache = null)
        {
            _httpClient = httpClient ?? new HttpClient();
            _memoryCache = memoryCache;
            _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            // Determinar endpoint por el tipo T usando ApiEndpoints (ajustable)
            var name = typeof(T).Name;
            _endpoint = name switch
            {
                "Noticia" => ApiEndpoints.Noticia,
                "Ordenanza" => ApiEndpoints.Ordenanza,
                "Pago" => ApiEndpoints.Pago,
                "Reclamo" => ApiEndpoints.Reclamo,
                "Resolucion" => ApiEndpoints.Resolucion,
                "Servicio" => ApiEndpoints.Servicio,
                "SolicitudServicio" => ApiEndpoints.SolicitudServicio,
                "TipoUsuario" => ApiEndpoints.TipoUsuario,
                "Usuario" => ApiEndpoints.Usuario,
                _ => name.ToLower() + "s"
            };
        }

        // Método protegido utilitario para que clases derivadas establezcan cabeceras de auth si es necesario.
        protected virtual void SetAuthorizationHeader()
        {
            // Implementar en servicios concretos si se requiere token:
            // _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<T>?> GetAllAsync(string? filtro)
        {
            SetAuthorizationHeader();
            var url = string.IsNullOrWhiteSpace(filtro) ? _endpoint : $"{_endpoint}?filtro={Uri.EscapeDataString(filtro)}";
            var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) throw new Exception($"Error al obtener los datos: {response.StatusCode}");
            return JsonSerializer.Deserialize<List<T>>(content, _options);
        }

        public async Task<List<T>?> GetAllDeletedsAsync()
        {
            SetAuthorizationHeader();
            var response = await _httpClient.GetAsync($"{_endpoint}/deleted");
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) throw new Exception($"Error al obtener los eliminados: {response.StatusCode}");
            return JsonSerializer.Deserialize<List<T>>(content, _options);
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            SetAuthorizationHeader();
            var response = await _httpClient.GetAsync($"{_endpoint}/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) throw new Exception($"Error al obtener el recurso: {response.StatusCode}");
            return JsonSerializer.Deserialize<T>(content, _options);
        }

        public async Task<T?> AddAsync(T? entity)
        {
            if (entity == null) return null;
            SetAuthorizationHeader();
            var response = await _httpClient.PostAsJsonAsync(_endpoint, entity, _options);
            var content = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) throw new Exception($"Error al crear el recurso: {response.StatusCode} - {content}");
            return JsonSerializer.Deserialize<T>(content, _options);
        }

        public async Task<bool> UpdateAsync(T? entity)
        {
            if (entity == null) return false;
            SetAuthorizationHeader();
            // Se asume que la entidad contiene su Id en el body y el endpoint realiza la búsqueda internamente
            var response = await _httpClient.PutAsJsonAsync(_endpoint, entity, _options);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            SetAuthorizationHeader();
            var response = await _httpClient.DeleteAsync($"{_endpoint}/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RestoreAsync(int id)
        {
            SetAuthorizationHeader();
            // Convención: POST {endpoint}/{id}/restore
            var response = await _httpClient.PostAsync($"{_endpoint}/{id}/restore", new StringContent(string.Empty, Encoding.UTF8, "application/json"));
            return response.IsSuccessStatusCode;
        }
    }
}