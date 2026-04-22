using InventarioPOS.Models;
using InventarioPOS.Services.Interfaces;
using Microsoft.Data.SqlClient;

namespace InventarioPOS.Services
{
    public class VentaService : IVentaService
    {
        private readonly IConfiguration _configuration;

        public VentaService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<Venta> GetVentas()
        {
            List<Venta> lista = new List<Venta>();
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("usp_ListarVentas", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new Venta
                    {
                        VentaId = dr.GetInt32(0),
                        Fecha = dr.GetDateTime(1),
                        NombreCliente = dr.IsDBNull(2) ? "" : dr.GetString(2),
                        Total = dr.GetDecimal(3),
                        Origen = dr.IsDBNull(4) ? "Tienda" : dr.GetString(4),
                        EstadoVenta = dr.IsDBNull(5) ? "Completado" : dr.GetString(5)
                    });
                }
                dr.Close();
            }
            return lista;
        }

        public Venta GetVentaById(int VentaId)
        {
            Venta venta = new Venta();
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("usp_BuscarVenta", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VentaId", VentaId);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    venta.VentaId = dr.GetInt32(0);
                    venta.Fecha = dr.GetDateTime(1);
                    venta.NombreCliente = dr.IsDBNull(2) ? "" : dr.GetString(2);
                    venta.Total = dr.GetDecimal(3);
                    venta.ClienteId = dr.IsDBNull(4) ? 0 : dr.GetInt32(4);
                }
                dr.Close();
            }
            return venta;
        }

        public bool InsertVenta(Venta venta)
        {
            bool flag = false;
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_InsertarVenta", con);
                    cmd.Transaction = tran;
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ClienteId", venta.ClienteId);
                    cmd.Parameters.AddWithValue("@Total", venta.Total);
                    cmd.Parameters.AddWithValue("@Origen", venta.Origen ?? "Tienda");
                    cmd.Parameters.AddWithValue("@EstadoVenta", venta.EstadoVenta ?? "Completado");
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

        public bool UpdateVenta(Venta venta)
        {
            bool flag = false;
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_ActualizarVenta", con);
                    cmd.Transaction = tran;
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@VentaId", venta.VentaId);
                    cmd.Parameters.AddWithValue("@ClienteId", venta.ClienteId);
                    cmd.Parameters.AddWithValue("@Total", venta.Total);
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

        public bool DeleteVenta(int VentaId)
        {
            bool flag = false;
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();
                try
                {
                    SqlCommand cmd = new SqlCommand("usp_EliminarVenta", con);
                    cmd.Transaction = tran;
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@VentaId", VentaId);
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

        public bool InsertVentaTransaccional(CompraVentaDTO compra)
        {
            bool flag = false;
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("con1")))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();
                try
                {
                    
                    SqlCommand cmdVenta = new SqlCommand("usp_InsertarVenta", con);
                    cmdVenta.Transaction = tran;
                    cmdVenta.CommandType = System.Data.CommandType.StoredProcedure;
                    cmdVenta.Parameters.AddWithValue("@ClienteId", compra.ClienteId);
                    cmdVenta.Parameters.AddWithValue("@Total", compra.Total);
                    cmdVenta.Parameters.AddWithValue("@Origen", compra.Origen ?? "Tienda");
                    cmdVenta.Parameters.AddWithValue("@EstadoVenta", compra.EstadoVenta ?? "Completado");
                    
                    // Ejecutamos Scalar porque el SP (modificado) devuelve el ID insertado
                    object resultId = cmdVenta.ExecuteScalar();
                    if (resultId != null && int.TryParse(resultId.ToString(), out int nuevoVentaId))
                    {
                        // 2. Insertar Detalles en Bucle
                        foreach (var detalle in compra.Detalles)
                        {
                            SqlCommand cmdDetalle = new SqlCommand("usp_InsertarDetalleVenta", con);
                            cmdDetalle.Transaction = tran;
                            cmdDetalle.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetalle.Parameters.AddWithValue("@VentaId", nuevoVentaId);
                            cmdDetalle.Parameters.AddWithValue("@ProductoId", detalle.ProductoId);
                            cmdDetalle.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                            cmdDetalle.Parameters.AddWithValue("@Precio", detalle.Precio);
                            cmdDetalle.Parameters.AddWithValue("@SubTotal", detalle.SubTotal);
                            cmdDetalle.ExecuteNonQuery();
                        }
                        
                        tran.Commit();
                        flag = true;
                    }
                    else
                    {
                        tran.Rollback();
                    }
                }
                catch (SqlException ex)
                {
                    tran.Rollback();
                    throw new Exception("SQL Exception: " + ex.Message);
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    throw new Exception("Exception: " + ex.Message);
                }
            }
            return flag;
        }
    }
}
