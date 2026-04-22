using System.Net.Http.Headers;
using ConsumoProyectoFinal_Pro_Cat_Usu.Models;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Service
{
    public class DetalleVentaService
    {
        private readonly HttpClient _httpClient;

        public DetalleVentaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private void ConfigurarToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<DetalleVenta>> GetDetalleVentasAsync(string token)
        {
            ConfigurarToken(token);
            return await _httpClient.GetFromJsonAsync<List<DetalleVenta>>("api/DetalleVentas") ?? new List<DetalleVenta>();
        }

        public async Task<List<DetalleVenta>> GetDetallesByVentaAsync(int ventaId, string token)
        {
            ConfigurarToken(token);
            return await _httpClient.GetFromJsonAsync<List<DetalleVenta>>($"api/DetalleVentas/venta/{ventaId}") ?? new List<DetalleVenta>();
        }
    }
}
