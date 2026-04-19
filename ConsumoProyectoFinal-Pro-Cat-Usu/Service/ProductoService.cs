using System.Net.Http.Headers;
using ConsumoProyectoFinal_Pro_Cat_Usu.Models;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Service
{
    public class ProductoService
    {
        private readonly HttpClient _httpClient;

        public ProductoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private void ConfigurarToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<Producto>> GetProductosAsync(string token)
        {
            ConfigurarToken(token);
            return await _httpClient.GetFromJsonAsync<List<Producto>>("api/Producto") ?? new List<Producto>();
        }

        public async Task<Producto?> GetProductoAsync(int id, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.GetAsync($"api/Producto/{id}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Producto>();
            return null;
        }

        public async Task<bool> InsertarAsync(Producto producto, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.PostAsJsonAsync("api/Producto", producto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ActualizarAsync(int id, Producto producto, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.PutAsJsonAsync($"api/Producto/{id}", producto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarAsync(int id, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.DeleteAsync($"api/Producto/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
