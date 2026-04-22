using Microsoft.Extensions.Configuration;
using ProyectoFinal_Pro_Cat_Usu.Models;
using ProyectoFinal_Pro_Cat_Usu.Service.Interface;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ProyectoFinal_Pro_Cat_Usu.Service
{
    public class ProductoService : IProductoService
    {
        private readonly IConfiguration _configuration;

        public ProductoService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        //listar
        public List<Producto> GetProductos()
        {
            List<Producto> temporal = new List<Producto>();

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Producto_Listar", con);
                command.CommandType = CommandType.StoredProcedure;
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    temporal.Add(new Producto
                    {
                        ProductoId = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Codigo = reader.GetString(2),
                        PrecioVenta = reader.GetDecimal(3),
                        Stock = reader.GetInt32(4),
                        CategoriaId = reader.GetInt32(5),
                        Estado = reader.GetBoolean(6),
                        ImagenUrl = reader.IsDBNull(7) ? "" : reader.GetString(7),
                        Categoria = reader.IsDBNull(8) ? "" : reader.GetString(8)
                    });
                }
                reader.Close();
                con.Close();
            }

            return temporal;
        }

        //buscar por id
        public Producto GetProductoById(int productoId)
        {
            Producto producto = new Producto();

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Producto_Buscar", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductoId", productoId);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    producto.ProductoId = reader.GetInt32(0);
                    producto.Nombre = reader.GetString(1);
                    producto.Codigo = reader.GetString(2);
                    producto.PrecioVenta = reader.GetDecimal(3);
                    producto.Stock = reader.GetInt32(4);
                    producto.CategoriaId = reader.GetInt32(5);
                    producto.Estado = reader.GetBoolean(6);
                    producto.ImagenUrl = reader.IsDBNull(7) ? "" : reader.GetString(7);
                    producto.Categoria = reader.IsDBNull(8) ? "" : reader.GetString(8);
                }
                reader.Close();
                con.Close();
            }

            return producto;
        }

        //buscar por codigo
        public Producto GetProductoByCodigo(string codigo)
        {
            Producto producto = new Producto();

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Producto_BuscarCodigo", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Codigo", codigo);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    producto.ProductoId = reader.GetInt32(0);
                    producto.Nombre = reader.GetString(1);
                    producto.Codigo = reader.GetString(2);
                    producto.PrecioVenta = reader.GetDecimal(3);
                    producto.Stock = reader.GetInt32(4);
                    producto.CategoriaId = reader.GetInt32(5);
                    producto.Estado = reader.GetBoolean(6);
                    producto.ImagenUrl = reader.IsDBNull(7) ? "" : reader.GetString(7);
                }
                reader.Close();
                con.Close();
            }

            return producto;
        }

        //buscar por nombre
        public List<Producto> GetProductosByNombre(string nombre)
        {
            List<Producto> temporal = new List<Producto>();

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Producto_BuscarNombre", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Nombre", nombre);
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    temporal.Add(new Producto
                    {
                        ProductoId = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Codigo = reader.GetString(2),
                        PrecioVenta = reader.GetDecimal(3),
                        Stock = reader.GetInt32(4),
                        CategoriaId = reader.GetInt32(5),
                        Estado = reader.GetBoolean(6),
                        ImagenUrl = reader.IsDBNull(7) ? "" : reader.GetString(7),
                        Categoria = reader.IsDBNull(8) ? "" : reader.GetString(8)
                    });
                }
                reader.Close();
                con.Close();
            }

            return temporal;
        }

        //insertar
        public bool InsertProducto(Producto producto)
        {
            bool resultado = false;

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Producto_Insertar", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Nombre", producto.Nombre);
                command.Parameters.AddWithValue("@Codigo", producto.Codigo);
                command.Parameters.AddWithValue("@PrecioVenta", producto.PrecioVenta);
                command.Parameters.AddWithValue("@Stock", producto.Stock);
                command.Parameters.AddWithValue("@CategoriaId", producto.CategoriaId);
                command.Parameters.AddWithValue("@ImagenUrl", (object?)producto.ImagenUrl ?? DBNull.Value);
                int filasAfectadas = command.ExecuteNonQuery();
                resultado = filasAfectadas > 0;
                con.Close();
            }

            return resultado;
        }

        //actualizar
        public bool UpdateProducto(int id, Producto producto)
        {
            bool resultado = false;

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Producto_Actualizar", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductoId", id);
                command.Parameters.AddWithValue("@Nombre", producto.Nombre);
                command.Parameters.AddWithValue("@Codigo", producto.Codigo);
                command.Parameters.AddWithValue("@PrecioVenta", producto.PrecioVenta);
                command.Parameters.AddWithValue("@Stock", producto.Stock);
                command.Parameters.AddWithValue("@CategoriaId", producto.CategoriaId);
                command.Parameters.AddWithValue("@Estado", producto.Estado);
                command.Parameters.AddWithValue("@ImagenUrl", (object?)producto.ImagenUrl ?? DBNull.Value);
                int filasAfectadas = command.ExecuteNonQuery();
                resultado = filasAfectadas > 0;
                con.Close();
            }

            return resultado;
        }

        //eliminar
        public bool DeleteProducto(int productoId)
        {
            bool resultado = false;

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand command = new SqlCommand("usp_Producto_Eliminar", con);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductoId", productoId);
                int filasAfectadas = command.ExecuteNonQuery();
                resultado = filasAfectadas > 0;
                con.Close();
            }

            return resultado;
        }
    }
}
