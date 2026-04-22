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
    public class VentasController : ControllerBase
    {
        private readonly IVentaService _ventaService;

        public VentasController(IVentaService ventaService)
        {
            _ventaService = ventaService;
        }

        [HttpGet]
        public async Task<IActionResult> listar()
        {
            List<Venta> lista = _ventaService.GetVentas();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> buscar(int id)
        {
            Venta venta = _ventaService.GetVentaById(id);
            if (venta.VentaId == 0)
            {
                return BadRequest(new { Message = "Venta no existe" });
            }
            return Ok(venta);
        }

        [HttpPost]
        public async Task<IActionResult> guardar(Venta venta)
        {
            bool validate = _ventaService.InsertVenta(venta);
            if (validate)
            {
                return Ok(new { Message = "Venta registrada correctamente!" });
            }
            else
            {
                return BadRequest(new { Message = "Error al registrar la venta." });
            }
        }

        [AllowAnonymous]
        [HttpPost("procesar")]
        public async Task<IActionResult> procesar(CompraVentaDTO compra)
        {
            if (compra.Detalles == null || !compra.Detalles.Any())
            {
                return BadRequest(new { Message = "La venta debe tener al menos un producto." });
            }

            try 
            {
                bool validate = _ventaService.InsertVentaTransaccional(compra);
                if (validate)
                {
                    return Ok(new { Message = "Venta procesada con éxito y stock actualizado." });
                }
                else
                {
                    return BadRequest(new { Message = "Transacción fallida. Probablemente el SP no devolvió un ID." });
                }
            } 
            catch (Exception ex) 
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> editar(int id, Venta venta)
        {
            Venta temporal = _ventaService.GetVentaById(id);
            if (temporal.VentaId == 0)
            {
                return BadRequest(new { Message = "Venta no existe!" });
            }
            bool validate = _ventaService.UpdateVenta(venta);
            return Ok(new { Message = "Venta actualizada correctamente!" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> eliminar(int id)
        {
            Venta temporal = _ventaService.GetVentaById(id);
            if (temporal.VentaId == 0)
            {
                return BadRequest(new { Message = "Venta no existe!" });
            }
            bool validate = _ventaService.DeleteVenta(id);
            return Ok(new { Message = "Venta eliminada correctamente!" });
        }
    }
}
