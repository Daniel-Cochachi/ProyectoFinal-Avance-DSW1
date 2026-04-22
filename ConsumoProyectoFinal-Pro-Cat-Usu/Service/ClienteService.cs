using System.Net.Http.Headers;
using ConsumoProyectoFinal_Pro_Cat_Usu.Models;

namespace ConsumoProyectoFinal_Pro_Cat_Usu.Service
{
    public class ClienteService
    {
        private readonly HttpClient _httpClient;

        public ClienteService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        private void ConfigurarToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<Cliente>> GetClientesAsync(string token)
        {
            ConfigurarToken(token);
            return await _httpClient.GetFromJsonAsync<List<Cliente>>("api/Clientes") ?? new List<Cliente>();
        }

        public async Task<Cliente?> GetClienteAsync(int id, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.GetAsync($"api/Clientes/{id}");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Cliente>();
            return null;
        }

        public async Task<bool> InsertarAsync(Cliente cliente, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.PostAsJsonAsync("api/Clientes", cliente);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ActualizarAsync(int id, Cliente cliente, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.PutAsJsonAsync($"api/Clientes/{id}", cliente);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarAsync(int id, string token)
        {
            ConfigurarToken(token);
            var response = await _httpClient.DeleteAsync($"api/Clientes/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RegistrarAsync(Cliente cliente)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Clientes/register", cliente);
            return response.IsSuccessStatusCode;
        }

        public async Task<Cliente?> LoginClienteAsync(string email, string password)
        {
            var response = await _httpClient.PostAsync($"api/Clientes/login?email={email}&password={password}", null);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<Cliente>();
            return null;
        }
    }
}
