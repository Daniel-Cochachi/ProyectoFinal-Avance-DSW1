using InventarioPOS.Models;
using InventarioPOS.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventarioPOS.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpGet]
        public async Task<IActionResult> listar()
        {
            List<Cliente> lista = _clienteService.GetClientes();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> buscar(int id)
        {
            Cliente cliente = _clienteService.GetClienteById(id);
            if (cliente.ClienteId == 0)
            {
                return BadRequest(new { Message = "Cliente no existe" });
            }
            return Ok(cliente);
        }

        [HttpPost]
        public async Task<IActionResult> guardar(Cliente cliente)
        {
            bool validate = _clienteService.InsertCliente(cliente);
            if (validate)
            {
                return Ok(new { Message = "Cliente registrado correctamente!" });
            }
            else
            {
                return BadRequest(new { Message = "Error al registrar el cliente." });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> editar(int id, Cliente cliente)
        {
            Cliente temporal = _clienteService.GetClienteById(id);
            if (temporal.ClienteId == 0)
            {
                return BadRequest(new { Message = "Cliente no existe!" });
            }
            bool validate = _clienteService.UpdateCliente(cliente);
            return Ok(new { Message = "Cliente actualizado correctamente!" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> eliminar(int id)
        {
            Cliente temporal = _clienteService.GetClienteById(id);
            if (temporal.ClienteId == 0)
            {
                return BadRequest(new { Message = "Cliente no existe!" });
            }
            bool validate = _clienteService.DeleteCliente(id);
            return Ok(new { Message = "Cliente eliminado correctamente!" });
        }
    }
}
