using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_Pro_Cat_Usu.Models;
using ProyectoFinal_Pro_Cat_Usu.Service.Interface;

namespace ProyectoFinal_Pro_Cat_Usu.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService _productoService;

        public ProductoController(IProductoService productoService)
        {
            _productoService = productoService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> listar()
        {
            List<Producto> listar = _productoService.GetProductos();
            return Ok(listar);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> buscar(int id)
        {
            Producto temporal = _productoService.GetProductoById(id);

            if (temporal.ProductoId == 0)
            {
                return BadRequest(new { Message = "Producto no Encontrado" });
            }
            return Ok(temporal);
        }

        [HttpGet("codigo/{codigo}")]
        public async Task<IActionResult> buscarPorCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
            {
                return BadRequest(new { Message = "El Código es requerido" });
            }

            Producto temporal = _productoService.GetProductoByCodigo(codigo);

            if (temporal.ProductoId == 0)
            {
                return BadRequest(new { Message = "Producto no Encontrado" });
            }
            return Ok(temporal);
        }

        [HttpGet("buscar/{nombre}")]
        public async Task<IActionResult> buscarPorNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return BadRequest(new { Message = "El Nombre de búsqueda es requerido" });
            }

            List<Producto> lista = _productoService.GetProductosByNombre(nombre);
            return Ok(lista);
        }

        [HttpPost]
        public async Task<IActionResult> insertar(Producto producto)
        {
            if (producto == null)
            {
                return BadRequest(new { Message = "Los datos del Producto son requeridos" });
            }

            if (string.IsNullOrWhiteSpace(producto.Nombre))
            {
                return BadRequest(new { Message = "El Nombre del Producto es requerido" });
            }

            if (string.IsNullOrWhiteSpace(producto.Codigo))
            {
                return BadRequest(new { Message = "El Código del Producto es requerido" });
            }

            if (producto.PrecioVenta <= 0)
            {
                return BadRequest(new { Message = "El Precio de Venta debe ser mayor a 0" });
            }

            if (producto.Stock < 0)
            {
                return BadRequest(new { Message = "El Stock no puede ser negativo" });
            }

            if (producto.CategoriaId <= 0)
            {
                return BadRequest(new { Message = "La Categoría es requerida" });
            }

            // Validar código duplicado
            Producto existeCodigo = _productoService.GetProductoByCodigo(producto.Codigo);
            if (existeCodigo.ProductoId != 0)
            {
                return BadRequest(new { Message = "Ya existe un Producto con ese Código" });
            }

            bool validate = _productoService.InsertProducto(producto);
            if (validate)
            {
                return Ok(new { Message = "Producto Insertado Correctamente" });
            }
            return BadRequest(new { Message = "Producto no se ha insertado" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> actualizar(int id, Producto producto)
        {
            if (producto == null)
            {
                return BadRequest(new { Message = "Los datos del Producto son requeridos" });
            }

            if (string.IsNullOrWhiteSpace(producto.Nombre))
            {
                return BadRequest(new { Message = "El Nombre del Producto es requerido" });
            }

            if (string.IsNullOrWhiteSpace(producto.Codigo))
            {
                return BadRequest(new { Message = "El Código del Producto es requerido" });
            }

            if (producto.PrecioVenta <= 0)
            {
                return BadRequest(new { Message = "El Precio de Venta debe ser mayor a 0" });
            }

            if (producto.Stock < 0)
            {
                return BadRequest(new { Message = "El Stock no puede ser negativo" });
            }

            if (producto.CategoriaId <= 0)
            {
                return BadRequest(new { Message = "La Categoría es requerida" });
            }

            Producto temporal = _productoService.GetProductoById(id);
            if (temporal.ProductoId == 0)
            {
                return BadRequest(new { Message = "Producto no Encontrado" });
            }

            // Validar código duplicado (excluyendo el mismo producto)
            Producto existeCodigo = _productoService.GetProductoByCodigo(producto.Codigo);
            if (existeCodigo.ProductoId != 0 && existeCodigo.ProductoId != id)
            {
                return BadRequest(new { Message = "Ya existe otro Producto con ese Código" });
            }

            bool validate = _productoService.UpdateProducto(id, producto);
            return Ok(new { Message = "Producto Actualizado Correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> eliminar(int id)
        {
            Producto temporal = _productoService.GetProductoById(id);
            if (temporal.ProductoId == 0)
            {
                return BadRequest(new { Message = "Producto no Encontrado" });
            }
            bool validate = _productoService.DeleteProducto(id);
            return Ok(new { Message = "Producto Eliminado Correctamente" });
        }
    }
}
