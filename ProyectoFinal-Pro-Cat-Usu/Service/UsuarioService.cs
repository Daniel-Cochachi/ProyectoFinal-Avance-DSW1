using Microsoft.Extensions.Configuration;
using ProyectoFinal_Pro_Cat_Usu.Models;
using ProyectoFinal_Pro_Cat_Usu.Service.Interface;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ProyectoFinal_Pro_Cat_Usu.Service
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IConfiguration _configuration;

        public UsuarioService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        //login
        public Usuario Login(string username, string password)
        {
            Usuario usuario = new Usuario();

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Usuario_Login", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    usuario.UsuarioId = reader.GetInt32(0);
                    usuario.Username = reader.GetString(1);
                    usuario.Password = reader.GetString(2);
                }
                reader.Close();
                con.Close();
            }

            return usuario;
        }
    }
}
