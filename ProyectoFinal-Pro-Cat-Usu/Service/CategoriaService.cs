using Microsoft.Extensions.Configuration;
using ProyectoFinal_Pro_Cat_Usu.Models;
using ProyectoFinal_Pro_Cat_Usu.Service.Interface;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ProyectoFinal_Pro_Cat_Usu.Service
{
    public class CategoriaService : ICategoriaService
    {
        private readonly IConfiguration _configuration;

        public CategoriaService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // listar
        public List<Categoria> GetCategorias()
        {
            List<Categoria> temporal = new List<Categoria>();

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Categoria_Listar", con);
                command.CommandType = CommandType.StoredProcedure;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    temporal.Add(new Categoria
                    {
                        CategoriaId = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Estado = reader.GetBoolean(2)
                    });
                }
                reader.Close();
                con.Close();
            }

            return temporal;
        }

        // buscar por id
        public Categoria GetCategoriaById(int categoriaId)
        {
            Categoria categoria = new Categoria();

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Categoria_Buscar", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CategoriaId", categoriaId);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    categoria.CategoriaId = reader.GetInt32(0);
                    categoria.Nombre = reader.GetString(1);
                    categoria.Estado = reader.GetBoolean(2);
                }
                reader.Close();
                con.Close();
            }

            return categoria;
        }

        // buscar por nombre
        public List<Categoria> GetCategoriasByNombre(string nombre)
        {
            List<Categoria> temporal = new List<Categoria>();

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Categoria_BuscarNombre", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Nombre", nombre);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    temporal.Add(new Categoria
                    {
                        CategoriaId = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Estado = reader.GetBoolean(2)
                    });
                }
                reader.Close();
                con.Close();
            }

            return temporal;
        }

        // insertar
        public bool InsertCategoria(Categoria categoria)
        {
            bool resultado = false;

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Categoria_Insertar", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Nombre", categoria.Nombre);
                int filasAfectadas = command.ExecuteNonQuery();
                resultado = filasAfectadas > 0;
                con.Close();
            }

            return resultado;
        }

        // actualizar
        public bool UpdateCategoria(int id, Categoria categoria)
        {
            bool resultado = false;

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Categoria_Actualizar", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CategoriaId", id);
                command.Parameters.AddWithValue("@Nombre", categoria.Nombre);
                int filasAfectadas = command.ExecuteNonQuery();
                resultado = filasAfectadas > 0;
                con.Close();
            }

            return resultado;
        }

        // eliminar
        public bool DeleteCategoria(int categoriaId)
        {
            bool resultado = false;

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Categoria_Eliminar", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CategoriaId", categoriaId);
                int filasAfectadas = command.ExecuteNonQuery();
                resultado = filasAfectadas > 0;
                con.Close();
            }

            return resultado;
        }
    }
}
