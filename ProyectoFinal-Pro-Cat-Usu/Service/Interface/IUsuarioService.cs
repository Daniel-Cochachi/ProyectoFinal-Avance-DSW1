using ProyectoFinal_Pro_Cat_Usu.Models;

namespace ProyectoFinal_Pro_Cat_Usu.Service.Interface
{
    public interface IUsuarioService
    {
        Usuario Login(string username, string password);
    }
}
