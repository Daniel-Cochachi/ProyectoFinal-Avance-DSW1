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
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriaController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> listar()
        {
            List<Categoria> listar = _categoriaService.GetCategorias();
            return Ok(listar);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> buscar(int id)
        {
            Categoria temporal = _categoriaService.GetCategoriaById(id);

            if (temporal.CategoriaId == 0)
            {
                return BadRequest(new { Message = "Categoría no Encontrada" });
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

            List<Categoria> lista = _categoriaService.GetCategoriasByNombre(nombre);
            return Ok(lista);
        }

        [HttpPost]
        public async Task<IActionResult> insertar(Categoria categoria)
        {
            if (categoria == null)
            {
                return BadRequest(new { Message = "Los datos de la Categoría son requeridos" });
            }

            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                return BadRequest(new { Message = "El Nombre de la Categoría es requerido" });
            }

            // Validar duplicado por nombre
            List<Categoria> existentes = _categoriaService.GetCategoriasByNombre(categoria.Nombre);
            if (existentes.Any(c => c.Nombre.ToLower() == categoria.Nombre.ToLower()))
            {
                return BadRequest(new { Message = "Ya existe una Categoría con ese Nombre" });
            }

            bool validate = _categoriaService.InsertCategoria(categoria);
            if (validate)
            {
                return Ok(new { Message = "Categoría Insertada Correctamente" });
            }
            return BadRequest(new { Message = "Categoría no se ha insertado" });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> actualizar(int id, Categoria categoria)
        {
            if (categoria == null)
            {
                return BadRequest(new { Message = "Los datos de la Categoría son requeridos" });
            }

            if (string.IsNullOrWhiteSpace(categoria.Nombre))
            {
                return BadRequest(new { Message = "El Nombre de la Categoría es requerido" });
            }

            Categoria temporal = _categoriaService.GetCategoriaById(id);
            if (temporal.CategoriaId == 0)
            {
                return BadRequest(new { Message = "Categoría no Encontrada" });
            }

            List<Categoria> existentes = _categoriaService.GetCategoriasByNombre(categoria.Nombre);
            if (existentes.Any(c => c.Nombre.ToLower() == categoria.Nombre.ToLower() && c.CategoriaId != id))
            {
                return BadRequest(new { Message = "Ya existe otra Categoría con ese Nombre" });
            }

            bool validate = _categoriaService.UpdateCategoria(id, categoria);
            return Ok(new { Message = "Categoría Actualizada Correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> eliminar(int id)
        {
            Categoria temporal = _categoriaService.GetCategoriaById(id);
            if (temporal.CategoriaId == 0)
            {
                return BadRequest(new { Message = "Categoría no Encontrada" });
            }
            bool validate = _categoriaService.DeleteCategoria(id);
            return Ok(new { Message = "Categoría Eliminada Correctamente" });
        }
    }
}
