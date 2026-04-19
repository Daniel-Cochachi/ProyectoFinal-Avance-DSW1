using ProyectoFinal_Pro_Cat_Usu.Models;

namespace ProyectoFinal_Pro_Cat_Usu.Service.Interface
{
    public interface ICategoriaService
    {
        List<Categoria> GetCategorias();
        Categoria GetCategoriaById(int categoriaId);
        List<Categoria> GetCategoriasByNombre(string nombre);
        bool InsertCategoria(Categoria categoria);
        bool UpdateCategoria(int id, Categoria categoria);
        bool DeleteCategoria(int categoriaId);
    }
}
