using InventarioPOS.Models;

namespace InventarioPOS.Services.Interfaces
{
    public interface IClienteService
    {
        List<Cliente> GetClientes();
        Cliente GetClienteById(int ClienteId);
        bool InsertCliente(Cliente cliente);
        bool UpdateCliente(Cliente cliente);
        bool DeleteCliente(int ClienteId);
        Cliente Login(string email, string password);
    }
}
