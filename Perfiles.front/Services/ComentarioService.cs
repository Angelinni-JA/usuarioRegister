using CamiloAngel.front.Models;
using System.Net.Http.Json;

namespace CamiloAngel.front.Services
{
    public class ComentarioService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "api/Comentarios";

        public ComentarioService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Comentario>> GetComentariosByPerfilAsync(int perfilId)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<Comentario>>($"{ApiUrl}/perfil/{perfilId}") ?? new List<Comentario>();
            }
            catch
            {
                return new List<Comentario>();
            }
        }

        public async Task<bool> CreateComentarioAsync(Comentario comentario)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(ApiUrl, comentario);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteComentarioAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{ApiUrl}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
