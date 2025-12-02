using CamiloAngel.front.Models;
using System.Net.Http.Json;

namespace CamiloAngel.front.Services
{
public class CamiloAngelService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "api/CamiloAngel";

        public CamiloAngelService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Perfil>> GetPerfilesAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<Perfil>>(ApiUrl) ?? new List<Perfil>();
            }
            catch
            {
                return new List<Perfil>();
            }
        }

        public async Task<Perfil?> GetPerfilAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Perfil>($"{ApiUrl}/{id}");
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> CreatePerfilAsync(string nombre, string telefono, string direccion, Stream? imagenStream, string? imagenNombre, int? usuarioId)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                content.Add(new StringContent(nombre), "nombre");
                content.Add(new StringContent(telefono), "telefono");
                content.Add(new StringContent(direccion), "direccion");
                
                if (usuarioId.HasValue)
                {
                    content.Add(new StringContent(usuarioId.Value.ToString()), "usuarioId");
                }

                if (imagenStream != null && !string.IsNullOrEmpty(imagenNombre))
                {
                    var streamContent = new StreamContent(imagenStream);
                    content.Add(streamContent, "imagen", imagenNombre);
                }

                var response = await _httpClient.PostAsync(ApiUrl, content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdatePerfilAsync(int id, string nombre, string telefono, string direccion, Stream? imagenStream, string? imagenNombre)
        {
            try
            {
                using var content = new MultipartFormDataContent();
                content.Add(new StringContent(nombre), "nombre");
                content.Add(new StringContent(telefono), "telefono");
                content.Add(new StringContent(direccion), "direccion");

                if (imagenStream != null && !string.IsNullOrEmpty(imagenNombre))
                {
                    var streamContent = new StreamContent(imagenStream);
                    content.Add(streamContent, "imagen", imagenNombre);
                }

                var response = await _httpClient.PutAsync($"{ApiUrl}/{id}", content);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeletePerfilAsync(int id, int? usuarioId)
        {
            try
            {
                var url = usuarioId.HasValue ? $"{ApiUrl}/{id}?usuarioId={usuarioId}" : $"{ApiUrl}/{id}";
                var response = await _httpClient.DeleteAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
