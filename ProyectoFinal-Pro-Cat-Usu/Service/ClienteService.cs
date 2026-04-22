using InventarioPOS.Models;
using InventarioPOS.Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace InventarioPOS.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IConfiguration _configuration;

        public ClienteService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<Cliente> GetClientes()
        {
            List<Cliente> lista = new List<Cliente>();
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("usp_ListarClientes", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Cliente
                    {
                        ClienteId = dr.GetInt32(0),
                        Nombre = dr.GetString(1),
                        Documento = dr.GetString(2),
                        Telefono = dr.GetString(3),
                        Direccion = dr.GetString(4),
                        Email = dr.IsDBNull(5) ? "" : dr.GetString(5),
                        Password = dr.IsDBNull(6) ? "" : dr.GetString(6),
                        Estado = dr.GetBoolean(7)
                    });
                }
                dr.Close();
            }
            return lista;
        }

        public Cliente GetClienteById(int ClienteId)
        {
            Cliente cliente = new Cliente();
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("usp_BuscarCliente", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ClienteId", ClienteId);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    cliente.ClienteId = dr.GetInt32(0);
                    cliente.Nombre = dr.GetString(1);
                    cliente.Documento = dr.GetString(2);
                    cliente.Telefono = dr.GetString(3);
                    cliente.Direccion = dr.GetString(4);
                    cliente.Email = dr.IsDBNull(5) ? "" : dr.GetString(5);
                    cliente.Password = dr.IsDBNull(6) ? "" : dr.GetString(6);
                    cliente.Estado = dr.GetBoolean(7);
                }
                dr.Close();
            }
            return cliente;
        }

        public bool InsertCliente(Cliente cliente)
        {
            bool flag = false;
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_InsertarCliente", con);
                    cmd.Transaction = tran;
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                    cmd.Parameters.AddWithValue("@Documento", cliente.Documento);
                    cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                    cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion);
                    cmd.Parameters.AddWithValue("@Email", (object)cliente.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Password", (object)cliente.Password ?? DBNull.Value);
                    int validate = cmd.ExecuteNonQuery();
                    flag = validate > 0 ? true : false;
                    tran.Commit();
                }
                catch (SqlException)
                {
                    tran.Rollback();
                }
            }
            return flag;
        }

        public bool UpdateCliente(Cliente cliente)
        {
            bool flag = false;
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_ActualizarCliente", con);
                    cmd.Transaction = tran;
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ClienteId", cliente.ClienteId);
                    cmd.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                    cmd.Parameters.AddWithValue("@Documento", cliente.Documento);
                    cmd.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                    cmd.Parameters.AddWithValue("@Direccion", cliente.Direccion);
                    cmd.Parameters.AddWithValue("@Email", (object)cliente.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Password", (object)cliente.Password ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Estado", cliente.Estado);
                    int validate = cmd.ExecuteNonQuery();
                    flag = validate > 0 ? true : false;
                    tran.Commit();
                }
                catch (SqlException)
                {
                    tran.Rollback();
                }
            }
            return flag;
        }

        public bool DeleteCliente(int ClienteId)
        {
            bool flag = false;
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_EliminarCliente", con);
                    cmd.Transaction = tran;
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ClienteId", ClienteId);
                    int validate = cmd.ExecuteNonQuery();
                    flag = validate > 0 ? true : false;
                    tran.Commit();
                }
                catch (SqlException)
                {
                    tran.Rollback();
                }
            }
            return flag;
        }
        public Cliente Login(string email, string password)
        {
            Cliente cliente = new Cliente();
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("usp_Cliente_Login", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    cliente.ClienteId = dr.GetInt32(0);
                    cliente.Nombre = dr.GetString(1);
                    cliente.Documento = dr.GetString(2);
                    cliente.Telefono = dr.GetString(3);
                    cliente.Direccion = dr.GetString(4);
                    cliente.Email = dr.IsDBNull(5) ? "" : dr.GetString(5);
                    cliente.Password = dr.IsDBNull(6) ? "" : dr.GetString(6);
                    cliente.Estado = dr.GetBoolean(7);
                }
                dr.Close();
            }
            return cliente;
        }
    }
}
