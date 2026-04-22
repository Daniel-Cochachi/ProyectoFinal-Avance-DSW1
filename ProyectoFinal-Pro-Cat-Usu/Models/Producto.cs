namespace ProyectoFinal_Pro_Cat_Usu.Models
{
    public class Producto
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public decimal PrecioVenta { get; set; }
        public int Stock { get; set; }
        public int CategoriaId { get; set; }
        public bool Estado { get; set; } = true;

        // Campo extra del JOIN con Categorias
        public string? Categoria { get; set; }
        public string? ImagenUrl { get; set; }
    }
}
