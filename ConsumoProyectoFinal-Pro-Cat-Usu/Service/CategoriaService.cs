using System.Net.Http.Headers;
using ConsumoProyectoFinal_Pro_Cat_Usu.Models;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Service
{
    public class CategoriaService
    {
        private readonly HttpClient _httpClient;

        public CategoriaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private void ConfigurarToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<Categoria>> GetCategoriasAsync(string token)
        {
            ConfigurarToken(token);
            return await _httpClient.GetFromJsonAsync<List<Categoria>>("api/Categoria") ?? new List<Categoria>();
        }

        public async Task<Categoria?> GetCategoriaAsync(int id, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.GetAsync($"api/Categoria/{id}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Categoria>();
            return null;
        }

        public async Task<bool> InsertarAsync(Categoria categoria, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.PostAsJsonAsync("api/Categoria", categoria);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ActualizarAsync(int id, Categoria categoria, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.PutAsJsonAsync($"api/Categoria/{id}", categoria);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarAsync(int id, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.DeleteAsync($"api/Categoria/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
