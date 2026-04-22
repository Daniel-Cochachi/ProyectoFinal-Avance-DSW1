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
    public class DetalleVentasController : ControllerBase
    {
        private readonly IDetalleVentaService _detalleVentaService;

        public DetalleVentasController(IDetalleVentaService detalleVentaService)
        {
            _detalleVentaService = detalleVentaService;
        }

        [HttpGet]
        public async Task<IActionResult> listar()
        {
            List<DetalleVenta> lista = _detalleVentaService.GetDetalleVentas();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> buscar(int id)
        {
            DetalleVenta detalle = _detalleVentaService.GetDetalleVentaById(id);
            if (detalle.DetalleVentaId == 0)
            {
                return BadRequest(new { Message = "Detalle no existe" });
            }
            return Ok(detalle);
        }

        [HttpGet("venta/{ventaId}")]
        public async Task<IActionResult> listarPorVenta(int ventaId)
        {
            List<DetalleVenta> lista = _detalleVentaService.GetDetalleVentasByVentaId(ventaId);
            return Ok(lista);
        }
    }
}
