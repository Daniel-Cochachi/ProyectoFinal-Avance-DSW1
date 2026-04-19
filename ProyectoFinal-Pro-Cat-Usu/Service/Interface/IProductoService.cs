using ProyectoFinal_Pro_Cat_Usu.Models;

namespace ProyectoFinal_Pro_Cat_Usu.Service.Interface
{
    public interface IProductoService
    {
        List<Producto> GetProductos();
        Producto GetProductoById(int productoId);
        Producto GetProductoByCodigo(string codigo);
        List<Producto> GetProductosByNombre(string nombre);
        bool InsertProducto(Producto producto);
        bool UpdateProducto(int id, Producto producto);
        bool DeleteProducto(int productoId);
    }
}
