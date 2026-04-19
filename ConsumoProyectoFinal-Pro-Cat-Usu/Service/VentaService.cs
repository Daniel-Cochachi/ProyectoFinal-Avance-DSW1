using System.Net.Http.Headers;
using ConsumoProyectoFinal_Pro_Cat_Usu.Models;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Service
{
    public class VentaService
    {
        private readonly HttpClient _httpClient;

        public VentaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private void ConfigurarToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<Venta>> GetVentasAsync(string token)
        {
            ConfigurarToken(token);
            return await _httpClient.GetFromJsonAsync<List<Venta>>("api/Ventas") ?? new List<Venta>();
        }

        public async Task<Venta?> GetVentaAsync(int id, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.GetAsync($"api/Ventas/{id}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Venta>();
            return null;
        }

        public async Task<bool> InsertarAsync(Venta venta, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.PostAsJsonAsync("api/Ventas", venta);
            return response.IsSuccessStatusCode;
        }

        public async Task<(bool Success, string Message)> ProcesarVentaAsync(CompraVentaDTO compra, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.PostAsJsonAsync("api/Ventas/procesar", compra);
            
            if (response.IsSuccessStatusCode) 
            {
                return (true, "Venta procesada exitosamente");
            }

            try 
            {
                string content = await response.Content.ReadAsStringAsync();
                var result = System.Text.Json.JsonSerializer.Deserialize<System.Text.Json.JsonElement>(content);
                
                if (result.TryGetProperty("message", out var prop1)) return (false, prop1.GetString());
                if (result.TryGetProperty("Message", out var prop2)) return (false, prop2.GetString());
                
                return (false, content); // as a fallback, show the raw content
            } 
            catch 
            {
                return (false, "Error interno (500) o sin conexión al API.");
            }
        }

        public async Task<bool> ActualizarAsync(int id, Venta venta, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.PutAsJsonAsync($"api/Ventas/{id}", venta);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarAsync(int id, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.DeleteAsync($"api/Ventas/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
